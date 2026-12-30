# Release Notes — Phoenix Image Personal Edition

## Version 0.1.0 (Initial)

### Included
- Full local FastAPI backend with two engines (Phoenix Quality / Phoenix Fast)
- WPF desktop UI with dark Phoenix theme
- Create Image page connected to backend
- Model Manager with validation
- Gallery (reads outputs/*.png)
- History (SQLite)
- About page with creator credit
- Settings persistence
- Windows build script (self-contained win-x64)

### Not included (by design)
- Model weights (must be placed by user)
- Automatic model download
- Public network exposure (backend is loopback only)

### Known limitations
- Real GPU image generation has not been tested in the development environment (no RTX 3050 / no weights available here).
- Hardware Monitor is currently informational via Model Manager refresh.
- Settings UI is still basic (file-based).

### How to run offline
1. Install Python + PyTorch CUDA + Diffusers on the target machine.
2. Place model snapshots in `models/sdxl-base` and `models/sdxl-turbo`.
3. Start backend.
4. Run the published PhoenixImage.exe.

See SETUP-WINDOWS.md for details.
