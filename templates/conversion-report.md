## 7. Required Before-and-After Comparison Table for Delivery

Include the following table in your response for every conversion and final acceptance review. Before the table, list the identified plugins, versions, target, and measurement stage. Use the same SDK, platform, plugins, and build settings for two separate instances. Take measurements after both instances have completed the same merge and optimization stages. For the converted version, take measurements from the reloaded delivery Prefab. If you measured only the Editor preview, label it “Build preview.” Do not report it as a measurement of the upload package. Replace A and B in the table with measured values. For missing values, enter “Not measured” and state the reason.

| Metric | Before conversion A | After conversion B | Change B−A | Percentage change |
| --- | ---: | ---: | ---: | ---: |
| FX animation layers | A | B | ±count | ±percentage |
| FX Animator parameter entries | A | B | ±count | ±percentage |
| Animation clips referenced by FX (deduplicated) | A | B | ±count | ±percentage |
| Total layers across all readable controllers | A | B | ±count | ±percentage |
| Total parameter entries across all readable controllers | A | B | ±count | ±percentage |
| Total Expression Parameters entries | A | B | ±count | ±percentage |
| Of which, entries with network sync enabled | A | B | ±count | ±percentage |
| SDK sync cost (bits) | A | B | ±bits | ±percentage |

- **Counting rules.** Read `layers`, `parameters`, and `animationClips` from the final controllers. For Override controllers, use the base controller’s structure and count the effective replacement clips. Include all readable controllers in Base and Special Playable Layers in the totals. Count each controller asset only once. Count parameters with the same name in different controllers as separate entries. Do not report the result as a count of unique parameter names. Identify any unreadable SDK default layers. FX is a subset of the totals. Report menu parameters, Animator parameters, NativeFT forwarding counts, and sync bits separately. For expression assets, use the actual entries, `networkSynced`, and the SDK’s `CalcTotalCost()`.
- **Calculations.** Percentage change = (B−A) / A × 100%. Round to one decimal place. A minus sign indicates a decrease. Report increases as well. Enter 0 for no change. If A is 0, enter “New” or “No change” instead of calculating a percentage. If either measurement is missing, do not calculate the difference. Compare the actual sets of settings, menus, and missing bindings. Equal counts do not imply identical contents.
- **Conclusion.** After the table, identify the layers, parameters, or clips responsible for the main increases and decreases. Describe the packages and adjustment capabilities retained. Report the differences found in Step 5, unmeasured items, and the scope of what passed. A reduction in parameter count is no substitute for functional acceptance testing.

## Supporting Evidence (Per Target)

- List the source, which components control the eyes and mouth, and the supporting evidence; the target, version actually tested, platform, build stage, and plugin/SDK versions; and the delivery Prefab, Editor adapter, required packages, and additional dependencies.
- Record the following for each item: planned ID, valid returns, duplicates, missing results, items not covered or not applicable, response relative to neutral, maximum deviation, worst-case input, and corresponding render. List raw keys, poses, five intensity levels, timing, toggles, and clients separately.
- Non-default multipliers: Multiplier｜Group/channel｜Original driver and deformation｜New driver and deformation｜Difference｜Affected region. Include the default values and the results of restoring them.
- List pre-existing behavior differences in the original version, differences introduced by the conversion, and differences separately accepted by the user in distinct categories. List unverified items and the reasons separately. Verify protection of the blueprint, scene, and other objects, as well as cross-project delivery. Report only the levels of verification completed.
