# Dependabot release review

All 18 open Dependabot PRs were inspected through current GitHub metadata and their embedded upstream release/changelog links. There are no open non-PR issues. No update is selected, merged or silently called tested by this release-preparation change. Official audits of the exact candidate are separate gates; disabled Dependabot alerts do not mean zero alerts. Recheck immediately before release.

The small release update set is **empty pending a demonstrated affected advisory**: preserve the tested .NET 10 / Vue 3 lock graphs. Patch/minor and Actions security maintenance remain worthwhile follow-up work, each in a separate PR with actual complete checks. No compatibility claim below substitutes for installing/testing the proposed version.

| PR | Update | Classification and release decision |
| --- | --- | --- |
| [#1](https://github.com/annnettka/HARDORA/pull/1) | download-artifact 7.0.0 → 8.0.2 | Security-sensitive major Actions change: notes change digest mismatch from warning to error, ESM/direct artifact behavior. Prioritize separate source/receiver compatibility review; deferred here. |
| [#2](https://github.com/annnettka/HARDORA/pull/2) | setup-dotnet 5.4.0 → 6.1.0 | Major action; notes include dependency vulnerability fixes/cache behavior and ESM. Review current pinned action's affected dependencies, not a blanket claim the app is vulnerable. Deferred separate CI PR. |
| [#3](https://github.com/annnettka/HARDORA/pull/3) | checkout 6.1.0 → 7.0.1 | Security-sensitive major action: fork-trigger guards, escaping and ESM changes. Preserve credential non-persistence/history behavior; separate PR. |
| [#4](https://github.com/annnettka/HARDORA/pull/4) | setup-node 6.5.0 → 7.2.0 | Major action; token endpoint handling and dependency changes warrant security review. Verify Node 24/cache and all runners separately. |
| [#5](https://github.com/annnettka/HARDORA/pull/5) | upload-artifact 6.0.0 → 7.0.2 | Major action: direct upload/archive semantics. Coordinate uploader/downloader and archive validation; not an automatic patch. |
| [#6](https://github.com/annnettka/HARDORA/pull/6) | admin Vue 3.5.44 → 3.5.48 | Same-line patch; notes include compiler/compat fixes. Low-risk candidate only after both SPA graphs/compiler and visuals are tested together with #13. Deferred. |
| [#7](https://github.com/annnettka/HARDORA/pull/7) | TS ESLint parser 8.72.1 → 8.77.0 | Same-major tooling minor; syntax/parser diagnostics change. Check ESLint 10/TS compatibility and Vue extraction. Deferred. |
| [#8](https://github.com/annnettka/HARDORA/pull/8) | admin plugin-vue 5.2.4 → 6.1.2 | Breaking major/build-tool coordination; notes include OXC/context/sourcemap behavior. Do not upgrade one SPA's pipeline independently without peer review. |
| [#9](https://github.com/annnettka/HARDORA/pull/9) | vue-tsc 3.3.14 → 3.4.5 | Same-major minor; release notes move Volar 2.4→2.5 and warn of some ecosystem peer conflicts. Not unconditionally compatible; deferred type-check PR. |
| [#10](https://github.com/annnettka/HARDORA/pull/10) | admin Vite 6.4.6 → 8.4.6 | Breaking major bundler migration; Windows/asset/CSS/module behavior and plugin peers need a dedicated both-SPA verification slice. |
| [#11](https://github.com/annnettka/HARDORA/pull/11) | TypeScript 5.9.3 → 7.1.2 | Major compiler/toolchain transition; coordinate vue-tsc, parser and modules. Not needed to label v1.0.0. |
| [#12](https://github.com/annnettka/HARDORA/pull/12) | Vue Router 4.6.4 → 5.7.7 | Breaking major; notes explicitly list parser/unplugin changes. Navigation, aliases, scroll, lazy loading and all journeys require dedicated review. |
| [#13](https://github.com/annnettka/HARDORA/pull/13) | storefront Vue 3.5.44 → 3.5.48 | Patch coordinated with #6; low-risk proposal, not tested release input. |
| [#14](https://github.com/annnettka/HARDORA/pull/14) | ClosedXML 0.105.0 → 0.105.1 | Pre-1.0 patch adjusts SixLabors.Fonts range to [1.0.0,3.0.0). Review resolved transitive/licensing changes and workbook round trips/limits. Deferred. |
| [#15](https://github.com/annnettka/HARDORA/pull/15) | dotnet-ef 10.0.16 → 11.0.1 | Major tool/runtime mismatch for selected EF 10 line. Embedded notes point at general .NET releases, not proof of compatibility. Defer to a separately approved migration. |
| [#16](https://github.com/annnettka/HARDORA/pull/16) | BCL.Cryptography 10.0.16 → 11.0.1 | Major .NET dependency; current explicit 10.0.16 override already addresses the recorded older advisory. No need to detach from the serviced .NET 10 line without new affected evidence. |
| [#17](https://github.com/annnettka/HARDORA/pull/17) | EF Tools 10.0.16 → 11.0.1 | Major; keep EF runtime/design/tool/provider alignment. No historical migration rewrite. |
| [#18](https://github.com/annnettka/HARDORA/pull/18) | Telegram.Bot 22.9.5.3 → 22.10.5.2 | Same-major update, but embedded notes explicitly report no notes for this range. Compatibility NOT VERIFIED; review API diff and poll/retry/checkpoint controls before separate PR. |

Review order: confirmed affected advisories first; security-sensitive action source/dependency review (#1–#5); paired Vue patches (#6/#13), ClosedXML patch (#14); minor tooling (#7/#9); Telegram with missing notes (#18); dedicated frontend majors (#8/#10/#11/#12). Defer .NET/EF 11 (#15–#17) absent a coordinated approved platform migration. A future selected update must use a separate PR, deterministic locks, complete relevant local/hosted checks and owner review; never merge automatically.

Primary release information is linked in each Dependabot PR to the corresponding upstream releases/changelog. Reported action dependency fixes are security-sensitive review leads, not confirmed current application advisories. The exact candidate's official npm/NuGet feeds and scanner results determine its tested findings at that point in time.
