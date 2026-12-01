---
name: railway-deploy-cli-not-webhook
description: "Railway does NOT auto-deploy on git push for this repo — deploy with `railway up`"
metadata: 
  node_type: memory
  type: project
  originSessionId: ce553d6f-fecb-41ee-a1e5-334d9b511ea4
  modified: 2026-07-23T05:52:32.963Z
---

This project's Railway services deploy via the CLI (`railway up --service <svc> --ci`
from the service's subdirectory), NOT via a GitHub push webhook. `git push origin master`
only syncs GitHub — the live site stays on the old build until someone runs `railway up`.
Evidence: `railway status --json` shows watchPatterns empty and every deployment's meta has
`cliCaller: claude_code` (i.e. past deploys were all `railway up`).

**Why:** The `/ship` skill and DEPLOY.md originally claimed "push to master triggers the
deploy", which is false and left a pushed commit unshipped for 30+ min.

**How to apply:** `/ship` now runs `railway up` per changed service after the push, then
verifies the live bundle hash matches the local `npm run build`. To confirm frontend is live:
`curl -s https://frontend-production-7864.up.railway.app/ | grep index-*.js` should match the
local dist entry hash.
