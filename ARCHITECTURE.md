#   Tween architecture

Tween provides reusable interpolation, scheduling, execution control and Unity-facing presentation players. DDD responsibility boundaries and Clean Architecture dependency direction guide the package; these folders are not separate bounded contexts.

##  Responsibilities and dependency direction

Contract owns playable, service, handle, completion and easing ports plus update/easing values. Domain owns pure easing and TweenTiming calculations: finite input validation, minimum duration/delay, nonnegative delta and normalized progress/delay advancement. App owns lane scheduling, handle/group orchestration and Task adaptation. Their asmdefs have noEngineReferences=true; Domain references Contract and App references Domain/Contract.

TweenTiming.Sample maps an absolute time interval to a scalar range, including
instant cuts. TweenSignal.Sine returns a periodic offset multiplier with no
mutable state. Neither operation advances a handle or invokes playback events.
The Editor references Domain to sample built-in easing into independent Unity
curves. Existing custom curve capture and runtime playback remain unchanged.

Framework.Unity references App/Domain/Contract and Unity.TextMeshPro. It owns target validation/value application, Update/FixedUpdate/LateUpdate delivery, concrete cases/extensions, curve configuration and designer-facing property/Group/Sequence/Animator players. Framework.Bootstrapper composes the concrete service and Unity driver through the supported Bootstrapper contracts. Samples own their demonstration UI and injection, not the reusable player implementations.

TweenCase keeps its existing type, assembly, fluent returns and protected state fields as a compatibility boundary for derived cases. Pure timing calculations are delegated to Domain without keeping a second mutable copy of playback state. Target invocation, public completion hooks and legacy state fields stay with this bridge. This is a deliberate boundary, not a claim that every state transition is already a standalone Domain model. See the [accepted decision][adr].

The manifest declares Bootstrapper 2.0.0, uGUI 2.0.0 and the Audio/Animation built-in modules actually used by runtime code. TMP uses the uGUI package and retains the Unity.TextMeshPro assembly reference. No Utils source or asmdef reference remains necessary. Public Unity target types are intentional presentation adapters, not technology leaked into the pure assemblies.

##  Execution and callbacks

The caller serializes service calls, configuration, notifications and cancellation. Unity outputs/players require the Unity main thread; there is no worker queue or automatic marshalling. Scaled and unscaled deltas are supplied to the service. Nonfinite time inputs are rejected before state mutation; negative deltas become zero. With scaled-zero skipping enabled, scaled progress and callbacks stop while unscaled playback continues. Target validation still permits destroyed-target cleanup.

An active playable cannot be scheduled twice. Playback added during a callback starts on a later Tick. Control operations act on the entries present when called, including pending entries for KillAll. Same-lane Tick reentry is rejected. Execution callback failure stops that Tick, kills the failing execution, settles its cancellation and restores scheduler state; unrelated entries remain for later Ticks. Cleanup must preserve the original execution exception.

Progress reaching the end is distinct from successful value application and the terminal notification. A handle records one execution's terminal result and detaches its notifier; replaying the underlying case does not re-open that handle. Completed and Killed are mutually exclusive until explicit reactivation/reset. Terminal observers are cleanup notifications: settle all waiters before propagating the first observer exception, without rewriting an outcome that was already published. Operational callbacks still fail the Tick immediately after required cleanup.

ToTask succeeds for normal completion and cancels for Kill/token cancellation, including an already killed handle. It releases both event subscriptions and token registration. Custom playables that need live completion notification implement INotifyTweenCompletion, and custom handles must publish their terminal events consistently. A non-notifying playable can be controlled/polled, but has no live event stream for an outstanding Task adapter.

##  Ownership and Unity players

The Bootstrapper asset is reusable configuration, not an independent global runtime scope. Existing service registrations or bound drivers are rejected. Registration/binding failure rolls back owned state. Shutdown disposes the owned concrete service, cancels its runs, removes only a matching registry entry/binding and destroys only a driver created by that bootstrap. A borrowed unbound driver survives. Disposed services reject new playback.

Players own their active handles and child subscriptions. Generic property players retain capture-on-forward/configured endpoints, direction, Snap and loop behavior. Group/Sequence track their own child playback, cancel on child Kill, and ignore stale callbacks from replaced playback. They clean up subscriptions and only stop work they started. Animator players use controller triggers/states; they are not property interpolation or reverse-time clip playback.

