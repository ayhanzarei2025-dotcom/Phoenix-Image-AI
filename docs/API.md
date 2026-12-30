# Phoenix Image Backend API

Base URL: `http://127.0.0.1:8000`

All endpoints are local-only.

## GET /health

Returns system and backend status.

## GET /models

Lists both engines with existence and validation status.

## POST /models/load

Body:
```json
{ "engine": "phoenix_quality" | "phoenix_fast" }
```

## POST /models/unload

Unloads the current pipeline and clears CUDA cache.

## POST /generate

Body example:
```json
{
  "prompt": "a majestic phoenix rising from ashes, detailed feathers, golden light",
  "negative_prompt": "blurry, low quality",
  "engine": "phoenix_quality",
  "width": 512,
  "height": 512,
  "steps": 25,
  "guidance_scale": 7.0,
  "seed": null
}
```

Response contains `image_path` (local file) and metadata on success.
