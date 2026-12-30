"""
Phoenix Image — Backend configuration
All paths and defaults are local / offline-first.
"""

from pathlib import Path
from pydantic_settings import BaseSettings
from typing import Optional


class Settings(BaseSettings):
    # Server — strictly loopback
    host: str = "127.0.0.1"
    port: int = 8000

    # Project root (one level above backend/)
    project_root: Path = Path(__file__).resolve().parent.parent

    # Model paths (relative to project root)
    models_root: Path = project_root / "models"
    sdxl_base_path: Path = models_root / "sdxl-base"
    sdxl_turbo_path: Path = models_root / "sdxl-turbo"

    # Output
    outputs_dir: Path = project_root / "outputs"

    # Generation defaults (conservative for 6 GB VRAM)
    default_width: int = 512
    default_height: int = 512
    max_width: int = 1024
    max_height: int = 1024
    min_width: int = 256
    min_height: int = 256

    # Memory helpers
    enable_vae_slicing: bool = True
    enable_vae_tiling: bool = True
    enable_cpu_offload: bool = False  # set True only if needed and tested

    # Logging
    log_level: str = "INFO"

    class Config:
        env_prefix = "PHOENIX_"
        env_file = ".env"
        extra = "ignore"


settings = Settings()

# Ensure critical directories exist
settings.outputs_dir.mkdir(parents=True, exist_ok=True)
settings.models_root.mkdir(parents=True, exist_ok=True)
