# PM-018 local readiness checklist

## 1. Define release gates

Reviewed Program.cs and NFR-01/02/04/06/08 at a3c70f6. Local single owner only. Public deployment blocked without authentication, retention policy and a fresh access review. Keep external AI disabled. Any unresolved high severity finding blocks release. Record evidence for each check below.


## 2. Restrict local browser requests

Checked owner predicates across nine persistence repositories and local identity. Reject unrelated hosts, mismatched browser origins and cross-site requests before handlers. Vite preserves the original Host. Added HTTP tests for allowed and denied requests. This does not authenticate local processes.

