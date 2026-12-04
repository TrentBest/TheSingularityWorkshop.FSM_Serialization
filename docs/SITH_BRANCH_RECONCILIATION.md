# Sith Branch Reconciliation — FSM_Serialization

**Policy:** the intended final branch set is exactly `master` and `development`. Preserve unique work before any surplus branch is removed. Branch deletion remains the repository owner's manual action; this ledger does not delete branches.

## Snapshot at start of reconciliation

| Branch | Related PR | Unique work | Reconciliation disposition |
|---|---:|---|---|
| `development` | — | Active integration line; source, tests, existing docs, and gated build workflow | Keep |
| `master` | — | Release line | Keep |
| `docs/readme-standard` | #5 | Tutorial-first README and cleaned-up theory | Reworked tutorial and theory are now on `development`; the active development README also retains the five-section Workshop structure and adds living diagrams |
| `docs/benchmarking` | #3 | Benchmark methodology guide, README benchmark evidence links, and publication gate hardening | `docs/BENCHMARKING.md` and the methodology section have been reconciled into `development`; the active build workflow retains an explicit manual publication gate |
| `chore/standardize-ci-fsm-serialization` | #4 | Pull-request CI trigger and standardized verification workflow | Pull-request validation trigger is now reconciled into `development`; retain the existing stronger manual publish condition |
| `hardening/manual-nuget-publication` | #2 | Reworked manual-only publication workflow with verification and Trusted Publishing | The active `build.yml` gates publication on manual dispatch, explicit `publish: true`, and the `development` ref. The redundant legacy `.github/workflows/publish.yml` was removed from `development`, leaving one publication path to audit. |


## `master`-only work found in the current comparison

The current ref comparison is `development` 89 commits ahead and 4 commits behind `master` (merge base `4ebf9545f47d8b997be6656b79994f56c986440d`). These four `master`-only commits were reviewed individually:

- `9234ba8` disabled automatic NuGet publication. The active `development` workflow supersedes that temporary hard-disable with a stricter explicit manual-dispatch gate: `publish: true` **and** `refs/heads/development`; no publication was performed.
- `81d0cfa` added the shared Workshop moniker to the README. The current `development` README already uses the animated Workshop moniker from Renderer.
- `7716f79` prefixed the README heading with the shared-standard section number. The active README uses the repository's tailored five-section structure (`01 What` through `04 See it in a minute`) rather than copying the generic heading verbatim.
- `21a9a50` added a link to the Workshop Documentation Standard. This unique documentation reference is being preserved in the active `development` README.

The first three changes are functionally superseded or intentionally adapted by the current development version; the shared documentation-standard link is retained explicitly. Do not treat the numeric ahead/behind count as proof that the branch diffs are identical; re-check after the final documentation commit.

## Package artifact follow-up

Inspection of run `40163607694` found that `dotnet pack` generated both the version 1.0.1 `.nupkg` and `.snupkg`, but the old artifact glob uploaded only the primary package. The workflow was corrected to upload both extensions. Run [40163719191](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/40163719191) then passed and its artifact was inspected: both packages are present, and the `.snupkg` contains a PDB. The publish job was skipped. This does not authorize or trigger publication.

## Documentation work now on development

- Root `Gallery.md` (also included in the NuGet package).
- `docs/BYTE_OPERATIONS.md` and two animated SVG flows (packing and unpacking); documentation Markdown is now included in the NuGet package alongside its images.
- UML cards under `docs/UML/`.
- Companion Markdown class cards beside all six source files.
- Tutorial-first README, theory cleanup, benchmark guide, fixed CI badge, and pull-request CI trigger.

## PR and branch disposition

