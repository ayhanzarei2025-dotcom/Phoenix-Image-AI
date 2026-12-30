# Phoenix Image

**Personal Edition**  
Offline-first / Local AI Desktop Application for Image Generation

**Creator:** آیهان زارعی پور گلشنی زاد (Ayhan Zarei Pour Golshani Zad)  
**Platform:** Windows 11 x64  
**UI:** C# / WPF / .NET 8  
**AI Engine:** Python / PyTorch / Hugging Face Diffusers  
**Architecture:** Local-first & Offline-first

---

## Overview

Phoenix Image is a real, stable, and beautiful desktop application for local AI image generation.  
It is designed to run completely offline after models are installed, with two independent engines:

- **Phoenix Quality** — based on `stabilityai/stable-diffusion-xl-base-1.0`
- **Phoenix Fast** — based on `stabilityai/sdxl-turbo`

Target hardware:
- NVIDIA GeForce RTX 3050 Laptop GPU (6 GB VRAM)
- Intel Core i5-13420H
- 32 GB RAM
- Windows 11

---

## Project Structure

```text
Phoenix-Image-AI/
├── backend/          # FastAPI + Diffusers local inference server
├── src/PhoenixImage/ # C# WPF desktop application (.NET 8)
├── models/           # Local model snapshots (not committed)
├── outputs/          # Generated images
├── docs/             # Architecture, setup, licenses, API docs
├── scripts/          # Setup, start, diagnose, build scripts
├── tests/            # Backend and integration tests
└── .github/          # CI workflows
```

---

## Important Notes

- **Model weights are NOT included** in this repository (they are large and have their own licenses).
- You must download and place the official Diffusers-compatible snapshots into:
  - `models/sdxl-base/`
  - `models/sdxl-turbo/`
- See `docs/MODEL-LICENSES.md` and `docs/SETUP-WINDOWS.md` for details.
- The backend only listens on `127.0.0.1` (loopback) for security.
- No automatic model download occurs at runtime.

---

## Quick Start (High Level)

1. Install Python 3.10/3.11 + compatible PyTorch (CUDA) + Diffusers stack.
2. Place model snapshots in the `models/` folders.
3. Start the backend (`scripts/start-backend.ps1` or equivalent).
4. Build and run the WPF application.
5. Select engine, enter prompt, generate.

Full instructions: `docs/SETUP-WINDOWS.md`

---

## License

- **Source code:** MIT (see `LICENSE`)
- **Model weights:** Separate licenses (Stability AI / Hugging Face) — see `docs/MODEL-LICENSES.md`

---

## Status

This repository is under active development following a strict stage-by-stage plan.
