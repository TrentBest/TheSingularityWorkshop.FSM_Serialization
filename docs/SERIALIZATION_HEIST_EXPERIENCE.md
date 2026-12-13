# The Serialization Heist — Playable Learning Expedition

**Status:** Interactive first-person learning prototype; shared narrative canon and final placement pending StoryBuilder review.  
**Narrative coordination:** [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21)  
**Domain work item:** [FSM_Serialization #13](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/issues/13)  
**Implementation draft:** [PR #14](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/pull/14)  
**Experience routes:** [First-person expedition](serialization-heist-fps.html) · [Original byte-crossing mission](serialization-heist.html)

## Why this experience exists

FSM_Serialization is the Workshop's explicit byte-representation boundary. A domain-owned type decides what its meaning is and how that meaning is represented; this package supplies the byte-oriented pack/unpack contracts and stream primitives.

The player is a recovery engineer inside a failing system. The original runtime object cannot cross the boundary. The visitor must inspect what matters, declare a format, create bytes, survive imperfect delivery, reconstruct a new object, and prove what happened.

**The object does not travel. Its representation does. The receiver reconstructs meaning by applying an explicit contract.**

This is not a documentation page with a game skin. The player should learn by manipulating the payload and observing consequences.

## Seven-station game loop

The opening Source Cargo console is marked by a physical, pulsing red process beacon. It remains in an unstable alarm state while the source record is at risk, then changes to a steady recovery-green signal when the semantic cargo is sealed. This feedback is presentation state in the browser teaching scene; it does not represent a live package/runtime health monitor.

The first-person facility is a connected space with progressive station unlocks. WASD moves, arrow keys turn, optional mouse look is supported, and E operates a nearby station. Each station is a local instrument with a concrete task.

1. **Source Cargo — inspect meaning.** Select the domain-owned fields `Id`, `Health`, and `PositionX`. Exclude the runtime object address, cache, and open stream. The exercise distinguishes a domain identifier from runtime object identity.
2. **Format Workbench — author the contract.** Set field order, numeric width/signedness, and byte order. The example contract is three signed Int32 values in `Id → Health → PositionX` order, little-endian. Incorrect layouts are rejected; the system does not infer a schema.
3. **Pack Chamber — create bytes.** Execute the declared layout against the example values `0x10203040`, `87`, and `-12`. The browser simulation generates the 12-byte golden sequence `40 30 20 10 57 00 00 00 F4 FF FF FF`, matching the companion .NET sample and xUnit fixture.
4. **Transit Shaft — handle imperfect reads.** Run a sequence of short arrivals (`3 + 1 + 4 + 4`) and assemble the complete fixed-width record. Then inject an 8-byte prefix and observe the expected `EndOfStreamException`. Padding, guessing, and partial reconstruction are rejected.
5. **Reconstruction Bay — recover meaning.** Decode into a new receiver object and compare the semantic values. The source and receiver must be different runtime instances while the domain fields match.
6. **Compatibility Archive — make evolution explicit.** Choose an explicit reject/version-dispatch/migration policy for an unknown format. The package does not provide a universal schema registry or migration engine; this is a format-owner responsibility.
7. **Proving Wall — distinguish presentation from evidence.** Inspect the runnable .NET consumer sample, package-backed xUnit test, and exact-candidate Package CI. The browser simulation is never represented as execution of the .NET assembly.

The expedition has eight scored checks across the seven stations. Correct actions build mastery; incorrect choices explain the consequence, incur a retry penalty, and allow the player to recover. The player can replay the full route.

## What is real, and what is simulated

The browser route is a deterministic teaching simulation using browser byte primitives. It implements the same example values, field order, widths, endianness, golden bytes, short-read scenario, truncation failure, and semantic comparison as the package-backed example. It does **not** load or execute the .NET assembly.

The companion .NET consumer sample uses `IBinarySerializable`, `MemoryBinaryStream`, `BinaryPrimitives`, and the actual FSM_Serialization contracts. The xUnit proof checks the exact 12-byte golden representation, reconstruction into a distinct object, and rejection of every truncated prefix without partially mutating the target. Package CI builds and runs that sample and the test suite.

- [Runnable .NET consumer proof](../samples/SerializationHeist/Program.cs)
- [Package-backed proof tests](../TheSingularityWorkshop.FSM_Serialization.Tests/SerializationHeistProofTests.cs)
- [Domain inventory](SERIALIZATION_DOMAIN.md)
- [Domain completeness review](DOMAIN_COMPLETENESS.md)
- [Exact-candidate Package CI #321](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/48450856618)

The primitive package currently provides:
- `IBinaryPackable`, `IBinaryUnpackable`, and combined `IBinarySerializable`;
- `IBinaryStream`, `MemoryBinaryStream`, and `StreamBinaryStream`;
- `BinaryStreamExtensions.ReadExactly`, which loops across short reads and throws `EndOfStreamException` on premature end.

It does not infer object graphs, choose domain semantics, impose a universal schema, own storage or transport, or promise arbitrary cross-version compatibility. The `.experience` container proposal and reader prototype remain separate review material, not a frozen public format.

## FSM_UserIO and the interaction boundary

The browser adapter maps device observations to application-owned semantic intent names. It is a browser-side illustration only. The package-backed consumer sample references the published FSM_UserIO `SemanticIntent` type and composes it with FSM_Serialization at the consumer layer: UserIO carries intent; Serialization handles a separate domain-owned recovery record. Neither package grants host authorization or execution permission, and FSM_Serialization does not depend on FSM_UserIO.

## StoryBuilder ownership and canon handoff

StoryBuilder owns the shared-world premise, canonical characters and voices, scene/beat order, chronology, continuity, shared scene grammar, and final Workshop destination placement. FSM_Serialization owns the byte mechanics, deterministic teaching simulation, technical claims, package-backed examples/tests, and exact evidence.

The current facility, functional crew roles, and local dialogue are provisional implementation scaffolding—not canonical story records. StoryBuilder has been asked to turn the direction into an authored narrative brief and confirm the existing `serialization-heist` destination identity, scene beats, entrance/exit links, and relationship to the Performance Laboratory. No duplicate destination ID or route is being invented here.

The target is an explorable institution in the Workshop's systems wing: a player should understand why serialization exists by experiencing the loss of runtime identity, the discipline of explicit representation, the danger of incomplete input, and the recovery of domain meaning.

## Presentation and accessibility

The primary scene now uses a procedural WebGL 3D recovery facility: a perspective first-person camera, depth-tested geometry, corridor walls/floor/ceiling, directional/emissive station lighting, and spatially placed recovery consoles. A 2D ray-cast fallback is used when a WebGL context is unavailable. This is still a teaching prototype—not a production 3D engine, live Renderer/Visualize integration, embodied avatar/hand rig, physical collision model beyond grid-constrained movement, or FSM_Execution GPU-compute path.

The experience reference is FSM_UserIO's [BLACKOUT PROTOCOL](https://github.com/TrentBest/FSM_UserIO/blob/development/docs/demos/blackout-protocol.html): a WebGL first-person field with cinematic opening, diegetic instruments, projection screens, semantic trace, and multi-source controls. raWWar's [first-person reality contract](https://github.com/TrentBest/raWWar/blob/development/docs/FIRST_PERSON_REALITY_AND_PLATFORM_CONTRACT.md) and [living-world story](https://github.com/TrentBest/raWWar/blob/development/docs/FLAGSHIP_EXPERIENCE_STORY.md) establish the higher bar: one inhabitable world, visible evidence of ongoing work, consequential interaction, and honest separation between presentation and runtime truth. This FSM_Serialization draft adopts the spatial WebGL facility and console pattern, but it is not yet at BLACKOUT PROTOCOL's level of embodiment, cinematic staging, or multimodal interaction. It claims no production Renderer integration.

The FPS arrival transition is short, silent, skippable, and bypassed when the prefers-reduced-motion media query matches. The original non-FPS mission retains its separate silent, approximately 20-second five-beat cinematic with Skip/Replay/Escape and focus management. Keyboard navigation and visible focus are required; mouse look and pointer lock are optional. The original byte-crossing mission remains available as an alternate non-FPS route.

## Current candidate validation

Implementation revision: [e4af3b52](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/commit/e4af3b52d0a4943e4b4d33cc398496cc6cff8099) on `work/serialization-fps-heist` (57 commits ahead of `development`, 0 behind). The source page now uses a procedural WebGL recovery facility with a 2D ray-cast fallback; this remains a presentation prototype, not a production Renderer/Visualize integration or FSM_Execution GPU-compute path.

- [Package CI #341](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/49027449093) passed Release restore/build, test suite, executable FSM_UserIO + FSM_Serialization consumer proof, coverage-threshold enforcement, package creation, and artifact uploads. NuGet publication was skipped.
- [Pages Preview #65](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/49027448982) passed entry-point/local-link/accessibility/gameplay/WebGL-token/JavaScript validation and uploaded an artifact-only preview (3,698,636 bytes; SHA-256 `b5fe048d2db9cec131b7be746cb20775a8fad8b86f4cb83a653b5a36332cdb9c`; expires 2026-12-26).
- [Sith Policy #190](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/actions/runs/49027446631) remains failed because the repository has five branches instead of exactly `development` and `master`: the two preserved experience-container review branches plus this FPS review branch. No branch was deleted.
- The Pages artifact is **not a public deployment**. The StoryBuilder register still has the existing `serialization-heist` destination with readiness `partial`; its current canonical route points to the already-published repository root and its related route is the original byte-crossing mission. The new FPS expedition has not been published to that route.

No merge, public Pages deployment, NuGet publication, release, master write, or branch deletion occurred.

## Acceptance gates

1. The player can complete all seven stations end-to-end and replay the expedition.
2. Cargo selection and format configuration change the resulting exercise state.
3. The browser generates the same golden bytes as the package-backed example.
4. Short reads are assembled; truncated fixed-width input is rejected without fabricated bytes.
5. Reconstruction creates a distinct object and checks semantic equality.
6. Version compatibility is presented as an explicit domain policy, not a package feature.
7. Every package behavior claim links to the actual .NET sample/tests and exact workflow evidence.
8. The browser scene remains explicitly illustrative; no live .NET, production Renderer, or GPU execution is claimed.
9. StoryBuilder reviews and authors shared canon and destination placement before the local draft is presented as canonical.
10. Keyboard controls, focus, reduced motion, skippable arrival, and no-audio operation remain usable.