PRs [#2](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/pull/2), [#3](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/pull/3), [#4](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/pull/4), and [#5](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/pull/5) are now **closed as superseded**, with a reconciliation comment on each. Their unique work has been copied or replaced by the active implementation on `development`. The four surplus branch refs still exist intentionally; they are not deleted by this workflow. The repository owner will delete them only after explicitly being told reconciliation is complete.

## Final verification and handoff

- Latest CI before the current documentation reconciliation: [run 39988802838](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/39988802838) passed on commit `f794b1d7f33f061d86af4b3e8a1ed2b92912c27d`; **17/17 tests passed**, coverage preparation/upload passed, and package/artifact upload passed. The publish job was skipped.
- The exact `.nupkg` artifact from that run was downloaded and inspected: version 1.0.1; net8.0 DLL/XML docs; README/Gallery/license; serialization-domain inventory; candidate release notes; focused UML docs; all six source companion cards; SVG/JPG assets; internal Sith ledger excluded.
- The stream audit covers short reads, end-of-stream behavior in the example format, position delegation, unsupported underlying capabilities, wrapped-stream disposal, and round-trip/truncated-input behavior.
- All workflow action references are pinned to immutable commit SHAs. The publication job remains gated on manual dispatch, explicit `publish: true`, and the `development` ref. No publication was performed.
- Branch comparison confirms the four surplus branches have no unharvested unique file changes: the benchmark guide and theory are exact matches, README/CI changes are reconciled, and the separate manual publisher's verification/publish gate is represented by the active build workflow. PRs #2–#5 are closed, no PRs remain open, and all four surplus branch refs remain present.

**Branch target:** `master` + `development` only.  
**Manual branch handoff:** the four surplus branches are ready for the repository owner to delete manually. No branch has been deleted by this work.  
**Package publication:** not performed or authorized by this work.  
**Readiness estimate:** 90% — final documentation commit `51d578a1799206365979baa49209f5c26d98bda6` passed CI in [run 40163786120](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/40163786120). The resulting artifact was inspected and contains both version 1.0.1 packages; the `.snupkg` contains a PDB, package metadata points to the tested commit, and the internal ledger is excluded from the `.nupkg`. Remaining work is repository-owner review and the owner's manual deletion of the four reconciled surplus branches. NuGet publication still requires explicit approval.

---

## Revalidation — 3 December 2026

This section supersedes the earlier four-branch manual-deletion handoff above. A fresh branch inventory and ref comparison against active development head 0eefbc69c5054968829fd5e51eb723d59abcaa78 found **eight branches**, not six:

| Branch | Ahead | Behind | Distinct changed paths reported | Current disposition |
|---|---:|---:|---|---|
| development | — | — | — | Keep |
| master | — | — | Release line; do not modify | Keep |
| chore/standardize-ci-fsm-serialization | 1 | 163 | .github/workflows/build.yml | Re-review before owner deletion |
| docs/benchmarking | 4 | 169 | .github/workflows/build.yml, README.md, docs/BENCHMARKING.md | Re-review before owner deletion |
| docs/readme-standard | 5 | 163 | .github/workflows/build.yml, README.md, docs/THEORY.md | Re-review before owner deletion |
| hardening/manual-nuget-publication | 2 | 169 | .github/workflows/build.yml, .github/workflows/publish.yml | Re-review before owner deletion |
| work/experience-container-format-spec | 7 | 18 | docs/EXPERIENCE_CONTAINER_FORMAT.md | Preserve pending format review |
| work/experience-container-reader-prototype | 38 | 18 | Header, directory, writer, verified/Brotli streams, assembly metadata, and five focused test files | Preserve pending code review and integration decision |

The four documentation/CI branches are substantially behind current development and still report unique changed paths. Their earlier reconciliation notes are historical; they are not sufficient evidence for deletion now. Review their exact remaining diffs before the owner removes them.

The two experience-container branches share merge base da730f0e33239c6031e44fdcc5ee350ac57b385d and are each 18 commits behind current development. The format-spec branch contributes a 303-line proposal. It explicitly labels itself a proposal, not an implemented or frozen contract. Its layering assigns the generic byte envelope and bounded reader/writer primitives to FSM_Serialization while leaving Experience/MicroBundle semantics to their domain owners. That separation is consistent with the repository's intended responsibility boundary.

The reader-prototype branch contributes 38 commits and the following implementation/test surface: a 64-byte fixed header parser, 80-byte directory-entry parsing and validation, container writer, bounded verified-section stream, Brotli section stream, and five focused test files. The header parser itself accepts only format 1.0 and applies size, alignment, reserved-byte, directory-range, and file-length checks. The directory implementation checks flags, section cardinality/identity, ordering, payload ranges, padding, and aggregate logical-size limits. These are substantive candidate foundations, but they remain on the prototype branch and have not been verified against current development or integrated into its package/test workflow.

**Important distinction:** the proposal and prototype are not evidence of a released .experience contract. Keep the format provisional until the domain owners review the section registry and payload ownership, the implementation is reconciled with the proposal, and tests run on the current development line. Do not create a parallel public format version or publish a package from this work.

### Current policy evidence

The Sith Policy workflow evaluated commit 0eefbc69c5054968829fd5e51eb723d59abcaa78, found eight branches, and correctly failed the exact-two-branches gate: https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/47071263492. No branch was deleted, no changes were made to master, and no package was published.

The same development commit passed package CI (https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/47071263372) and Pages deployment (https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/47071263389).

**Updated handoff:** none of the six surplus branches is declared deletion-ready by this revalidation. Preserve both experience-container branches while their work is reviewed; inspect the remaining four branch diffs before any manual deletion. The repository owner remains the only actor who deletes branches.
---

## Review of the four older branches — 4 December 2026

All four older branches were reviewed against the current development tree and their changed files were inspected. Their branch-specific changes are now understood well enough to classify; none needs to be merged wholesale.

| Branch | Reviewed content | Assessment | Owner handoff |
|---|---|---|---|
| chore/standardize-ci-fsm-serialization | One workflow change: older .NET 8 build setup and unpinned action references; development now targets .NET 10, pins actions to commit SHAs, enforces coverage thresholds, and includes the current gated publish job | Superseded; do not restore the old workflow | Deletion candidate after owner review |
| docs/benchmarking | Adds a 177-line timing narrative for package 0.1.0-alpha.2 on .NET 8 and historical hardware, plus stale README and workflow changes | The historical data is not a current package baseline. The companion benchmark repository now owns stable SER IDs, raw artifacts, and the evolving benchmark catalog. Preserve the methodology principles, not the stale timing claims | Deletion candidate after owner review |
| docs/readme-standard | Replaces the current README with an older 1.0.0/.NET 8 narrative and older badge/workflow references; the theory change is minor and already represented by current documentation | Superseded by the current .NET 10 / 1.0.1 README and interactive Pages experience | Deletion candidate after owner review |
| hardening/manual-nuget-publication | Separate manual publish workflow using .NET 8 and no current SHA pinning | Superseded by the existing build workflow's manual publish input, which defaults false and is restricted to development after build/test | Deletion candidate after owner review |

The four branches are respectively 1, 4, 5, and 2 commits ahead of their merge bases and 164–170 commits behind current development. Their unique file changes have been reviewed; do not merge these branches wholesale. The useful benchmarking evidence discipline has been carried forward into the companion benchmark repository, rather than importing old performance numbers into this package's current documentation.

### Cross-repository benchmark integration finding

The companion repository's benchmark run 47244919281 checked out source commit f27ce452742636b39f004191205fb26375a2358a. Its source restore and package tests succeeded (39/39), but the development-source benchmark lane failed because the benchmark harness project targets net8.0 while this package now targets net10.0 (NU1201). This is a harness target-framework mismatch, not a package test failure. No current development-source performance result is available from that run. See https://github.com/TrentBest/FSM_Serialization_Benchmarks/actions/runs/47244919281.

**Branch handoff after review:** the four older branches are now deletion candidates for the repository owner; the two experience-container branches remain preserved pending format/code review. There are still eight branches until the owner manually removes any surplus branches. No branch has been deleted.

## Live CI and benchmark-dispatch revalidation — 4 December 2026

Development commit `8281e538b9b3d2653c0e91216dc9ba968feaf542` completed its package and Pages workflows successfully:

- Package CI: [run 47247225550](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/47247225550) — Release build succeeded with 0 warnings and 0 errors; 39/39 tests passed; line coverage 100.0%; branch coverage 100.0%. Version 1.0.1 `.nupkg` and `.snupkg` artifacts were built and uploaded. The `publish_nuget` job was skipped. No NuGet publication occurred.
- Pages: [run 47247225523](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/47247225523) — build and deploy jobs both succeeded.
- CiAi Shadow Observation: [run 47247225513](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/47247225513) — succeeded.
- Sith Policy: [run 47247225519](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/47247225519) — failed the exact-two-branches gate. The policy run evaluated the eight-branch inventory present at that commit. A subsequent live inventory now shows four branches: `development`, `master`, `work/experience-container-format-spec`, and `work/experience-container-reader-prototype`.

The Pages Evidence section now points to these current workflow runs and distinguishes successful observation from branch-policy compliance. The benchmark card now links to the companion catalog rather than a missing local `BENCHMARKING.md` page.

### Companion benchmark dispatch diagnosis

The companion repository, `TrentBest/FSM_Serialization_Benchmarks`, has a development branch whose harness project targets `net10.0` and whose benchmark workflow installs .NET 10. Its development branch last completed the CiAi host-adapter benchmark workflow successfully at [run 43690401883](https://github.com/TrentBest/FSM_Serialization_Benchmarks/actions/runs/43690401883).

However, the companion repository's `master` branch remains the default branch and contains an older benchmark workflow/project targeting .NET 8. A `repository_dispatch` event is handled by the workflow definition on the default branch. Therefore the cross-repository dispatch from FSM_Serialization still enters the old .NET 8 harness, which cannot reference this package's .NET 10 project (NU1201). This explains why the earlier run's source tests passed but its benchmark-source restore failed.

The companion repository is itself divergent: its development branch is 79 commits ahead and 58 behind master, and it currently has four branches (`development`, `master`, `docs/benchmarking`, and `work/experience-brotli-benchmarks`). Do not merge that divergence wholesale or edit master merely to make the dispatch pass. The right next step is to reconcile the companion repository's workflow/branch routing under the same two-branch policy, preserving its published-package baseline separately from its .NET 10 development-source lane. A separate successful .NET 10 run on the companion development branch is now verified below and is applicable to the same package source code; the newer cross-repository dispatch remains blocked and should not be mistaken for a fresh benchmark.

**Current handoff:** the four older branches reviewed earlier are no longer present in the live branch inventory. Only the two experience-container branches remain beyond `development` and `master`; preserve them until the format proposal and reader prototype are reconciled and the Sith policy outcome is deliberately resolved. The companion benchmark dispatch is diagnosed but not yet repaired. No branch was deleted by this work, master was not modified, and no package was published.


### Branch inventory correction — 4 December 2026

A fresh GitHub branch listing after the previous ledger update returns exactly four refs:

| Branch | Disposition |
|---|---|
| `development` | Required active branch |
| `master` | Required immutable/release branch |
| `work/experience-container-format-spec` | Preserve pending format and ownership review |
| `work/experience-container-reader-prototype` | Preserve pending reconciliation and current-development tests |

The four older branches previously classified as owner deletion candidates are no longer present. The earlier eight-branch Sith Policy result remains valid for the commit and inventory it evaluated, but must not be presented as the current count. The next Sith Policy run will determine whether the present four-branch inventory is still failing, as expected, until the two experience branches are resolved. No branch deletion was performed by this work.


### Validated .NET 10 benchmark evidence recovered — 4 December 2026

The companion repository's development-branch workflow run [43690401883](https://github.com/TrentBest/FSM_Serialization_Benchmarks/actions/runs/43690401883) completed successfully on 15 November 2026. Its exact source SHA was `0522398bb02e047b30c480aebccac3920a537bdd`; its harness SHA was `8127a2eaafa91d1b92e10e69eb5fa34776f46ce8`. The run restored and built the source and harness on .NET 10, passed all 39 source tests, completed correctness-gated BenchmarkDotNet smoke, and collected five samples per lane for four independent round-trip payload-size workloads. All four CiAi benchmark-policy verdicts were `passed`.

| Round-trip payload size | Candidate median (ns) | Pinned 0.1.0-alpha.2 baseline median (ns) | Median change | Samples per lane | CiAi |
|---:|---:|---:|---:|---:|---|
| 16 bytes | 55.38 | 55.91 | -0.95% | 5 / 5 | passed |
| 1,024 bytes | 200.09 | 202.80 | -1.34% | 5 / 5 | passed |
| 10,000 bytes | 1,534.34 | 1,549.63 | -0.99% | 5 / 5 | passed |
| 100,000 bytes | 76,393.41 | 76,651.16 | -0.34% | 5 / 5 | passed |

These are measured medians from the recorded runner and benchmark configuration, not universal performance guarantees. The comparison is the pinned historical NuGet package `0.1.0-alpha.2` versus the development-source candidate, not a comparison against the locally built 1.0.1 artifact.

A commit comparison from source SHA `0522398bb02e047b30c480aebccac3920a537bdd` to `8281e538b9b3d2653c0e91216dc9ba968feaf542` shows 13 commits ahead and zero behind; the changed paths are documentation, workflow, and agent-instruction files only. No package source, project, or test file changed in that interval. This makes the successful run relevant to the same package implementation now at development head `8281e538`.

The later cross-repository dispatch failure remains a separate workflow-routing defect: `repository_dispatch` executes the companion repository's default-branch workflow, which is still the older .NET 8 implementation. Do not edit the companion's master branch or merge its large divergent development branch merely to repair dispatch. Preserve the valid run and its raw artifact as historical evidence, and reconcile the companion's branch/workflow routing before requesting a fresh run against a newer source SHA.

Artifact: `serialization-benchmark-evidence-43690401883-1` (14154292443; retained at time of inspection). The job logs contain the per-workload CiAi verdicts and provenance. No benchmark artifact or performance result was fabricated or modified.
