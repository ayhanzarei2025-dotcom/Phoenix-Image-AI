# Phoenix Image — Architecture

## High-level Design

Phoenix Image consists of two tightly coupled but independent components:

1. **Desktop Application** (C# / WPF / .NET 8)
   - MVVM pattern
   - Handles UI, settings, gallery, history, hardware monitor
   - Communicates exclusively with the local backend over HTTP

2. **Local AI Backend** (Python / FastAPI / PyTorch / Diffusers)
   - Runs only on `127.0.0.1`
   - Manages model loading/unloading (exactly one pipeline at a time)
   - Performs image generation
   - Returns file paths (not large base64 payloads)

## Communication

```
WPF App  ──HTTP──►  FastAPI (127.0.0.1:8000)
```

No external network calls are made during generation.

## Model Management Policy

- Only one engine may be loaded in VRAM at any moment.
- Switching engines always unloads the previous pipeline first.
- CUDA cache is cleared on unload.
- Models are loaded with `local_files_only=True` — no automatic download.

## Memory Strategy (RTX 3050 6 GB)

- Default resolution: 512×512
- VAE slicing and tiling enabled when available
- Optional CPU offload (disabled by default)
- float16 on CUDA, float32 on CPU

## Data Storage

- Settings → JSON
- History → SQLite
- Images → PNG files under `outputs/`

All data remains local.
