# PM-018 local readiness checklist

## 1. Define release gates

Reviewed Program.cs and NFR-01/02/04/06/08 at a3c70f6. Local single owner only. Public deployment blocked without authentication, retention policy and a fresh access review. Keep external AI disabled. Any unresolved high severity finding blocks release. Record evidence for each check below.


## 2. Restrict local browser requests

Reviewed local identity and owner references across nine persistence repositories. Reject unrelated hosts, mismatched browser origins and cross-site requests before handlers. Added HTTP tests for allowed and denied requests. This does not authenticate local processes.


## 3. Reject linked media versions

ImagesController requires one nonempty upload within the size cap. Skia checks decoded dimensions. Downloads use nosniff, sandbox and no-store. Extended directory link checks to the file itself before opening. The configured root must remain private and trusted. Concurrent modification by a hostile filesystem user is outside the local trust boundary.


## 4. Bound concurrent writes and JSON bodies

Resources__MaxConcurrentWrites defaults to 4 (1–16) for this single-owner instance. Busy writes receive 429 and Retry-After. Resources__MaxJsonBytes defaults to 1048576 (65536–4194304). Kestrel also limits streamed JSON. Existing Media settings remain independently bounded. No cumulative disk quota or automatic deletion.


## 5. Keep simulation input closed

SimulationRunner passes synthetic strings to local adapters under a deadline. Added rejection of unknown diagnostic fields including arbitrary prompts. Reviewed enum allowlists and production route exclusion. External calls and nonzero budgets still prevent startup. No real model or tool execution was evaluated.


## 6. Sanitize rejected requests and disable response caching

Reviewed dashboard category filters and route template logging. Preserve HTTP 4xx binding failures with trace ID and generic title. Avoid exception text in application logs and disable caching across API responses. Keep Aspire private. Framework logs outside these filters and host configuration need separate review before public use.


## 7. Prevent accidental batch resubmission

Clear completed selections and progress after processing all files, including partial failures. Disable selection and submission while busy. Give 429 a retry message. Check the library before retrying uncertain writes. UploadImageCommandHandler attempts storage cleanup on failure. Process termination between filesystem and database writes can still leave orphan files.


## 8. Improve mobile controls and keyboard focus

At 360 × 800 before CSS changes all nine navigation destinations had zero document overflow after loading. Enter opened the menu and Escape returned focus to its trigger. Added dialog semantics, larger touch targets, wrapping for long messages and focus scroll margins. This is a smoke check, not WCAG certification.


## 9. Exercise storage and request boundaries

Linux Release passed 116 unit tests, 52 integration tests and 22 offline checks in one evaluation test. A subsequent filtered run passed the additional Linux file link test and three resource tests (53 distinct integration tests total). Windows link creation requires separate privileges. ESLint, 52 frontend tests and TypeScript production build passed. Vite reported existing use client warnings. After CSS changes all eleven routes checked at 320 and 360 px had zero document overflow. No screen reader or physical device review.


## 10. Preserve proxy host and record readiness

Live check caught HTTP 403 for the local Vite origin because shorthand proxies changed Host. Explicit changeOrigin false restored 200 for /health and /api/v1/images/limits. A same-origin POST to an unmapped route returned 404 and a foreign origin returned 403. Local use only. Public release remains blocked by shared identity and missing operational retention controls. No migrations or provider changes. Concurrency saturation and crash recovery were not load-tested.

