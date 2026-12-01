---
name: delivery-bundle-pending
description: 院內交付壓縮檔現況與兩個待決事項（附免安裝 Python 的 A 方案、pack.sh 自動產 .sha256），Horazon 說之後再弄
metadata: 
  node_type: memory
  type: project
  originSessionId: 8e27e86a-ab41-4f3d-82e1-d0590c906aa0
  modified: 2026-09-13T16:30:31.913Z
---

院內交付走 `bash scripts/pack.sh` → `release/veteren-<日期>-<commit>.zip`（不進版控）：原始碼 + `frontend/dist`
+ `wheels/win`、`wheels/linux`（依 uv 以目標平台產生的 `backend/requirements-*.lock` 下載）。根資料夾固定 `veteren/`，
安裝腳本只接受 Python 3.12。2026-09-13 最後一份是 `d07c6ee`，SHA-256 `54123c0e…0985b`。
repo 是 private，GitHub Release 連結院方下載不到；交付建議＝使用者自行上傳雲端硬碟給院方資訊室＋附 SHA-256，
院方掃毒後以 USB／光碟帶進離線機器。

**待決 1（2026-09-14 Horazon：「之後再弄」）**：A 方案——壓縮檔直接附 Python 3.12 免安裝版
（astral-sh/python-build-standalone，已確認有 3.12.14 的 `x86_64-pc-windows-msvc` 與
`x86_64-unknown-linux-gnu` install_only 版）並把套件預先裝好（`pip install --target` 搭配 `--platform`），
安裝腳本改用它跑 `python -m uvicorn`／`python -m alembic`，院方不必裝 Python、不跑 pip，3.12 版本問題消失。
B 方案 PyInstaller 已排除：無法跨 OS 打包（Linux 版要 Linux 機器）、醫院防毒常誤判、scipy/sklearn/alembic 設定麻煩。
PostgreSQL／nginx 無論哪個方案都維持官方安裝檔（安全更新走院方流程）。

**待決 2**：提議讓 pack.sh 在 zip 旁自動產生 `.sha256` 檔，使用者尚未回覆。

**Why:** 使用者想要「給編譯完成的檔案」讓安裝更省事；合約第 6 項本來就要交原始碼，所以不是為了藏原始碼。

**How to apply:** 使用者提起交付／打包／安裝簡化時，從 A 方案接著做；不要自己開工。兩支安裝腳本與 pack.sh
都還沒在真實院內環境跑過，同 [[backup-mechanism-unverified]]。
