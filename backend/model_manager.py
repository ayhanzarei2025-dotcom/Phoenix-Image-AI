"""
Phoenix Image — Model Manager
Handles loading / unloading of exactly one pipeline at a time.
Conservative memory settings for 6 GB VRAM (RTX 3050).
"""

from __future__ import annotations

import logging
import threading
from pathlib import Path
from typing import Optional, Dict, Any

import torch
from diffusers import StableDiffusionXLPipeline, AutoPipelineForText2Image

from config import settings
from schemas import EngineType

logger = logging.getLogger("phoenix.model_manager")

# Required files that indicate a valid Diffusers snapshot (simplified check)
REQUIRED_FILES = [
    "model_index.json",
]


class ModelManager:
    def __init__(self) -> None:
        self._lock = threading.Lock()
        self._pipeline: Optional[Any] = None
        self._loaded_engine: Optional[EngineType] = None
        self._device = self._detect_device()

    def _detect_device(self) -> str:
        if torch.cuda.is_available():
            return "cuda"
        return "cpu"

    @property
    def device(self) -> str:
        return self._device

    @property
    def cuda_available(self) -> bool:
        return torch.cuda.is_available()

    @property
    def gpu_name(self) -> Optional[str]:
        if self.cuda_available:
            try:
                return torch.cuda.get_device_name(0)
            except Exception:
                return None
        return None

    @property
    def loaded_engine(self) -> Optional[EngineType]:
        return self._loaded_engine

    def get_model_path(self, engine: EngineType) -> Path:
        if engine == EngineType.PHOENIX_QUALITY:
            return settings.sdxl_base_path
        if engine == EngineType.PHOENIX_FAST:
            return settings.sdxl_turbo_path
        raise ValueError(f"Unknown engine: {engine}")

    def validate_model_path(self, path: Path) -> tuple[bool, str]:
        if not path.exists():
            return False, f"Path does not exist: {path}"
        if not path.is_dir():
            return False, f"Path is not a directory: {path}"

        missing = []
        for name in REQUIRED_FILES:
            if not (path / name).exists():
                missing.append(name)

        if missing:
            return False, f"Missing required files: {', '.join(missing)}. " \
                          "A full Diffusers snapshot is required, not just a single weight file."

        return True, "Snapshot appears valid (basic check passed)"

    def get_model_info(self, engine: EngineType) -> Dict[str, Any]:
        path = self.get_model_path(engine)
        exists = path.exists()
        valid, msg = self.validate_model_path(path) if exists else (False, "Path does not exist")

        display = {
            EngineType.PHOENIX_QUALITY: "Phoenix Quality",
            EngineType.PHOENIX_FAST: "Phoenix Fast",
        }
        base = {
            EngineType.PHOENIX_QUALITY: "stabilityai/stable-diffusion-xl-base-1.0",
            EngineType.PHOENIX_FAST: "stabilityai/sdxl-turbo",
        }

        return {
            "engine": engine.value,
            "display_name": display[engine],
            "base_model": base[engine],
            "path": str(path),
            "exists": exists,
            "valid": valid,
            "validation_message": msg,
            "loaded": self._loaded_engine == engine,
        }

    def load(self, engine: EngineType) -> None:
        with self._lock:
            if self._loaded_engine == engine and self._pipeline is not None:
                logger.info("Engine %s already loaded", engine.value)
                return

            # Unload previous first
            self._unload_internal()

            path = self.get_model_path(engine)
            valid, msg = self.validate_model_path(path)
            if not valid:
                raise FileNotFoundError(f"Cannot load {engine.value}: {msg}")

            logger.info("Loading engine %s from %s on device=%s", engine.value, path, self._device)

            dtype = torch.float16 if self._device == "cuda" else torch.float32

            try:
                if engine == EngineType.PHOENIX_QUALITY:
                    pipe = StableDiffusionXLPipeline.from_pretrained(
                        str(path),
                        torch_dtype=dtype,
                        use_safetensors=True,
                        local_files_only=True,
                    )
                else:  # PHOENIX_FAST (Turbo)
                    pipe = AutoPipelineForText2Image.from_pretrained(
                        str(path),
                        torch_dtype=dtype,
                        use_safetensors=True,
                        local_files_only=True,
                    )

                # Memory optimisations for 6 GB VRAM
                if self._device == "cuda":
                    if settings.enable_vae_slicing:
                        try:
                            pipe.enable_vae_slicing()
                        except Exception as e:
                            logger.warning("VAE slicing not available: %s", e)
                    if settings.enable_vae_tiling:
                        try:
                            pipe.enable_vae_tiling()
                        except Exception as e:
                            logger.warning("VAE tiling not available: %s", e)

                    if settings.enable_cpu_offload:
                        try:
                            pipe.enable_model_cpu_offload()
                        except Exception as e:
                            logger.warning("CPU offload failed, falling back to .to(device): %s", e)
                            pipe = pipe.to(self._device)
                    else:
                        pipe = pipe.to(self._device)
                else:
                    pipe = pipe.to(self._device)
                    logger.warning("Running on CPU — generation will be very slow")

                self._pipeline = pipe
                self._loaded_engine = engine
                logger.info("Successfully loaded %s", engine.value)

            except Exception as e:
                self._pipeline = None
                self._loaded_engine = None
                logger.exception("Failed to load engine %s", engine.value)
                raise RuntimeError(f"Failed to load model: {e}") from e

    def unload(self) -> None:
        with self._lock:
            self._unload_internal()

    def _unload_internal(self) -> None:
        if self._pipeline is not None:
            logger.info("Unloading engine %s", self._loaded_engine)
            try:
                del self._pipeline
            except Exception:
                pass
            self._pipeline = None
            self._loaded_engine = None

            if torch.cuda.is_available():
                try:
                    torch.cuda.empty_cache()
                    torch.cuda.ipc_collect()
                except Exception as e:
                    logger.warning("CUDA cache clear warning: %s", e)

    def get_pipeline(self):
        if self._pipeline is None:
            raise RuntimeError("No model is currently loaded")
        return self._pipeline


# Singleton instance
model_manager = ModelManager()
