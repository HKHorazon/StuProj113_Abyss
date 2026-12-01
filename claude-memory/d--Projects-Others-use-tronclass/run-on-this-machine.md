---
name: run-on-this-machine
description: 這台（D:\Projects_Others）沒有 uv，web.py 直接用 C:\Python314\python.exe 跑，依賴已裝好
metadata:
  node_type: memory
  type: project
  originSessionId: 994f39f2-9f8b-456d-939c-904348eb1e50
  modified: 2026-11-27T08:19:13.001Z
---

2026-11-27 確認：這台沒有 uv（Bash 跟 PowerShell 都找不到），系統 Python 是 `C:\Python314\python.exe`，
requests / urllib3 / openpyxl 都已裝好。repo 裡備份的 run-via-uv 記憶是另一台（D:\Project_Others）的事。

**Why:** 照 run-via-uv 用 `uv run` 啟動會 exit 127。

**How to apply:** 「open web」／「啟動」就用 PowerShell 在背景跑
`& C:\Python314\python.exe web.py`（工作目錄設在 repo 根目錄），再打 http://127.0.0.1:8777 確認回 200。
