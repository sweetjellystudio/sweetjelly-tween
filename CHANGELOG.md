# CHANGELOG

## 2.4.0

* [Added] Absolute-time scalar sampling and stateless sine signals in Domain.
* [Added] Preview an easing preset and copy it into an editable UITK curve with Undo.
* [Fixed] Use Unity 6.3 entity IDs when opening UITK tween assets and remove an empty folder's stale metadata.

## 2.3.2

* [Added] Named Editor panels, user-local resizable layout with Reset Layout, wrapped Inspector guidance and horizontal scrolling for long element/tween names.
* [Added] Collapsible Tween hierarchy, explicit Group/Sequence child authoring and Move To parent selection with subtree-preserving Undo/Redo.
* [Fixed] Accept normal panel-pixel rounding when checking preview canvas readiness at fractional DPI, so sizes such as 1170×2532 at 125% scale can play instead of waiting indefinitely.

## 2.3.1

* [Added] Editor-only fixed preview Canvas Width/Height with persisted user-local settings, uniform Fit/Zoom, wheel navigation and middle-button pan. Window resize preserves logical coordinates and the current preview execution; logical size changes restore/reprepare the preview.
* [Fixed] Preserve in-progress numeric Zoom text when resizing the preview viewport.

Git tag publication and public Git-tag installation validation are separate.

## 2.3.0

* [Added] Saved UITK definitions and explicit root-bound Players with opacity, pixel XY translate and XY scale, finite loops and nested Sequence/Group.
* [Added] Captured trajectories shared by runtime and preview, silent sampling/instant endpoints, original inline/USS restoration, clock overrides and execution-specific cancellation.
* [Added] Root-scoped target diagnostics, exclusive property writers, explicit rebinding and detach generation invalidation.
* [Added] Dedicated UI Toolkit editor with production UXML selection, delayed numeric input, curve/composition editing, Undo, save/reopen and preview playback/scrubbing.
* [Added] Independent-copy consumer sample and runtime, serialization and actual Editor interaction regressions. Existing component fields, GUIDs, backward/Snap and custom subclass contracts remain unchanged.

## 2.2.0

* [Added] Prepare and inspect supported serialized player timelines, transfer a live pose into exclusive control, sample both time directions silently, and explicitly resume or restore captured values.
* [Added] CanvasGroup alpha, anchored position and local scale with nested Sequence/Group, finite loops, both endpoint modes, easing and observed legacy frame-boundary holds.
* [Added] Capability/ownership preflight, replacement-run awaiting, stale-token protection and control cleanup on member/target termination, preserving normal Play/Snap/custom subclass contracts.
* [Added] Timeline contract, migration notes, sample and EditMode/PlayMode regressions.

## 2.1.0

* [Added] Await one TweenPlayer command with PlayAsync(ct)/PlayAsync(bool forward, ct), including finite loops, Group, Sequence and Animator observation. Existing custom subclasses opt in through protected run hooks.
* [Fixed] Bind replacement, Snap, token and composite child cancellation to the owned execution; old waiters cannot affect a replacement.
* [Added] VisualElement opacity/Vector3 scale cases and DOFade/DOScale extensions, with detach cancellation and a built-in UIElements dependency.
* [Added] Async/UITK contract, accepted decision, consumer sample and execution/lifetime regression tests.

## 2.0.0

* [Changed] Require Unity 6.3 LTS, Bootstrapper 2.0.0 and uGUI 2.0.0; declare the runtime Audio/Animation modules and remove unused Utils/standalone TMP dependencies.
* [Changed] Keep existing public/protected APIs, serialized player fields and GUIDs while separating pure timing calculations into Domain.
* [Fixed] Protect callback-time scheduling, KillAll membership, duplicate playback, Tick reentry and recovery after execution failures.
* [Fixed] Give handles terminal execution state and release ToTask completion/cancellation subscriptions and token registrations.
* [Fixed] Roll back bootstrap failures, protect service/driver ownership, and close all owned work on shutdown.
* [Fixed] Track Group/Sequence playback generations, propagate child cancellation and preserve replacement playback.
* [Fixed] Apply finite/nonnegative timing rules and scaled-zero callback skipping consistently.
* [Added] Add regression coverage, maintained architecture/decisions and migration guidance. Record the broader TweenPlayer await adapter as deferred work.

## v1.1.2

* [Fixed] Changed tween player origin capture from `Awake` time to the start of forward playback so backward playback restores the actual pre-tween value.
* [Fixed] Preserved the captured origin across repeated forward playback and direction changes until backward playback completes.
* [Fixed] Preserved the requested playback direction when playback is queued before tween service injection.
* [Added] Added configurable endpoint playback for explicitly playing between serialized backward and forward values.

## v1.1.1

* [Added] Added `AnimatorTweenPlayerBehaviour` for trigger-driven Animator playback with state completion tracking, snapping, and TweenPlayer lifecycle events.

## v1.1.0

* [Added] Added `TweenPlayerBehaviour` components for designer-driven tween playback through Unity Events.
* [Added] Added `TweenPlayerGroupBehaviour` for playing, snapping, and killing multiple tween players together.
* [Added] Added `TweenPlayerSequenceBehaviour` for playing multiple tween players in order.
* [Added] Added forward and backward playback APIs through `PlayForward`, `PlayBackward`, `SnapForward`, and `SnapBackward`.
* [Added] Added explicit target component assignment support for tween players with self-component fallback.
* [Added] Added axis-specific tween players for `Transform` position, local position, scale, rotation, and local rotation.
* [Added] Added axis-specific tween players for `RectTransform` anchored position and size.
* [Added] Added a TweenPlayer designer guide.
* [Changed] Changed tween player terminology from target/initial playback to forward/backward playback.
* [Changed] Changed tween player `playOnEnable` default value to disabled.
* [Changed] Changed missing tween service handling to always log a warning when playback is requested before service injection.
* [Changed] Reorganized tween player scripts into type-based folders such as `Transform`, `RectTransform`, `Graphic`, `Image`, and `CanvasGroup`.
* [Removed] Removed legacy target/initial playback APIs from tween players.
* [Removed] Removed the `logMissingServiceWarning` toggle from tween players.

## v1.0.0

* [Added] Added `SWeetJelly.Tween` as an independent Unity package extracted from the previous Core module.
* [Added] Added tween service contract through `ITweenService`.
* [Added] Added tween lane support for `Update`, `FixedUpdate`, and `LateUpdate` execution.
* [Added] Added Unity tween driver support through `TweenBehaviour`.
* [Added] Added tween case and handle workflow for running and controlling tween operations.
* [Added] Added easing support through `EaseType` and easing function abstractions.
* [Added] Added Bootstrapper integration for registering tween services during project bootstrap.
* [Changed] Moved tween logic from the unclassified Core module into dedicated Tween assemblies.
* [Changed] Separated Tween into `Contract`, `App`, `Framework/Unity`, and `Framework/Bootstrapper` layers.
