---
name: git-lfs-large-files
description: "Large/binary files (images, pdf, audio, 3D, fonts) must go through Git LFS in this repo"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 6bd89085-b856-4733-9683-bfd9d1198b14
  modified: 2026-11-27T07:10:05.574Z
---

Large and binary files go through Git LFS, never plain git. Repo has `.gitattributes` with the LFS patterns.

**Why:** User asked explicitly ("大檔案要LFS") after the initial push stored binaries as plain blobs.
**How to apply:** Before committing a new binary type, check it matches a pattern in `.gitattributes`; if not, `git lfs track "*.ext"` first. Applies to any new repo set up for this user too.
