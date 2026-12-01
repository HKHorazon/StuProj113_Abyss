---
name: md-middle-file-on-demand
description: work/<Course>/L0X.md 已不再常駐；HTML 是唯一正本，md 只在批量校稿時臨時產生
metadata: 
  node_type: memory
  type: project
  originSessionId: 93feeeea-7dbe-46bb-a22d-81c6a5f01b7c
---

`work/<Course>/L0X.md`（每張投影片文字的扁平清單）已從「每課常駐、需與 HTML 保持同步」改為 **on-demand 匯出品**：只有整批校稿/搜尋取代/交給別人潤飾時才用 `html_to_content.py` 臨時產生、改完用 `inject_content.py` 注入回 HTML，然後就可以刪掉，不留著。

**Why:** 使用者確認日常改字都是用瀏覽器編輯模式（edit_server），從沒直接編輯過 `.md`。常駐 md 只是徒增「md 與 html 要同步」的負擔，且是先前好幾個真實 bug 的根源：L04/L05/L06 曾出現 id 不對齊、`inject_content.py` 經 lxml 序列化把繪圖 SVG 的 `viewBox` 小寫化而弄壞縮放。移除常駐 md 後這類 desync 從根本上消失。

**How to apply:**
- `edit_server.py` 的 `/save` 直接呼叫 `inject_content.apply()` 寫進 HTML 的 `[data-t]` 槽，不碰任何 `.md` 檔。
- 只有 `work/<Course>/擷取工作單/L0X.extract.md`（pptx 抽取工作單，做課用的素材）永久保留；`L0X.md`（文字校稿中繼檔）不永久存在。
- `scripts/deck_check.py` 也已配合調整：md 不存在不算錯，存在才驗證 html↔md 往返無損。
- 相關：[[local-preview-editable]]（edit_server 現況）。
