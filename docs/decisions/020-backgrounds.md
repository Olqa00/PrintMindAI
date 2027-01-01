# ADR 020 — Local backgrounds

Accepted for PM-019. USD 0. No generative provider or external image transfer.

## 1. Reuse reviewed edits

Compose an approved binary mask with a procedural style or another active library original. Persist settings on the edited version and store packed mask bytes beside the PNG. Bound the interactive mask to a 2048 px longest edge. Preserve full source dimensions. The custom source remains a library reference, so removing it requires choosing a replacement for future edits. The rendered version remains available.

