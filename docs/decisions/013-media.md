# 013 Local media library

PM-011 accepted. Originals are immutable, owner-scoped and stored outside the web root and repository. Use a configurable host directory (default C:\PrintMindAIData\Storage) mounted at /media-store for the local container. Store versions and links in PostgreSQL. Independent images can be assigned to projects and optionally to matching jobs. The first active image is the project cover until changed. Use a manual trash and restore workflow. Permanent deletion requires explicit confirmation in trash.

Accept static JPEG, PNG and WebP only. Defaults are 25 MiB, 50 million pixels, at most ten files per selection, processed sequentially. Decode locally with SkiaSharp, generate separate metadata-free previews and never send photos externally. Original downloads may contain private EXIF. Keep both database and files in backups.
