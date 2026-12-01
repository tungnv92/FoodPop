**Verdict: accept, with minor findings.** Levels 31–35 match the stated mechanics. I found no structural or mechanical defects in the shipped layouts. The remaining issues are about the verifier's coverage, record-keeping and statistical strength, not the levels themselves.

I didn't save this report to `Documentation/Chats`. Plan mode is on and I have no write tool, so the review is only in this chat. Everything below comes from reading files; I ran no commands.

## What I confirmed

| Level | Doubles (vertical/horizontal) | Links (far + near) | Hidden plates | Codex / Claude bot wins | Previous audited wins |
|---|---|---|---|---|---|
| 31 | 0/0 | 0 | — | 100 / 95 | same layout (identical file hash `586cbb…`) |
| 32 | 1/1 | 0 | 10 | 100 / 97 | 100 / 96 |
| 33 | 1/1 | 6 (2 + 4) | 10 | 99 / 92 | 95 / 94 |
| 34 | 1/1 | 9 (3 + 6) | 15 | 100 / 100 | 100 / 100 |
| 35 | 1/1 | 9 (3 + 6) | 17 | 38 / 36 | 40 / 33 |

- **Counts:** link counts come from `intro-revision-summary.json`. I checked hidden counts directly in each `web-only` asset (10/10/15/17).
- **Provenance:** for 32–35, the hash recorded in each bot result file matches the accepted row in its `intro-revision-Level*.jsonl`.
- **No deadlocks in testing:** every loss in all 32–35 runs, for both bots, is a capacity loss. None is a stall or timeout. A truly locked board would show up as a different failure cause.
- **Difficulty barely moved:** compared with the audited versions, the new mechanics shifted win rates only within sampling noise.

## Algorithm review

- **Far links in 33/34** (`revise-map2-intro.cjs:112`): they are same-row only, with at least one column between them. The gap allows for a wide double plate. Correct.
- **Far links in 35** (`:74`): same gap rule. The portion count leaves out the first plate's second half. That is safe only because protected link endpoints can never become doubles. It's a latent bug if that order ever changes.
- **Doubles** (`:39`, `:44`): they skip rows 0–2, merge two different foods, and cap at 4 portions. Hidden status carries over if either plate was hidden. The rule against using rows 0–2 isn't documented anywhere.
- **Hidden plates in 35** (`:88`): the code tops up to 17 but never removes any, so a baseline with more than 17 would overshoot. The actual count is 17, so no harm here.
- **Same-column deadlocks:** I checked the claim against `play-engine.js:35`. A linked group can only be picked when every column above each member is clear or belongs to the same group. Same-row far links do rule out the single-column case. However, the generator doesn't check cycles across two links (link A waiting on a plate in link B, which waits on a plate in link A). The test runs show no such locks here, but nothing in the code prevents one.

## Findings

1. **The verifier is weaker than the summary claims** (`verify-intro-mechanics.cjs:34-35`):
   - It never checks hidden counts.
   - It checks exact link counts only indirectly, through the summary output, not through an assertion. Level 32 having zero links is also unasserted.
   - For far links it only asserts "at least 2 and fewer than the total". It doesn't assert exactly 2 or 3, or same-row placement.
   - It doesn't assert that 31 is byte-identical to its previous version.

   All of these are true for the current files; they just aren't enforced.
2. **The atomic pick test is narrow** (`:43-56`). It checks the leftover plate's food type and the move count, but not that plate's position, portion count or hidden state.
3. **The Level 35 log mixes two generators.** Rows 1–9 come from the earlier randomized generator and row 11 from the current one. Rows don't record which generator produced them, and attempt numbers overlap. Running the current code at attempt 26 would not reproduce hash `ba99…`. Your note says this, but the log itself doesn't.
4. **Pilot rejections are missing from the logs.** Levels 32–34 and the earlier 35 runs have no pilot rows. Level 33 accepted attempt 17, so at least 14 attempts were rejected without a record. You've already disclosed this and the counts aren't fabricated, but the log can't show the true number of trials.
5. **Statistical limits:**
   - 95% confidence ranges at 100 plays: 38 → about 29–48; 36 → about 27–46; 92 → about 85–96; 97 → about 92–99; 100 → about 96–100.
   - Level 35's acceptance window (30–40) is roughly ±1 standard error wide. About 10 full-size runs were scored on the same seed blocks (210000/310000) before one passed, so the accepted 38/36 is probably a little optimistic.
   - On those same seeds, the two bots usually disagreed sharply on earlier Level 35 layouts (for example Codex 62 / Claude 21). Their close agreement on the winner may be partly luck.
   - Level 33's Claude 92 sits just above the >90 threshold. Earlier attempts scored 90, 88 and 82.
6. **The difficulty curve is uneven, but this predates the revision.** 34 (100/100) is easier than 33 even though it has more links and hidden plates, and then 35 drops to about 37. The audited versions had the same shape.

## Recommendations
These keep your scope (31–35 only) and your models and profiles unchanged:
- Re-run 33 and 35 once on a fresh, untouched seed block before publishing. That shows whether the accepted numbers hold up outside the seeds used for selection.
- Add the missing assertions from finding 1 to the verifier.
- Tag each log row with a generator version.

None of these block acceptance.
