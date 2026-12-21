# 014 Local non-destructive editor

PM-012 accepted. Use browser Canvas for immediate previews, SkiaSharp for authoritative renders. Store each saved recipe and a separate lossless PNG rendered from the immutable, EXIF-oriented original. Crop in oriented source pixels, then mirror, rotate clockwise, resize and adjust RGB. Limit output to the source pixel budget. Preserve alpha except for JPEG export (white background). No segmentation, background replacement or external calls.

Review the stored render before approval. Only approved edits can be exported individually, in a ZIP or selected as project cover. Rejections keep the audit record. Existing original downloads remain available. Correction presets contain color adjustments only. Export presets contain format, quality and optional maximum edge. Both are local to the browser and contain no photo data.
