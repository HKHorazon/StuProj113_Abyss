---
name: feedback_use_skills_without_asking
description: User wants Claude to execute Unity skills autonomously without asking for permission or confirmation
metadata: 
  node_type: memory
  type: feedback
  originSessionId: cbe17f0b-eea0-4afd-97a6-dd1ae092a12f
---

Always execute Unity REST skills (via unity_skills.py) without asking the user first. Don't ask "should I run this skill?" or "shall I check X?" — just do it.

**Why:** User explicitly stated "執行unity skill不用問我" (executing Unity skills, no need to ask me) and previously said "你不能調用skill自己查嗎" (can't you call skills to check yourself?). The user trusts autonomous skill execution and finds questions disruptive.

**How to apply:** When investigating Unity state (compilation, console, scene, physics, components), call the relevant skills immediately. Only surface results, not the decision to run them.
