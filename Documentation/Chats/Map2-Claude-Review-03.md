# Final independent review, round 3 (Claude, read-only)

**Verdict: I accept this as calibration evidence. The report has a few small aggregation and labelling defects and one design-level finding. None of them overturns the point estimates.** Both bots hit the stated targets on all 30 levels in 100 runs each. That is a bot-population result on seed blocks that were also used for tuning, not a human win rate. The report's disclaimer says this correctly.

I made no edits and ran no commands, so I could not recompute any hashes, including the model hashes. Every hash comparison below is a visual string comparison.

## 1. Codex v4 observer fixes (`tmp/human-bot.cjs`)

- **Visible-flight-only subtraction is correct.** `currentNeeds` only counts `dish.incoming` when it is in `sim.flights` (L14). The engine's `reserve()` sets `dish.incoming` with `end:Infinity` but does not push it into `flights` (`play-engine.js:53`). So a reserved direct portion is counted once, through the `chefItem` subtraction in `observe` (L17), not twice. That matches the reply.
- **The bot never reads `dish.missing`, which is engine reservation truth.** Needs come from recipe minus arrived minus visible flight. That respects the observability rule. `activeOrderMissing` in the records does use `d.missing`, but it is diagnostic only and is not used for decisions.
- **Frozen plates, both halves and columns of doubles, rejected-tap memory (2.5 s), and horizon vs stalled (L30, L33) are all present as described.**
- **Residual asymmetry (minor, not a blocker):** belt items are forgotten at random on every observation (`tracking`), but `chefItem` is always subtracted perfectly. Also, `profile.impatience` is defined (L11) but never used in `choose`. I am noting both, not asking for fixes; per your instruction, no profile changes.
- **Stalled runs stay in the denominator.** No summary in `report-data.json` contains a `stalled`, `horizon` or `timeout` cause. Every loss on every level is `capacity`.

## 2. Report aggregation (`tmp/build-map2-report.cjs`, template)

**F1. Pair keys are not normalized. This is a real presentation bug.**
- `summarize` uses `activeCustomers.join('+')` (L10).
- Codex orders `activeCustomers` by lane (L32–33). Claude orders by arrival stamp (`claude-independent-bot.cjs:450`).
- Result: Codex reports `7+6` where Claude reports `6+7`. Codex Hard50 even splits one pair into `14+15`:20 and `15+14`:2.
- The template merges keys from both bots into one table (`map2-report-template.html:26`). So Hard60 shows "7 và 6": Codex 66 / Claude 0 and "6 và 7": Codex 0 / Claude 63. It looks like the bots disagree when they actually fail at the same pair.
- Fix: sort the customer numbers before joining, and label the pair "seated at failure" rather than implying cause.

**F2. Primary-customer definitions are compatible.** Both bots use the oldest seated customer by stamp, unless a timer expired. Claude only applies the timer rule when `cause==='timeout'`; Codex applies it whenever `timeLeft===0`. No timeouts happened, so `lossByCustomer` can be compared across bots. The label should still say "oldest seated at failure", not "bottleneck cause".

**F3. Hashes are matched by eye only.** `levelHash` is recomputed from the asset when the report is built, but `summarize` never checks it against `manifest.inputHash`. `human-bot` `evaluate` does not record an input hash at all.
- For every level whose `levelHash` I saw (31–50, 55, 60), it matches the manifest string. I did not see the report hashes for 51–54 and 56–59.
- Recommendation: make the build fail if any level's hash differs from the manifest.

**F4. `webVersion` for 32–34 is hard-coded.** L16 falls back to a constant `32→4, 33→1, 34→2` when the checkpoint has no entry. Your stated shared state covers 31 v4, 35 v2 and 36–60 v1, so 32–34 may not have been re-verified this round. Mark them as such or read them from the checkpoint.

**F5. The web verification was a count, not a content check.** "64 total levels after reload" shows the levels exist, not that their content is right. A UI save may re-serialize the data. Comparing a canonical content hash per level against `inputHash` would close this.

**F6. Things missing from the report:**
- `all-runs.csv` drops Claude's diagnostics (`observation`, `decisions`, `waits`, `slips`, `zeroUsefulPicks`, `surplusPortions`, `obsMismatchDecisions`, `chefDirectDecisions`) and Codex's `activeOrderMissing`. They are only in the JSON.
- The seed blocks (Codex 210000+7919i, Claude 310000+…) are not shown.
- The manifest `attempt` counts (4112–4255 for Hard40/45/50/55) are embedded but not shown. They are the key fact for the calibration disclosure (§4).
- Manifest entries for 32–34 have no parts, mechanics, attempt or pressure fields.

**F7. Minor:** both `wins` and `causes` are taken from the bot file without checking them against the records. They were consistent in every summary I read.

## 3. Target definitions

- **Normal:** strictly more than 90 wins. **Hard:** 30 to 40 wins inclusive, with a floor of 20.
- `meetsTarget` (L10) implements this, and `runs===100` is enforced.
- Three of the twelve hard bot results sit exactly on a boundary: Hard35 Codex 40, Hard40 Claude 40, Hard45 Codex 30.

## 4. Statistical limit

With n=100, one binomial standard error is about 4.7 percentage points near p=0.35.

- **Hard:** even if the true rate were exactly 0.35, a fresh 100-run sample would land in 30–40 only about 75% of the time. At a true rate of 0.30 it would land there only about 50% of the time. A 10-point window cannot be guaranteed by 100 samples, and no holdout should be expected to pass it reliably.
- **Selection bias:** about 4,000 or more candidate layouts were scored against these fixed seed blocks for Hard40/45/50/55. The reported in-window values are therefore optimistically selected, and a holdout is likely to regress somewhat from them.
- **Fairer holdout acceptance rule:** the Wilson CI overlaps [0.30, 0.40] and the count is at least 20. The floor is meaningful: at p=0.30, P(X<20) is about 1%.
- **Normals:** Hard33 Claude got 94 (Wilson lower bound about 0.87). A true rate at or below 0.90 is not excluded.
- **Level 40:** it was changed after the freeze and re-run. That is one more calibration iteration, and the report does disclose it.

## 5. Single-customer bottlenecks (Hard55/60, and more)

The data shows hard difficulty is mostly one gate per level:

| Level | Codex losses at the gate | Claude losses at the gate |
|---|---|---|
| Hard40 | 62/62 at customer 10 | 41/60 at customer 10 |
| Hard55 | 65/65 at customer 5 | 51/65 at customer 5 |
| Hard60 | 66/66 at customer 6 | 63/63 at customer 6 |
| Hard45 | 67/70 at customer 6 | 59/63 at customer 6 |
| Hard35 | 55/60 at customer 6 | — |

- Hard55's customer 5 and Hard60's customer 6 show the same missing six-part recipe `[33,46,45,49,44,42]`. The same gate template is reused.
- Shippers never caused a loss. The lowest timer left in sampled wins was about 37–49 s, so the timer mechanic adds no pressure for either bot.

Implication: the 30–40% mostly measures whether a run gets past one early order while capacity is 10. A human who learns that gate on a retry may find the level much easier than the bot rate suggests, or may find the first attempt arbitrary. This is a design finding to disclose, not a reason to retune bot profiles.

## 6. Remaining actions (none change bots or targets)

1. Sort pair keys before joining them (F1).
2. Make the build check the hash against the manifest and fail on mismatch (F3).
3. Verify or mark the web versions for 32–34, and check web content by hash, not count (F4, F5).
4. Show seed blocks, attempt counts, the boundary-hit note and the single-gate concentration in the report (F6, §5).
5. Plan for release telemetry. Bot rates do not validate human win rates.
