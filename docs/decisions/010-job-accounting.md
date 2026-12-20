# 010 Print jobs and stock

Accepted for PM-008. One job represents one project and printer with a positive copy count. Minutes and per-spool grams cover the whole run. Optional model, support and purge weights must together equal the actual total. Planning warns without reserving stock.

A past print can close directly from draft with an explicit choice about stock. Live jobs always account for actual use, including failures and cancellations. Finalization and manual corrections require confirmation. An owner-scoped unit of work locks the job and then spools in stable order. Stock, movements and job state commit together. Repeat submissions must match the recorded result. Manual corrections use a client operation ID and a required reason.

Draft → Planned → Printing → Completed, Failed or Cancelled. Planned can also be cancelled. Draft and Planned allow edits. Historical results go directly from Draft to a terminal state. Final results are immutable. Zero use records no movement. Archiving a spool while printing blocks positive consumption against it. Finish the job before archiving.
