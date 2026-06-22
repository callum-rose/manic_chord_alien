# The Unknown

A location-based Unity mobile game built for **a theatre company** to run as an
interactive experience at their live festival shows. Players explored the real festival
site through their phone, hunting alien creatures hidden across the grounds.

> **Archived.** Built in 2021, deployed for a run of UK festivals (Deer Shed and others),
> and no longer maintained. Published here as a portfolio piece.

<p align="center">
  <img src="Photos/screen_shot_3@1x.png" width="220" alt="Exploring the hex world" />
  <img src="Photos/screen_shot_9@2x.png" width="220" alt="Approaching an alien" />
  <img src="Photos/screen_shot_4@1x.png" width="220" alt="A collected alien" />
</p>

## How it works

A real-world treasure hunt dressed up as a sci-fi explorer game. GPS, compass and gyro
place the player as a UFO over a low-poly alien planet mapped onto the real festival site
(via a Mercator projection) — walking around the grounds moves the UFO in-game. Aliens and
items spawn at real locations on a deterministic schedule, so every player sees the same
creatures appear and disappear at the same times; get close enough and you "meet" and
collect one. It also worked as a festival companion: a small PHP backend fed the live stage
schedule into the app and push notifications reminded players before acts began.

## Tech

Unity `2019.1.8f1` (C#), iOS + Android. A service layer of singleton managers behind
`IInitialisable` interfaces, object pooling for spawned entities, JSON save/load and server
payloads (Newtonsoft.Json), and a scene-per-view UI. Vendored assets include Amplify Shader
Editor, DOTween, EasyMobile and OneSignal.

## What I'd do differently today

This reflects the patterns I reached for in 2021; my approach has since moved on:

- **No singletons.** 25 managers inherit a global `Singleton<T>` and 31 files reach in via
  `.Instance` — I'd replace this with constructor-based **dependency injection**, which also
  removes the fragile hand-ordered `MainSetup.Start()` init sequence.
- **Assembly definition modules.** First-party code compiles as one assembly; I'd split it
  into `asmdef`-backed modules (`Core`, `Map`, `Sensors`, `Networking`, `Gameplay`, `UI`)
  plus test assemblies, for faster compiles and enforced dependency direction.
- **A functional core.** The generators, Mercator projection and hex maths are deterministic
  transforms — I'd pull them out of `MonoBehaviour`s into pure, immutable, unit-testable C#
  and replace the scattered `static event` hooks with explicit data flow.
- **Proper networking.** The clients use `async void` over blocking `HttpWebRequest` with a
  hard-coded URL — I'd move to `async Task` with cancellation, typed results, retry, and
  config-driven endpoints.
- **One persistence layer + tests.** Save state is spread across ~26 raw `PlayerPrefs` calls;
  I'd centralise it behind a typed interface and add a Unity Test Framework suite (there are
  currently none).

## Layout

`Assets/Scripts/` — first-party code · `Assets/Scenes/` — one scene per view ·
`Photos/` — screenshots · `ProjectSettings/`, `Packages/` — Unity config.
Open the project root in Unity `2019.1.8`.
