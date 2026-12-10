# The Serialization Heist — Experience Brief

**Status:** First playable concept / domain-owned design draft  
**Narrative coordination:** StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21)  
**Domain work item:** [FSM_Serialization #13](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization/issues/13)  
**Experience routes:** [First-person caper](serialization-heist-fps.html) · [Original mission](serialization-heist.html)

## The premise

A valuable object must cross a boundary. Its process is shutting down; references, open handles, caches, and runtime identity cannot follow. The recovery engineer has one chance to preserve the information that matters.

The visitor inspects the source object, decides what is meaningful, constructs its byte representation, transmits only bytes, and reconstructs a new object on the far side.

**The object does not travel. Its representation does.**

Bytes do not explain themselves. A reader recovers meaning only by applying a known representation contract.

## StoryBuilder relationship

StoryBuilder owns the narrative wrapper: mission framing, scene progression, authored choices, character/voice, continuity, replayable campaign structure, and Workshop navigation.

FSM_Serialization owns technical truth: byte-stream contracts, Pack/Unpack behavior, exact-read semantics, examples, tests, and supported-guarantee boundaries. Serialization defines representation, not destination authority: successful packing, storage, transport, composition, or loading does not grant permission to publish into the parent Workshop namespace. Parent admission belongs to the Workshop Experience; child ecosystems retain authority over their own namespaces.

This browser mission remains a **pedagogical simulation** of the package's documented principles. It uses browser byte primitives to make the mechanics visible; it is not executing the .NET package. A package-backed xUnit fixture now exercises the real .NET contracts in [SerializationHeistProofTests.cs](../TheSingularityWorkshop.FSM_Serialization.Tests/SerializationHeistProofTests.cs): exact golden bytes, reconstruction into a distinct object, and rejection of every truncated prefix without partial target mutation. The browser simulation and the .NET test are separate proof surfaces; neither is presented as the other.



## FSM_UserIO integration boundary

The heist's browser surface receives device-specific observations (keyboard codes and pointer movement). Its small browser adapter maps those observations to application-owned semantic names such as `heist.move.forward`, `heist.crew.briefing`, `heist.security.disable-loop`, and `heist.vault.recover-ledger`. This is a presentation-side mapping for the browser prototype; it does not load the .NET assembly and is not itself the FSM_UserIO package.

The package-backed consumer proof references the published `TheSingularityWorkshop.FSM_UserIO` `0.1.0-alpha.1` package and creates real `SemanticIntent` values from the same heist interaction vocabulary. The source adapter translates a physical/software observation; FSM_UserIO carries the semantic intent; the consuming application remains responsible for interpreting, validating, authorizing, and executing it. An intent is not permission.

FSM_UserIO remains outside the FSM_Serialization library's dependency graph. The sample composes both packages as a consumer: UserIO carries semantic interaction, while Serialization supplies the byte boundary for a separate domain-owned recovery record. The intent itself is not silently serialized as part of that record.

## Visitor arc

1. **Arrival — the disappearing object.** A process is going dark. The visitor must preserve meaning without carrying the original runtime object.
2. **Cargo inspection — what deserves to survive?** Choose semantic fields; exclude caches, open streams, sockets, and object identity.
3. **Format design — bytes need a grammar.** Define field order, widths, byte order, and encoding. The domain owner—not a generic serializer—owns these decisions.
4. **Pack — turn meaning into a sequence.** Reveal offsets, widths, values, and hexadecimal bytes.
5. **Transit — the boundary is not always kind.** Control how many bytes arrive. A truncated fixed-width read must fail safely; never pad or guess.
6. **Reconstruction — a new object, preserved meaning.** Compare semantic invariants, not object reference identity.
7. **Evolution — tomorrow's reader.** Distinguish semantic version, representation/format version, and dependency version. Compatibility is an explicit policy: strict rejection, version dispatch, migration, or a documented compatibility window.
8. **Debrief — prove what happened.** Show chosen layout, simulated bytes, transfer completeness, reconstruction result, and links to source/tests/theory/evidence.

## Game mechanics

- **Original mission arrival:** the non-FPS byte-crossing route begins with a silent, approximately 20-second five-beat cinematic: signal loss, runtime identity boundary, semantic selection, explicit byte contract, and recovery. It supports Skip, Replay, Escape-to-skip, focus management, and a reduced-motion presentation that shows all five beats without animation.
- **FPS arrival:** The Quiet Byte uses a deliberately shorter Level 08 elevator transition (2.2 seconds at normal motion), with an explicit Skip control. When `prefers-reduced-motion` is enabled, the transition completes immediately and its shaft animation is suppressed. The skip control receives focus when the arrival opens, Escape also skips it, and focus returns to the mission canvas when it closes; the browser route has no audio dependency.
- These are two distinct arrival treatments, not one shared five-beat cinematic contract. The FPS route's crew/dialogue remains local draft material pending StoryBuilder's narrative review.
- Each scene unlocks after a meaningful decision or inspection.
- Score rewards correct semantic selection, explicit layout, rejection of truncated data, and understanding of round-trip identity.
- Replay lets visitors change byte order or deliberately damage the transfer.
- Short reads, missing bytes, and compatibility mismatches are visible incidents with explanations—not arbitrary red X marks.
- No trivia gate: visitors manipulate a representation and observe the result.
- Keyboard operation, visible focus, reduced-motion support, readable contrast, and no audio dependency are required.

## Technical truth and scope

The repository currently provides:
- IBinaryPackable, IBinaryUnpackable, and their combined IBinarySerializable capability;
- IBinaryStream, MemoryBinaryStream, and StreamBinaryStream;
- exact-read behavior that loops across short reads and throws EndOfStreamException when input ends early;
- tests for byte fidelity, stream positioning, short reads, and disposal.

The primitive package does **not** define a universal schema, infer object graphs, own storage or transport, choose application semantics, or provide a schema registry/migration engine. Determinism, canonicalization, compatibility, resource limits, and atomic reconstruction must be specified by the domain format owner where needed.

The separate .experience container proposal and reader prototype remain review material, not a frozen public format contract. They are not prerequisites for this first mission.

## Ownership map

- **StoryBuilder:** mission narrative, scenes, choices, voice, continuity, replay structure, Workshop navigation.
- **FSM_Serialization:** byte-operation truth, domain examples, tests, implementation claims, technical evidence.
- **FSM_UserIO:** semantic interaction carrier used by the consumer sample; it does not own browser events, heist policy, or execution.
- **GUI / GUI.SVG / Renderer / Visualize:** possible later presentation tools only where a real model or interaction contract exists; no fake live telemetry.
- **Host / storage / transport:** separate boundaries, not silently absorbed into serialization.

The mission should become a destination in the Workshop's systems wing and connect naturally to the Performance Laboratory while retaining FSM_Serialization's distinct identity.

## Acceptance gates

1. Browser mission completes end-to-end on desktop and mobile.
2. Every displayed byte is generated from selected values and explicit layout.
3. Truncated fixed-width input is rejected; partial data is never silently reconstructed.
4. Round-trip comparison distinguishes semantic equality from object identity.
5. Browser model is labelled illustrative and links to the real .NET implementation/tests.
6. Keyboard navigation, reduced motion, and no-audio operation work.
7. Pages build/deploy evidence is separate from package CI evidence.
8. Map the scenes to StoryBuilder’s shared grammar: Threshold (arrival), Encounter (cargo and pack), Understanding (byte report and reconstruction), Experiment (byte order and damaged transit), Adaptation (developer field assignment), and Passage (Performance Laboratory / StoryBuilder Archive).\n9. StoryBuilder reviews scene grammar and destination placement before narrative canon is declared.


## First-person caper direction — The Quiet Byte

The next presentation layer is **The Quiet Byte**, a first-person infiltration caper. It borrows the ensemble rhythm of a coordinated heist: the Fixer manages comms and timing, the Ghost creates a security blind spot, and the Architect knows the byte grammar. The visitor begins with a cinematic elevator descent into Level 08, physically moves through the facility, interacts with each crew objective, and recovers the semantic ledger.

The FPS route is an illustrative browser scene with a ray-cast environment, animated elevator descent, keyboard movement, mouse look, proximity prompts, crew dialogue, semantic-intent labels, and a mission debrief. It is not a live .NET package execution, a production 3D engine, or a GPU Renderer backend. Its architectural inspiration is explicit:
- **Visualize:** authored environment composition and meaningful scene elements, without claiming production volumetric effects.
- **Renderer:** observer-relative representation and staged detail/reveal, without claiming a concrete graphics API or GPU execution path.
- **Dungeon / SingularityCity:** first-person spatial orientation, environmental storytelling, and a sense of entering a place rather than navigating a document.

The original browser mission remains available as a detailed mechanics fallback. The FPS debrief links the visitor back to the package-backed .NET evidence. The story wrapper and shared campaign continuity remain StoryBuilder's responsibility; FSM_Serialization owns the technical truth of the byte boundary.

Acceptance for this presentation:
1. The visitor sees the short elevator descent, can skip it, and can move, turn, and interact using keyboard controls; reduced-motion preference bypasses the wait and animation, mouse look is optional, and pointer lock can be released.
2. Crew dialogue advances only when the corresponding mission objective is completed.
3. The scene does not claim the browser simulation is executing the .NET package.
4. The debrief distinguishes the educational scene from the package-backed test proof.
5. The original mission remains reachable as a non-FPS fallback.
6. The browser adapter's semantic vocabulary matches the package-backed .NET consumer sample, while the actual `SemanticIntent` type is exercised in CI through the FSM_UserIO package.
