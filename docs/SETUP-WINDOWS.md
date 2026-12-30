# Setup Guide — Windows 11 (Target Hardware)

## Prerequisites

1. **.NET 8 SDK**  
   https://dotnet.microsoft.com/download/dotnet/8.0

2. **Python 3.10 or 3.11** (64-bit)  
   https://www.python.org/downloads/

3. **NVIDIA Driver + CUDA** (for RTX 3050)  
   Install a recent Game Ready or Studio driver.  
   Then install the matching PyTorch CUDA wheel (see below).

4. **Git** (optional but recommended)

## 1. Clone / Open Repository

```powershell
git clone https://github.com/ayhanzarei2025-dotcom/Phoenix-Image-AI.git
cd Phoenix-Image-AI
```

## 2. Python Environment

```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
cd backend
pip install -r requirements.txt
```

**Important — PyTorch with CUDA:**  
The `requirements.txt` installs a CPU/ generic torch. For GPU you must install the correct wheel:

```powershell
pip install torch torchvision --index-url https://download.pytorch.org/whl/cu121
```

(Adjust the CUDA version according to the official PyTorch site for your driver.)

## 3. Place Model Snapshots

Download the official Diffusers-compatible snapshots and put them here:

- `models/sdxl-base/`   ← stabilityai/stable-diffusion-xl-base-1.0
- `models/sdxl-turbo/`  ← stabilityai/sdxl-turbo

Each folder must contain `model_index.json` and the full set of weight files.  
See `docs/MODEL-LICENSES.md`.

**Do not commit the weights.**

## 4. Start Backend

```powershell
.\scripts\start-backend.ps1
```

Or manually:

```powershell
cd backend
python -m uvicorn app:app --host 127.0.0.1 --port 8000
```

Test: open http://127.0.0.1:8000/health

## 5. Build & Run Desktop App

```powershell
cd src\PhoenixImage
dotnet restore
dotnet build
dotnet run
```

## Notes for RTX 3050 6 GB

- Start with 512×512
- Use Phoenix Fast for quick iterations
- If you hit OOM, lower resolution or enable CPU offload in config
- Only one engine is kept in memory at a time

## Offline Operation

After models and dependencies are installed, the application does not require internet access for generation.
