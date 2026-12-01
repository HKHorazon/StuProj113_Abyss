---
name: no-css-uppercase-identifiers
description: Never apply text-transform:uppercase to slide elements that can hold code identifiers (class/script/method names)
metadata: 
  node_type: memory
  type: feedback
  originSessionId: 7c2d41da-a7bf-49bc-82f7-5d5167dc3792
  modified: 2026-08-07T14:28:43.734Z
---

Never style a title/name/heading class with `text-transform: uppercase` if its text content can be a code identifier (C# class name, script filename, method name, etc.) — e.g. `GameStateUI`, `BoxCollider2D`, `SetActive`. Uppercasing destroys real casing and is factually wrong for a class name shown to students.

**Why:** In `display/2DGameDevelop/style.css` and `display/GameEngine/style.css`, `.card-title` (and the same-pattern `.flip-title`, `.vs-name`, `.auth-name`, `.arch-label`, `.stat-label`, `.cb-heading`) all had `text-transform: uppercase !important`, which rendered `GameStateUI`/`SpawnProtection` as `GAMESTATEUI`/`SPAWNPROTECTION` on a slide. User flagged this as a hard rule to never repeat. Fixed by removing `text-transform: uppercase` from those classes in both stylesheets (kept `letter-spacing`/`font-family` for the visual identity).

**How to apply:** 不准在任何可能放程式識別字的元素上 `text-transform: uppercase`——**包含 `.slide-tag`（eyebrow）和 `thead th`**（曾被當裝飾放行，結果 `.meta`→`.META`、`deltaTime`→`DELTATIME`）。要強調用 `letter-spacing`/`font-weight`/`font-family`。改 CSS 這一層，不要逐頁在 HTML 補 `style="text-transform:none"`。完整規則在 repo `CLAUDE.md` 硬規則 4。
