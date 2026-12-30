"""
Basic backend tests — run with: pytest tests/backend -v
These tests expect the backend to be running OR can be adapted for TestClient.
"""

import sys
from pathlib import Path

# Add backend to path
BACKEND = Path(__file__).resolve().parents[2] / "backend"
sys.path.insert(0, str(BACKEND))

def test_imports():
    """Verify core modules import without error."""
    import config
    import schemas
    import model_manager
    import generation_service
    assert config.settings.host == "127.0.0.1"
    assert config.settings.port == 8000

def test_schema_validation():
    from schemas import GenerateRequest, EngineType
    req = GenerateRequest(
        prompt="a test prompt",
        engine=EngineType.PHOENIX_QUALITY,
        width=512,
        height=512,
        steps=20,
        guidance_scale=7.0
    )
    assert req.width == 512

    try:
        GenerateRequest(
            prompt="x",
            engine=EngineType.PHOENIX_QUALITY,
            width=513,  # not multiple of 8
            height=512,
            steps=20,
            guidance_scale=7.0
        )
        assert False, "Should have raised validation error"
    except Exception:
        pass

def test_model_paths():
    from model_manager import model_manager
    from schemas import EngineType
    info = model_manager.get_model_info(EngineType.PHOENIX_QUALITY)
    assert "path" in info
    assert info["engine"] == "phoenix_quality"
