---
name: waiting-on-art-assets
description: "畫面與影片等美術素材到位才會再改,所以 Build/Windows 的 exe 落後 source 是刻意的"
metadata: 
  node_type: memory
  type: project
  originSessionId: ea11617d-742a-4420-8e42-b587fbe18058
  modified: 2026-08-31T08:27:47.743Z
---

2026-08-31 起：主選單畫面與前/結尾影片還要再改一版，但要等美術把素材給使用者之後才動。

**Why:** 使用者知道 `Build\Windows\` 的 exe 落後於 source（新的上下鍵選單、按住 1 秒離開、`useLocalFile` 本機票源開關都還沒進 build），刻意先不重出版本，等美術素材一起改一次。

**How to apply:** 不要一直提醒「要重新 build」。改完程式跑 FlowTour 驗證即可（見 [[verify-without-screenshots]]）；等使用者說美術素材來了，再一起改畫面/影片並跑 `Tools ▸ Build ▸ Windows x64`（會自動複製 `Data/` 到 exe 同層）。現場人員的說明書在 `Build\Windows\操作說明.txt`，改了操作方式要同步更新它。
