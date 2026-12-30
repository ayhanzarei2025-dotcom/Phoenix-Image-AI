"""
Phoenix Image — Pydantic request/response schemas
"""

from pydantic import BaseModel, Field, field_validator
from typing import Optional, Literal, List
from enum import Enum


class EngineType(str, Enum):
    PHOENIX_QUALITY = "phoenix_quality"
    PHOENIX_FAST = "phoenix_fast"


class GenerateRequest(BaseModel):
    prompt: str = Field(..., min_length=1, max_length=2000)
    negative_prompt: str = Field(default="", max_length=2000)
    engine: EngineType
    width: int = Field(default=512, ge=256, le=1024)
    height: int = Field(default=512, ge=256, le=1024)
    steps: int = Field(default=20, ge=1, le=50)
    guidance_scale: float = Field(default=7.0, ge=0.0, le=20.0)
    seed: Optional[int] = Field(default=None, ge=0, le=2**32 - 1)

    @field_validator("width", "height")
    @classmethod
    def must_be_multiple_of_8(cls, v: int) -> int:
        if v % 8 != 0:
            raise ValueError("width and height must be multiples of 8")
        return v


class GenerateResponse(BaseModel):
    success: bool
    request_id: str
    image_path: Optional[str] = None
    seed: Optional[int] = None
    engine: Optional[str] = None
    width: Optional[int] = None
    height: Optional[int] = None
    steps: Optional[int] = None
    guidance_scale: Optional[float] = None
    elapsed_seconds: Optional[float] = None
    error: Optional[str] = None


class ModelInfo(BaseModel):
    engine: str
    display_name: str
    base_model: str
    path: str
    exists: bool
    valid: bool
    validation_message: str
    loaded: bool = False


class ModelsResponse(BaseModel):
    models: List[ModelInfo]


class LoadModelRequest(BaseModel):
    engine: EngineType


class HealthResponse(BaseModel):
    status: str
    device: str
    cuda_available: bool
    gpu_name: Optional[str] = None
    loaded_engine: Optional[str] = None
    torch_version: Optional[str] = None
    diffusers_version: Optional[str] = None
    uptime_seconds: float


class UnloadResponse(BaseModel):
    success: bool
    message: str
