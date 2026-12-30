# CLOCK OUT v27 polish · Batch 01

**[v29](PROJECT_STATUS.md)**

Archived v27 comparison. Use the linked status page for current builds and the newer parking access and sound rules.

The reference is historical checkout v26, HEAD `420f6a6`, gameplay `8a739f8`, build settings `823b76e`. Batch 01 records the starting behaviour. No gameplay fixes ship in this batch. Earlier tests and streamed observations are separate evidence. Use the current [test report](TEST_REPORT.md) for run results.

## Reproducing the baseline

Use Unity 6000.3.29f1 and `Assets/Scenes/OvertimePrototype.unity`. Start a fresh Play session per review, use the CLOCK OUT menu, check each Editor review's Status before stopping, and inspect the Console. Review automation uses the separate test profile. Never reset player data. Keep local MP4s and captured frames outside Git. Archive captures before repeating a run because the Editor reuses filenames.

Slot order is 1–4, 19–22, 5–18, 23–24. Only 25 is completion. Check difficulty plays each mode and taps Load Game for each of the 24 playable slots, verifying current ID and mode. It checks availability through 25. Check and record opening separately exercises Continue after credits, replay of earlier slots, cancellation and new-story protection. These tests use simulated input and accelerated routes. They do not demonstrate a physical Android upgrade.

## Findings to compare in later batches

These are v26 reference observations. Match the same shot and gameplay state after each change. A single frame cannot establish motion quality.

| Area | Evidence and next comparison |
| --- | --- |
| Opening and 01 | DaySeated, DaySit, DayTen, DayAfternoon, DayNight and DaySleep show the side-on body at the front-facing desk. The meeting group has very similar poses at 10 AM and 1:30 PM. Night code and photo are visible. DayMissed, DayFailed, DayRetryFailed and DayAlert show 3%. The later Contacts label is set by OutbreakUI. Verify its exact visible interval in Batch 02. |
| 04 cabinet and vent | RescueClimb shows very little headroom with one foot at the cabinet edge. RescueDuct shows the rear shoe over the bent panel. Sample the full path before diagnosing clipping. In RescueRun.Tick, full stress sets Brace and blocks right movement. RescueReview explicitly checks this recovery. Update that expectation alongside the approved failure mechanic and add a short-move success test. |
| 04 coordination | RescueSwitches shows Ayaan aligned over a cabinet-mounted control. RescueRun.Threat skips the corridor patrols outside Escort, Controls and Passage, including briefing, countdown, sync and lift. Preserve safe crouched resumption when adding visible patrol movement. |
| 04 grab and pursuit | RescueGrab captures 1/5. The review gives one input, waits for timeout and confirms capture, then retries with the required count. Early success was not reproduced. RescueContact shows Sana largely obscured by the attacker even though the proximity check passes. Retest physical contact and visible layering separately. |
| 04 to 05 | Compare RescueStairs, RescueReception and RescueLobby. A narrow freestanding shutter is followed by a brightly lit reception that changes to a much darker lobby. Establish a fire door before the chase ends and match the reception views. |
| 05 and 06 | LobbyBasementButton shows the left-side B prompt while Ayaan reaches right. LobbyNoise shows cyan marks along the floor. Check physical button contact and glass motion in both directions. LobbyDescent is the earlier system fault, so it cannot settle the report about feet beneath the later closed doors. |
| 07 and 08 | ParkingB12 and ParkingDrive cover the current access and drive-out. RoadCockpit, RoadStrike, RoadRunner and RoadTree establish the cockpit, glass damage and scripted sequence. Track the exact struck character before diagnosing identity swaps. A still does not establish hearing response or cause of a rapid cover change. |
| 09 | HomeWreck shows two visible attackers. HomeClimb and HomeLanding establish pointed-bar climbing and the correct side after crossing. HomeRun and HomePanel currently treat two taps as two lane changes. Revalidate every dodge after changing this rule. |
| 10 | FinaleFrontDoor and FinaleEntrance show the house exterior still framing the interior during the crossing. Review movement through the threshold in motion. Limit changes to arrival and retain the approved remainder of the house and ending. |

## Approved direction for subsequent batches

1. **02, opening.** Rear-facing seated work through sleep, grounded chair and hands, consistent props and monitor, 10% battery and Wife on the relevant phone screens. Preserve the wife message. Compare boss-door options before changing the dark opening.
2. **03–04, early levels and shared stealth.** Vary exit views and patrol opportunities before adding mechanics. Recheck register cues, desk occlusion and gate-key alignment. Strengthen sound investigation with contained reactions behind barriers, physical sight gaps and credible search decay.
3. **05–06, Rescue.** Quiet introduction, cabinet and vent contacts, breakable grille with local vent retry, grounded props and dialogue, companion movement, separate fixed release stations, continued fair pursuit and a staged fire door. Preserve save IDs and test deliberate delay as well as success.
4. **07–08, Lobby and Detour.** Discover key in drawer, then take it from counter. Align sofa gaps, trolley and lift interactions. Foreshadow alarm, validate relay guidance against all 512 states, and vary crowd recoil. Improve maintenance setting and glass, add short lift calibration, test closed-door occlusion.
5. **09–10, garage and driving.** Preserve the battery puzzle. Add a short missing-key discovery and fictional car access and ignition steps. Prototype directional distraction only if it works convincingly. Verify engine sound, cover, headlights, cockpit, impact identity and crash readability.
6. **11–12, running and arrival.** Two deliberate taps per lane or one swipe. Rebalance speed, warnings and spacing together. Retain phone distraction. Improve sprint, turn off the main road, climb the adjacent wall with repeated UP, run inside the society and slow near the house.
7. **13–15, integration.** Confirm pause difficulty changes immediately where safe, defer otherwise. Preserve solved puzzles, active progress, saved unlocks and Continue. Finish infected variants, review pacing, then repeat regression and manual device tests. No APK or publishing without a separate request.
