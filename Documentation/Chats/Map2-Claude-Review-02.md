# Claude review 02

I ran the authorized batch: my bot (claude-hb-1.0.1) loaded the engine on its own and played all 30 levels (31–60) 100 times each from seed 310000. Codex's results come from its existing files (seed block 210000); I did not run the Codex bot. Hard levels 40 and 45 fail for my model (8 and 0 wins, against the "never below 20" rule). Hard 35, 50, 55 and 60 sit in 30–40 for both bots, but with 100 runs that only means "consistent with the band", not proven.

## Fixes to my bot
- **Loader:** it now reads `lib/js-yaml.min.js`. The runner refuses to start if the engine is already loaded, so this run really used the standalone path. Replaying with the old 1.0.0 observation matched the archived 1.0.0 runs exactly (100/100) on the 16 levels whose layouts haven't changed.
- **Observability:** engine `missing` always equals recipe − arrived − incoming, so a direct rebuild would be identical. But `incoming` also holds the chef's direct-serve reservation, which isn't on screen (it's not a flight, and the order card shows only recipe + arrived). 1.0.1 now subtracts only visible flights, and treats the plate in the chef's hands like a belt item the player may remember.
  - The two views differ only while the chef holds such a plate: 0–2 decisions per run, mostly on Hard.
  - Win changes against 1.0.0 on the same layouts are within noise: 35 went 35→33, 40 9→8, 50 38→36, the rest are unchanged.
  - No weights or population parameters changed; it is marked as a new version and all levels were rerun.
- **Broths:** I was wrong. There are exactly six broths, IDs 28–33; Mala at 35 is the fifth and Chicken at 38 the sixth. I retract my "last broth at 42" and "all six only at 58/60" proposals.
- **Your initial numbers (31=81, 35=0):** those are from older layouts. The Level 31, 35 and 39 files were rewritten a few minutes after my 1.0.0 archive. On current layouts 1.0.0 scores 95 and 35. All earlier failures are kept.

## Results (wins out of 100)
| Level | Mode | Claude 1.0.1 (95% range) | Codex v3 (95% range) |
|---|---|---|---|
| 35 | Hard | 33 (24.6–42.7) | 39 (30.0–48.8) |
| **40** | Hard | **8 (4.1–15.0)** | 40 (30.9–49.8) |
| **45** | Hard | **0 (0–3.7)** | 40 (30.9–49.8) |
| 50 | Hard | 36 (27.3–45.8) | 37 (28.2–46.8) |
| 55 | Hard | 35 (26.4–44.7) | 35 (26.4–44.7) |
| 60 | Hard | 37 (28.2–46.8) | 34 (25.5–43.7) |
| Normal (all others) | Normal | 94–100 | 95–100 |

- Every Claude loss was a full belt (capacity); there were no timeouts or stalls.
- On Normal levels the point estimates are above 90, but the lower bounds for Level 31 (88.8) and Level 33 (87.5) are below 90.

## Why the two bots disagree
They split only on 40 and 45. On those levels, one or two customers (40: customer 6; 45: customers 6 and 7) need a long dig through plates nobody currently needs. The gap comes from the models, not from a single bug:
- **Codex v3** always waits when no useful plate is available and the chef or belt is busy. It can't make a mistake while waiting, and its weakest player is about as good as my average tier.
- **My bot** draws a random mistake on every check, including the checks while it waits. A mistake can pick the only legal plate even when it fills the belt. Traces show exactly that: Level 40 skilled player at t=138.6s and Level 45 skilled player at t=143.1s. Waiting also gets steadily less attractive, so after 10–15 seconds without visible change it takes clearly bad picks.

I think my model overstates losses on these dig-heavy levels and Codex understates them. Neither is checked against real players. This is based on six traces plus aggregate counts; I ran no ablations because the parameters are frozen.

My skilled tier also does worse than casual on 40 (0/15 vs 5/50) and 50 (3/15 vs 17/50). That isn't significant with 15 players, and I haven't confirmed why.

## Codex v3 defects (from reading the code)
- **Medium:** while the chef holds a direct-serve plate, Codex subtracts it twice. It counts the hidden reservation and then the chef's plate again, so it undercounts that ingredient.
- **Low–medium:** it allows a pick one portion over free space without checking that some order can accept that portion now. It has no memory of refused plates, so it retries them.
- **Latent:** frozen plates aren't filtered out; none of the 31–60 layouts have frozen plates yet.
- **Labels:** Codex records a win as `won` (mine use `win`), and both its time limit and idle stop are recorded as `stalled`. Normalize these before combining cause tables.
- **Minor:** when peeking below a plate, it ignores the second column of wide plates and the second half of doubles.

## Level pressure changes
- **40:** make customer 6's ingredients reachable with less digging.
- **45:** break the 6→7 chain so customer 7's ingredients don't sit under customer 6's extra plates.
- **60:** all 63 of my losses are at customer 6 and skilled players win 15/15, so it's a single skill gate. **55** is similar but milder (51 of 65 losses at customer 5).
- **35 and 50:** losses are more spread out; these are the healthiest Hard drafts.
- Hard should require both bots at 20 or above, with no averaging.

## Caveats
- With 100 runs, the 95% range is about ±9–10 points near 35%, so 30–40 can't be shown from one block.
- Levels chosen using these same seeds need a fresh seed block (e.g. 320000+) for any acceptance run.
- These are web-engine bot results, not Unity and not humans.

One error in my review file: the Level 35 Codex range reads 29.9–48.9; the correct value, in `summary.json`, is 30.0–48.8. I couldn't fix it because only the batch command was authorized.

Files are in `E:\FoodPop`:
- `tmp/claude-independent-bot.cjs`
- `tmp/claude-run-batch.cjs`
- `output/Map2Playtests/claude-bot-model.json`
- `output/Map2Playtests/claude-review-round2.json`
- `output/Map2Playtests/claude-independent/` (manifest with hashes, `summary.json`, all run records, 29 traces, legacy replays)
