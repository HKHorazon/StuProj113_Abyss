---
name: migrations-unverified-on-real-db
description: 開發機可以實跑 migration——用免安裝 PostgreSQL 開在 5433；2026-09-14 已驗過 001–016 全鏈；017 於 2026-09-26 隨 Railway 部署跑過
metadata:
  node_type: memory
  type: project
  modified: 2026-09-14
---

**開發機可以實跑 migration 與 seed**，不必等部署。2026-09-14 已用這套驗過 001–016 全鏈：
空庫 → `alembic upgrade head` 16 支全過 → seed 灌滿 2232 筆（sealed 76）→ 登入後
`/api/responses` 回 2232 → 五支分析端點（reliability-validity／descriptive／regression／
logistic／ttest）全 200 且 `computable: true`、n=2156。

**Why:** 舊認知是「開發機沒 Postgres、沒 docker，只能上正式環境驗」，於是每支 migration 都是
寫好就直接對 Railway 正式庫跑（`Dockerfile` 是 `alembic upgrade head && uvicorn`），不可逆。
實際上不用裝服務也能有一個真的 PostgreSQL。

**How to apply:** 免安裝 + 可拋棄，整套約 15 分鐘：

1. 抓 EDB binaries zip（約 308MB）解壓到 scratchpad：
   `https://get.enterprisedb.com/postgresql/postgresql-16.10-1-windows-x64-binaries.zip`
2. `pgsql/bin/initdb -D data -U postgres -A trust -E UTF8 --locale=C`
   → `pgsql/bin/pg_ctl -D data -o "-p 5433" -l pg.log start` → `createdb -p 5433 -U postgres <db>`
   （不裝 Windows 服務、不用管理員，測完整個資料夾刪掉即可）
3. Python 3.12（`py -3.12 -m venv`）照 `backend/requirements-win.lock` 裝——順便驗那份交付用的
   鎖定清單。**專案根目錄的 `.venv` 不能用**：它是 Python 3.14 的雜項工具環境，沒裝 alembic，
   套件版本也跟 requirements.txt 對不上。
4. 環境變數 `DB_URL=postgresql://postgres@localhost:5433/<db>`、`JWT_SECRET`（≥32 字元）、
   `BOOTSTRAP_ADMIN_PASSWORD`，`PYTHONPATH` 指到 `backend`。
5. 在 `backend/` 下跑 `alembic upgrade head`，再 `python -c "from app.main import seed_initial_data; seed_initial_data()"`。
   要驗舊版行為就 `git show <hash>:backend/app/main.py > backend/app/main_old.py` 當模組跑，**事後記得刪**。
6. API 驗證：登入是 form 格式（`OAuth2PasswordRequestForm`，不是 JSON）、所有路由前綴 `/api`；
   `/api/responses` 的 `id` 是流水號、`responseId` 才是 uuid（分析端點吃的是 uuid，或直接送 `{}` 代表全體未封存）。

相關：[[completion-definition]]、[[multi-survey-open-question]]、[[backup-mechanism-unverified]]
