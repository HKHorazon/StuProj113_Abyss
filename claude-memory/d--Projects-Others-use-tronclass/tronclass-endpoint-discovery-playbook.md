---
name: tronclass-endpoint-discovery-playbook
description: 要新的 TronClass 端點時怎麼挖：先看 endpoints.md 的「怎麼挖新端點」，章節 CRUD 那幾支翻 bundle 找不到
metadata:
  node_type: memory
  type: reference
  originSessionId: 76b22711-9f65-4c96-b1d3-7b2a46576201
  modified: 2026-09-26T05:20:06.891Z
---

缺端點時的入口是 repo 裡的 `endpoints.md`：表格是結果，「怎麼挖新端點」那一節是方法
（登入抓 `/course/{cid}/content` 的 js → grep 函式名 → 不夠再從 `lms-main-*.js`
的 webpack chunk 表把 240 個 chunk 全抓下來 grep → 建暫存章節實測）。

沒寫進 repo 的兩件事：

- 章節的新增／改名／刪除（單數 `/api/module/{mid}`）翻遍所有 bundle 都找不到，
  那幾支是更早用 DevTools Network 側錄的。要挖同類的東西直接開 F12 比較快。
- **回 200 不等於有寫進去**：`PUT /api/module/{mid}` 送 `is_hidden` 回 200，
  讀回來還是 0。每挖到一支都要讀回來比對才算數。

相關：[[tronclass-activity-types-and-payload]]、[[git-push-means-commit-and-push-main]]
