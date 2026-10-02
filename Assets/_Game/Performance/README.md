# Performance target

The prototype is intentionally designed for an Intel Iris Xe integrated GPU with 16 GB RAM.

Rules:
- URP, not HDRP.
- No realtime global illumination.
- One main directional light.
- Short shadow distance.
- HDR/MSAA disabled for the prototype.
- Small city footprint.
- Limited NPC/car count.
- Primitive placeholder geometry before detailed assets.
- Keep textures small and use atlases when art is introduced.
- Profile with the Unity Profiler before increasing visual quality.

Do not promise zero lag: actual FPS depends on Windows load, thermals, resolution and future assets. The goal is stable, measurable performance rather than maximum graphics.
