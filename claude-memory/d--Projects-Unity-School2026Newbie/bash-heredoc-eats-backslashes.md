---
name: bash-heredoc-eats-backslashes
description: "這台機器的 Bash 工具 heredoc 會把 \\\\ 吃成 \\,寫 C# \"\\n\" 或 Unity YAML \\uXXXX 會壞掉"
metadata: 
  node_type: memory
  type: project
  originSessionId: 96c0c5e1-85b3-4088-89ce-d321b6c63cb2
  modified: 2026-09-01T12:30:30.704Z
---

用 `python - <<'PYEOF'` 這種 heredoc 餵腳本時,即使引號括住,`\\` 還是會被折成 `\`。
結果:C# 字串裡的 `\\n` 變成真的換行(CS1010 Newline in constant),Unity YAML 的
`\\uXXXX` 變成真的中文字。

**Why:** 2026-09-01 改 StartMenu.cs 就是這樣炸出編譯錯誤,使用者在 Console 看到 bug。

**How to apply:** 要輸出反斜線時用 `chr(92)` 組字串,或改用 Write 工具寫腳本檔再執行。
寫完務必 `sed -n` 或 `cat -A` 回看一次。相關:[[unity-editor-refresh]]
