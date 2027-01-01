# ADR 020 — Local backgrounds

Accepted for PM-019. USD 0. No generative provider or external image transfer.

## 1. Reuse reviewed edits

Compose an approved binary mask with a procedural style or another active library original. Persist settings on the edited version and store packed mask bytes beside the PNG. Bound the interactive mask to a 2048 px longest edge. Preserve full source dimensions. The custom source remains a library reference, so removing it requires choosing a replacement for future edits. The rendered version remains available.

## 2. Validate masks and background choices

Each composition has a server-issued mask ID, approval time, style, variation and optional source ID. Require both foreground and background pixels. Reject incorrect dimensions, length or padding. Existing review states apply.

## 3. Persist optional composition metadata

Add nullable Background JSONB to ImageVersions. Existing images require no backfill. Use the existing owner-scoped repository and asset concurrency check.

## 4. Edit a foreground selection

Brush and eraser interpolate strokes. Global RGB selection has adjustable tolerance and can be inverted. Keep up to twenty packed undo states. Approving a mask advances to preview and saving persists approval.

## 5. Offer twelve procedural palettes and library photos

Minimalist gradients, Studio spotlights, Seasonal accents and Lifestyle surfaces each have three palettes. Custom uses a centered cover crop. These are local graphics with no AI generation.

## 6. Render local PNG compositions with SkiaSharp

Orient both images using the existing EXIF transform. Sample the binary mask at pixel centers and copy selected decoded foreground pixels directly. Render one composition at a time with row-level cancellation checks.

## 7. Connect mask approval and local previews to Creator Studio

A single compose command persists the explicitly approved mask and pending PNG together. Load masks on demand via the owner-scoped version query. Approved exports use the saved PNG. No intermediate server drafts or external calls.

## 8. Reopen settings and review each saved render

History labels the local source and mask dimensions. Refine the saved selection on the original and save a new pending version. Compare, reject, approve, cover and export use the existing version review flow.

## 9. Check foreground integrity and approval gates

Linux Release passed 116 unit and 59 integration tests. Five compositor cases check one-pixel details for each style. PostgreSQL coverage verifies original bytes, mask round trip, missing sources, pending export denial and the approved PNG. Vitest passed 56 tests including mask packing, brush boundaries, color tolerance and a mocked canvas reopen flow. The existing offline harness passed all 22 checks. No photographic quality claim.

## 10. Local release scope

The migration is additive. Compositions remain local. The README documents review, mask resolution and source retention. Automated checks do not replace inspection of real prints.
