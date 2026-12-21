# ADR 019 — Offline evaluation

PM-017 accepted. A dedicated MSTest project runs fixed synthetic fixtures through the production listing simulation, local diagnosis rules and SkiaSharp editor. No live model, credentials or provider requests. Critical deterministic failures fail the test and CI. A count of passing checks measures fixture behavior only. Human rubric scores stay blank until reviewed.

Write a new report directory for every run. Optional private fixtures must live outside the repository and are disabled in CI. Keep their results separate. Development supports explicit import of validated synthetic results for the current local owner and comparison of matching suites in PostgreSQL. Do not retain prompts, user photos, raw responses or free text in history.

Use standard Linux GitHub-hosted runners for automatic builds of this public repository. Skip automated jobs for private visibility to avoid unapproved billable minutes. No external publication of report files.
