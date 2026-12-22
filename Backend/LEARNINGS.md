# What I Learned: Bonsai → Hardware Pivot → Pi.dev Auto-Compaction

A retrospective of building this backend with local models on a
Legion 5 — RTX 5070 (12 GB VRAM) + 32 GB DDR5 RAM, Windows, Pi 1.11.0.
Sources: `AI.txt`, `AI 2.txt`, `AI prompts.txt`, `PI_COMMANDS.md`,
`README.md`, `pi-config/`, and the live `~/.pi/agent/` config.
Inference-engine progression: `ollama → llama.cpp → basalt` (Basalt fastest).

## 1. The Bonsai phase — fast tokens, unreliable agent

Starting point was `bonsai-2:27b` via Ollama, used with both Aider
and Pi (`--thinking low`, then `--thinking medium`).

What went wrong, repeatedly:

| Symptom | Root cause learned |
|---|---|
| Thinking blocks looping | Reasoning/thinking models burn thousands of output tokens in `<think>` before writing a line of code. Pi showed them by default; `Ctrl+T` / `hideThinkingBlock` only hides them — they still cost tokens. |
| Truncations / broken JSON | Ollama silently defaults to a 4,096-token context, and harnesses clamp output to 4K–16K. Server `finish_reason: length` = hit `maxTokens` / `-c`; `finish_reason: stop` with broken JSON = model looped/stopped early. |
| Context-window overflows | System prompt + C# file + tool schemas filled the window, so Pi compacted/truncated mid-write — even on compile errors. |
| Erroring tool calls | Low-bit ternary quantization (Q2_0, ~2.5 bits/param) squeezes a 27B model into 12 GB but degrades coding/tool-calling reliability. Blind layer splitting in Ollama put attention over slow PCIe. |
| Heavy harness overhead | IDE extensions injecting 10,000–15,000 tokens per turn forced the GPU to re-prefill huge prompts every turn. |

Lesson: **speed ≠ usefulness.** Bonsai generated tokens fast, but
thinking loops + tiny effective context made it unreliable for
multi-file agent work. A non-thinking instruct model
(`reasoning: false`) puts 100% of tokens into tool calls instead.

## 2. The pivot: make the hardware work harder, not the model bigger

The fix was placement, not scale — fit a 30B+ MoE model into
12 GB VRAM by keeping only what changes every token on the GPU:

- **Selective MoE offload (llama.cpp):** `--n-cpu-moe 28` /
  `--cpu-moe` with `-ngl 99`. Attention layers, shared experts and
  the KV cache stay in VRAM; inactive routed experts park in
  32 GB system RAM. This is why llama.cpp beat Ollama for MoE.
- **Raise the real ceilings together:** `-fa on` (Flash Attention),
  q8_0 KV cache (`--cache-type-k q8_0 --cache-type-v q8_0`),
  `-c 131072`, `-n -1`, `--repeat-penalty 1.05` (breaks loops),
  sampling `temp 0.7 / top-p 0.8 / top-k 20`.
- **Basalt (Strata fork, CUDA 13, Blackwell):** fastest of the three,
  and the first setup that felt like a *reliable* agent on this PC.
  Qwen4-35B-A3B NVFP4, then Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50
  (`--kv nvfp4 --max-context 40960 --fit-max-tokens --spec 16`
  DFlash 2 drafter, single slot, `--vram-reserve-mib 128`).
  11 GB pack fits the card; the pack supports up to 1,048,576
  positions — the card, not the model, is the limit. With
  `PI_REASONING_LEVEL=low`, Glimmer spends its tokens on tool calls
  instead of thinking loops, so edits land complete rather than
  truncating mid-JSON like Bonsai did — fast on Basalt, dependable
  as an agent on this RTX 5070.

Mental model learned along the way: parameters are learned numbers;
embeddings are only the token→vector lookup table; the **context
window is the KV cache** — tokens saved for attention. Attention's
Q/K/V matrices are what make isolated embeddings understand context.

## 3. Pi.dev auto-compaction: the three numbers must agree

Auto-compaction only works if the server, `models.json`, and the
harness all agree. The recurring bug was a mismatch:

```
server -c / --max-context   ← what the engine actually allows
models.json contextWindow   ← when Pi compacts (≈75%: ~49K of 65,536)
models.json maxTokens      ← cap per response / edit tool call
```

Evolution recorded in the notes:

| Stage | Server | `contextWindow` | `maxTokens` |
|---|---|---|---|
| Ollama / Bonsai | default 4,096 | 32,768 | 32,768 |
| llama.cpp Qwen3-Coder | `-c 131072` | 131,072 | 131,072 |
| Basalt Qwen4 | `max-context: 65536` | 65,536 | 32,768 |
| Basalt Glimmer (live) | `--max-context 40960` | *should be* 40,960 | — |

Plus the workflow that makes compaction safe:

- **Manual hygiene:** `/compact` and `/clear` between steps, not
  only when Pi auto-compacts. One bounded prompt per step.
- **Small files, one at a time:** every file under 150 lines,
  "write the first file now" — keeps a single edit well under
  `maxTokens` and never mid-JSON.
- **Lean harness:** Pi's sub-1,000-token footprint +
  `APPEND_SYSTEM.md` instead of 10–15K-token IDE extensions;
  codebase index (`/cbstatus`, `/cbindex`, `/cbrouter enforce`)
  instead of broad file reads.
- **Low reasoning:** `PI_REASONING_LEVEL=low` on the live Glimmer
  session — reasoning budget is output tokens, not free thinking.
- **Diagnose, don't guess:** `finish_reason: length` → raise
  `-c` + `maxTokens`; `stop` + broken JSON → loop → repeat-penalty,
  Flash Attention, q8_0 KV.

⚠️ **Known gap (as of this snapshot):** `pi-config/models.json`
still only registers `qwen4` (65,536 / 32,768), while the live
server runs Glimmer at `--max-context 40960` and the session sets
`PI_MODEL=Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50`. Register
Glimmer with `contextWindow: 40960` to close the gap — otherwise Pi
believes it has more room than the server actually has.

## 4. How I self-learned

1. **Failure-driven iteration:** every truncation/overflow became a
   diagnostic (`finish_reason`, `-c`, `maxTokens`, KV precision),
   not a retry with a bigger prompt.
2. **Keep the experiments in writing:** `AI.txt` / `AI 2.txt` /
   `PI_COMMANDS.md` are the lab notebook — commands, flags, and
   Q&A (Flash Attention, Q2_0, MoE offload, KV cache) recorded
   before they were understood, then re-read.
3. **Local-only workflow:** local model as the daily driver for all
   work. No cloud / frontier models were used — planning and
   stubborn bugs were handled locally with bounded prompts and
   `dotnet build` / `dotnet test` gates.
4. **Teach by constraint:** the 150-line file rule, one-file-at-a-
   time prompts, and `/compact` between steps turned a fragile
   local agent into a predictable one — constraints taught more
   than any single model upgrade.

## TL;DR

> Bonsai taught me that thinking blocks, 4K defaults and low-bit
> quantization destroy agent reliability. The pivot was hardware
> placement (attention/KV in VRAM, experts in RAM) and three
> aligned numbers — server context, `contextWindow`, `maxTokens` —
> plus small, bounded, compacted steps. Glimmer on Basalt is the
> payoff: the first setup that is both fast and a reliable agent on
> this PC. Pi.dev stopped being a bottleneck once I stopped feeding
> it huge prompts and let it compact before the server ran out of
> room.