Framework.Unity additionally owns per-command player run tokens, Task entry points and run-aware composition. The pure scheduling/handle model is reused. Existing subclasses opt in through protected hooks; legacy player events are not execution identifiers. VisualElement opacity/scale cases own detach subscriptions only while active and reuse the normal service/handle path. The UIElements built-in module is declared explicitly. See [the follow-up decision](docs/adr/0002-player-runs-and-uitk-lifetime.md) and [the supported contract](Documentation~/async-and-uitk.md).

The game owns page/view sequencing and game-specific animation policy. Saved UITK authoring has its own definition/binding path described below; additional properties and game consumer migration remain [follow-up work][todo].

##  Prepared timelines

Framework.Unity records supported value-player trajectories without changing legacy scheduling. TweenPlayerTimeline owns reusable captured values and Sequence/Group placement; TweenPlayerControl owns one replacement execution and reserves its members/property writers. Explicit sampling evaluates saved values without invoking children or callbacks. Automatic control uses a private TweenCase through the existing App scheduler. Domain owns finite timeline/loop calculations and accepts observed spans as data; it does not know Unity targets or frames.

Live transfer preserves observed frame-boundary holds and current endpoints, cancels the old run and detaches its token ownership. Sequence can calculate successive writes to one property; parallel conflicts and mixed clocks/lanes/services are rejected before acquisition. Only three concrete consumer value players opt in initially; custom subclasses retain their existing abstract surface. See [the timeline contract](Documentation~/timeline-control.md) and [the accepted decision](docs/adr/0003-prepared-timelines-and-control-transfer.md) for capability, restoration and terminal semantics.

[adr]: docs/adr/0001-playback-rules-and-owned-lifetime.md
[todo]: Documentation~/TODO.md

##  Saved UI Toolkit authoring

UITKTweenAsset/UITKTweenNode contain reusable authoring data and a production UXML reference. Bind accepts an explicit VisualElement root, ITweenService and optional graph-wide clock/lane overrides. UITKTweenPlayer owns that binding, preparation generation, detach subscriptions and active execution. Neither the asset nor the package knows Feature/Show/Hide; those are thin sample consumer concepts.

UITKTweenTimeline freezes node values/curves, root-scoped target identity, sequential captured starts and original inline declarations. UITKTweenControl owns one automatic or directly sampled execution. Writer keys use actual element reference plus property; another bound Player's conflicting execution is rejected before replacement/writes. Detach or explicit Rebind invalidates the old preparation and cancels its execution. Restore retains capture while restoring original inline declarations, including absent declarations, rather than permanently masking USS.

The new trajectory uses existing Domain TweenTimelineTiming/easing and the App service/handle scheduler through a private TweenCase clock. Its runtime and Editor preview evaluate the same prepared graph. Its nominal composition boundaries do not rewrite legacy component scheduling/observed holds. New UITK-specific binding/evaluation remains in Framework.Unity because its values, snapshots and lifetime are Unity presentation responsibilities; no Unity types are added to Contract/Domain/App. Separate public UITK timeline/control types avoid changing the existing sealed component timeline's ownership and event contracts.

SWeetJelly.Tween.Editor is Editor-only and references Framework.Unity/App/Contract. It owns element selection, nested authoring controls, Undo/save and a disposable preview tree with a private concrete service. It restores before panel detach invalidates the binding. Numeric controls commit on Enter/focus loss. UITKTweenPreviewViewport owns a fixed logical canvas, an external uniform view transform, pointer navigation and user-local EditorPrefs. The window supplies only the production clone and a before-resize preview reset callback. Fit/Zoom/pan/window resize retain the clone and captured Tween state; logical size changes restore the preview before the new layout is prepared. View settings never enter UITKTweenAsset, production UXML/USS or runtime binding. No editor assembly is referenced by runtime. See [the contract](Documentation~/uitk-authoring.md) and [ADR 0004](docs/adr/0004-uitk-authored-definitions-and-bound-players.md).

UITKTweenEditorLayout owns nested split views and user-local panel size persistence/reset; it has no access to Tween assets or playback. The window owns hierarchy selection/disclosure, explicit child additions and validated subtree moves over the existing Children lists. All graph mutations use the existing preview restoration, Undo and asset-dirty path. Panel resizing keeps the attached preview tree and execution alive. These Editor controls add no runtime/serialized graph contract or assembly dependency.
