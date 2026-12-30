"""
Phoenix Image — Generation Service
Responsible for running the actual diffusion pipeline and saving results.
"""

from __future__ import annotations

import logging
import time
import uuid
from datetime import datetime
from pathlib import Path
from typing import Optional, Tuple

import torch
from PIL import Image

from config import settings
from model_manager import model_manager
from schemas import EngineType, GenerateRequest, GenerateResponse

logger = logging.getLogger("phoenix.generation")


def _make_filename(engine: str, seed: int) -> str:
    ts = datetime.now().strftime("%Y%m%d_%H%M%S")
    return f"phoenix_{engine}_{ts}_{seed}.png"


def generate_image(req: GenerateRequest) -> GenerateResponse:
    request_id = str(uuid.uuid4())
    start = time.perf_counter()

    try:
        # Ensure the requested engine is loaded
        if model_manager.loaded_engine != req.engine:
            logger.info("Switching to engine %s", req.engine.value)
            model_manager.load(req.engine)

        pipe = model_manager.get_pipeline()

        # Seed handling
        if req.seed is None:
            seed = int(torch.randint(0, 2**32 - 1, (1,)).item())
        else:
            seed = req.seed

        generator = torch.Generator(device=model_manager.device).manual_seed(seed)

        # Engine-specific defaults / constraints
        steps = req.steps
        guidance = req.guidance_scale

        if req.engine == EngineType.PHOENIX_FAST:
            # SDXL Turbo is designed for 1–4 steps and low guidance
            if steps > 8:
                logger.warning("Turbo: reducing steps from %d to 4", steps)
                steps = 4
            if guidance > 1.0:
                logger.warning("Turbo: reducing guidance from %.1f to 0.0", guidance)
                guidance = 0.0

        logger.info(
            "Generating | engine=%s size=%dx%d steps=%d guidance=%.2f seed=%d",
            req.engine.value, req.width, req.height, steps, guidance, seed,
        )

        with torch.inference_mode():
            result = pipe(
                prompt=req.prompt,
                negative_prompt=req.negative_prompt or None,
                width=req.width,
                height=req.height,
                num_inference_steps=steps,
                guidance_scale=guidance,
                generator=generator,
            )

        image: Image.Image = result.images[0]

        # Save
        filename = _make_filename(req.engine.value, seed)
        out_path = settings.outputs_dir / filename
        image.save(out_path, format="PNG")

        elapsed = time.perf_counter() - start
        logger.info("Generation finished in %.2fs → %s", elapsed, out_path)

        return GenerateResponse(
            success=True,
            request_id=request_id,
            image_path=str(out_path),
            seed=seed,
            engine=req.engine.value,
            width=req.width,
            height=req.height,
            steps=steps,
            guidance_scale=guidance,
            elapsed_seconds=round(elapsed, 3),
        )

    except Exception as e:
        elapsed = time.perf_counter() - start
        logger.exception("Generation failed (request_id=%s)", request_id)
        return GenerateResponse(
            success=False,
            request_id=request_id,
            error=str(e),
            elapsed_seconds=round(elapsed, 3),
        )
