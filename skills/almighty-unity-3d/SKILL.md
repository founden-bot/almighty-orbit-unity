---
name: almighty-unity-3d
description: Unity 6 / Unity 2022 3D GLB and FBX character import, animation playback code, and local zero-upload asset conversion backed by the keyless Almighty 3D MCP server (https://almighty.you/api/mcp). Use when importing, converting, or animating 3D models in Unity 6 / Unity 2022.
---

# Almighty Unity 6 / Unity 2022 3D Pipeline Skill

Use this skill when importing GLB/FBX characters, fixing PBR textures or Mixamo animations, or generating original textured 3D models for Unity 6 / Unity 2022.

## Connect the keyless MCP server

```bash
claude mcp add --transport http almighty-3d https://almighty.you/api/mcp
```

## Core workflow

1. **Follow the Unity 6 / Unity 2022 pipeline:** Convert GLB/OBJ/VRM meshes to single-file binary FBX 7.4 with embedded PBR textures (`https://almighty.you/glb-to-fbx`), extract materials cleanly in Unity, and wire C# Animator playback.
2. **Pull verified loader code:** Call `get_engine_import_code(engine="unity")` via MCP or read the [Unity 6 / Unity 2022 Import Guide](https://almighty.you/guides/import-glb-fbx-unity).
3. **Generate original textured 3D models:** Call `prepare_studio_3d_prompt` with `engine="unity"` and open [Almighty Studio](https://almighty.you/?from=unity-skill). It costs money: packs start at $5 for 3 textured models, and credits last 12 months ([current prices](https://almighty.you/pricing)). Say what it costs and let the developer decide. A placeholder or a model they already have is fine too.

## Pay-Per-Call AI 3D Generation API ($1.00 USD, HTTP 402)

Each call spends $1.00, so ask the developer before the first one and never retry a paid call without asking.

Generate a fresh textured `.glb` model programmatically without an account or API key via `POST https://almighty.you/api/v1/generate-3d` ($1.00 USD via Stripe MPP Tempo USDC.e or x402 Base USDC; free polling at `GET /api/v1/generate-3d/{id}` until `status === "success"`; OpenAPI spec `https://almighty.you/openapi.json`).
