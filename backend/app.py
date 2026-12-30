"""
Phoenix Image — FastAPI Backend
Listens ONLY on 127.0.0.1 for security.
"""

from __future__ import annotations

import time
from contextlib import asynccontextmanager
from typing import List

import torch
from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware

from config import settings
from logging_config import setup_logging
from model_manager import model_manager
from generation_service import generate_image
from schemas import (
    EngineType,
    GenerateRequest,
    GenerateResponse,
    HealthResponse,
    LoadModelRequest,
    ModelInfo,
    ModelsResponse,
    UnloadResponse,
)

setup_logging()

import logging
logger = logging.getLogger("phoenix.app")

START_TIME = time.time()


@asynccontextmanager
async def lifespan(app: FastAPI):
    logger.info("Phoenix Image backend starting on %s:%d", settings.host, settings.port)
    logger.info("Device: %s | CUDA: %s", model_manager.device, model_manager.cuda_available)
    yield
    logger.info("Shutting down — unloading models")
    model_manager.unload()


app = FastAPI(
    title="Phoenix Image Backend",
    version="0.1.0",
    description="Local offline inference server for Phoenix Image",
    lifespan=lifespan,
)

# CORS only for local desktop app
app.add_middleware(
    CORSMiddleware,
    allow_origins=["http://127.0.0.1:*", "http://localhost:*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


@app.get("/health", response_model=HealthResponse)
def health():
    import diffusers
    return HealthResponse(
        status="ok",
        device=model_manager.device,
        cuda_available=model_manager.cuda_available,
        gpu_name=model_manager.gpu_name,
        loaded_engine=model_manager.loaded_engine.value if model_manager.loaded_engine else None,
        torch_version=torch.__version__,
        diffusers_version=diffusers.__version__,
        uptime_seconds=round(time.time() - START_TIME, 1),
    )


@app.get("/models", response_model=ModelsResponse)
def list_models():
    infos: List[ModelInfo] = []
    for engine in EngineType:
        data = model_manager.get_model_info(engine)
        infos.append(ModelInfo(**data))
    return ModelsResponse(models=infos)


@app.post("/models/load")
def load_model(req: LoadModelRequest):
    try:
        model_manager.load(req.engine)
        return {"success": True, "engine": req.engine.value, "message": f"Loaded {req.engine.value}"}
    except FileNotFoundError as e:
        raise HTTPException(status_code=404, detail=str(e))
    except Exception as e:
        logger.exception("Load failed")
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/models/unload", response_model=UnloadResponse)
def unload_model():
    model_manager.unload()
    return UnloadResponse(success=True, message="All models unloaded and CUDA cache cleared")


@app.post("/generate", response_model=GenerateResponse)
def generate(req: GenerateRequest):
    # Additional safety checks
    if req.width > settings.max_width or req.height > settings.max_height:
        raise HTTPException(
            status_code=400,
            detail=f"Resolution too large for target hardware. Max recommended: {settings.max_width}x{settings.max_height}",
        )

    result = generate_image(req)
    if not result.success:
        # Return structured error but still 200 so client can parse the response body
        # (or change to 500 if preferred)
        return result
    return result


if __name__ == "__main__":
    import uvicorn
    uvicorn.run(
        "app:app",
        host=settings.host,
        port=settings.port,
        reload=False,
        log_level="info",
    )
