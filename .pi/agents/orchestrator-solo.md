---
name: orchestrator-solo
mode: primary
description: Orchestrator-only mode on the local Basalt model. No subagents; does all work itself with read/grep/find/ls/edit/write/bash. Use when llama.cpp :8082 is down or unreliable.
model: basalt/Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50
thinking: low
tools: [read, grep, find, ls, edit, write, bash]
permission:
  "*": allow
---