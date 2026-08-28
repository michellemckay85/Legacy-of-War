# Legacy of War

A mobile strategy game for iOS and Google Play — base building, resource
production, troop training, a world map, alliances, and PvP combat, in the
style of 2014-era mobile war games — built in Unity (C#), with in-app
purchases wired through Unity IAP.

## Legal note — read this first

This project is an **original game inspired by the genre** of 2014-era
mobile base-building war games (troop tiers, timers, alliances, a shared
world map, gem-based monetization). It is **not** a copy of any specific
existing title: no copyrighted names, art, text, or trademarks from any
existing game are used anywhere in this codebase. Keep it that way as you
add art and copy — commission or create original assets, and write your
own flavor text, building names, etc. "Inspired by the mechanics of the
genre" is fine; "using their name/art/copy" is not.

## What's actually built vs. what's a prototype

This is a **real, working single-device gameplay loop**, not a mockup:
build and upgrade a city, produce four resources over time, train troops,
send them out on the world map to gather resources or fight monster camps,
save/load with offline progress catch-up, and spend real-money purchases
(via Unity IAP) on a premium currency and a VIP subscription.

What it is **not** yet, and what that takes:

- **No shared multiplayer world.** The world map, other players' cities,
  alliances with real other members, and PvP against a live opponent all
  require a backend service (a game server or a Backend-as-a-Service like
  PlayFab/Nakama, plus matchmaking and anti-cheat). Right now:
  - The world map is a local, deterministically-generated grid of resource
    nodes and AI "wilds" monster camps — no other players are in it.
  - `AllianceManager` only ever holds an alliance containing the local
    player; the data model (`Alliance`, `AllianceMember`, roles) is ready
    for a backend to populate, but nothing syncs today.
  - Combat (`CombatResolver`) only resolves attacks against AI monster
    camps, not against another player's city.
  - This is the single biggest remaining project: budget for it separately
    (a backend engineer, hosting, and a security/anti-cheat pass) before
    this can be "the same as" a live multiplayer war game.
- **No art, audio, or real UI layout.** Every UI script here
  (`Assets/_Project/Scripts/UI/`) expects `TMP_Text`/`Button`/`InputField`
  references wired up in the Unity Editor to actual Canvas prefabs you
  design. None of that exists yet — see "Editor setup" below for exactly
  what to build.
- **Receipt validation is a stub that trusts the client** (see
  `Monetization/IReceiptValidator.cs`). This is fine for testing in the
  sandbox, but shipping it this way means anyone who mods the app can grant
  themselves free gems. Before release, replace `LocalReceiptValidator`
  with a call to your own backend, which validates the receipt against
  Apple's App Store Server API / Google's Play Developer API before
  granting the reward.
- **Balancing is a placeholder.** Combat formulas, resource costs, and
  timers in `CombatResolver.cs` and any `BuildingDefinition`/`TroopDefinition`
  data you create are meant to be tuned once you have real playtesting data.

## Why Unity but no `.unity` scene files in this repo

I built this in a headless environment with no Unity Editor, no GPU, and no
way to run Unity or open its GUI-only tools. Scenes, prefabs, and Canvas
layouts are binary/GUI-authored assets in Unity's workflow — I can't create
or verify them without the Editor. What I *could* do reliably by hand is
the C# codebase: every system (economy, city building, troops, world map,
alliances, combat, save/load, IAP) is fully implemented as plain C#
MonoBehaviours and ScriptableObjects, organized so that wiring it up in the
Editor is mostly mechanical (see below) rather than a from-scratch design
exercise. I have not been able to compile this in a Unity Editor, so treat
first launch as the first real compile check — see "First time opening
this project" below.

## Project layout

```
Assets/_Project/Scripts/
  Core/          GameManager, SaveSystem, EventBus, GameClock, GameState, PlayerProfile
  Economy/       ResourceType, ResourceWallet, ResourceManager, ProductionCalculator
  City/          BuildingType, BuildingDefinition/Catalog (ScriptableObjects), CityGrid, BuildQueue
  Military/      TroopType, TroopDefinition/Catalog (ScriptableObjects), Army, TrainingQueue,
                 TroopManager, CombatResolver
  WorldMap/      WorldTile, WorldMapManager, March, MarchController
  Alliance/      Alliance, AllianceMember, AllianceManager
  Monetization/  IAPManager (Unity IAP), IAPCatalog, CurrencyWallet, VIPSystem, IReceiptValidator
  UI/            ResourceBarUI, BuildMenuUI/BuildingRowUI, TrainingPanelUI/TroopTrainingRowUI,
                 ShopPanelUI/ShopRowUI, TimerLabel
  Editor/        LegacyOfWarDataGenerator (menu: LegacyOfWar > Generate Default Game Data)
```

Every manager is a `Singleton<T>` MonoBehaviour (`Core/Singleton.cs`) found
via `FindObjectOfType`, so systems talk to each other as `CityGrid.Instance`,
`ResourceManager.Instance`, etc. — no manual drag-and-drop wiring needed
between managers. `EventBus` (a tiny generic pub/sub) decouples UI from game
logic: UI subscribes to events like `ResourcesChangedEvent` rather than
polling every frame.

Save data is plain JSON via `JsonUtility` at
`Application.persistentDataPath/savegame.json`. Every queue (building
upgrades, troop training, world-map marches) stores an **absolute** UTC end
time, not a countdown — that's what makes offline progress work: on load,
`GameManager` restores state, immediately resolves anything whose end time
already passed (an upgrade that finished while the app was closed), then
grants offline resource production for the elapsed real time.

## First time opening this project

1. Install **Unity 2022.3 LTS** via Unity Hub (any recent 2022.3.x patch is
   fine; `ProjectSettings/ProjectVersion.txt` names a specific patch but
   Hub will offer your closest installed version if that exact one isn't
   available).
2. Open the project folder in Unity Hub. Let Package Manager resolve the
   packages in `Packages/manifest.json` (Unity IAP, TextMeshPro, etc.) —
   this can take a few minutes on first open.
3. **Import TextMeshPro Essentials**: `Window > TextMeshPro > Import TMP
   Essential Resources`. UI scripts use `TMP_Text`/`TMP_InputField` and
   won't work without this.
4. Open the **Console** window and check for compile errors. I wrote and
   reviewed every script carefully but could not run a Unity compiler
   against it — this is the first real check. Errors are most likely to be
   small (a using directive, an API surface mismatch in `IAPManager.cs`
   against whichever exact Unity IAP version Package Manager resolves) and
   should be quick to fix; report any error text if you want help closing
   it.

## Wiring the boot scene (Editor-only work)

Create a new empty Scene (`File > New Scene`, Basic (Built-in)), save it as
`Assets/_Project/Scenes/Boot.unity`, then:

1. **Data assets** — run the menu command `LegacyOfWar > Generate Default
   Game Data`. This creates `Assets/_Project/Data/BuildingCatalog.asset` and
   `Assets/_Project/Data/TroopCatalog.asset`, plus one `Building Definition`
   asset per `BuildingType` (10 levels each) and one `Troop Definition` asset
   per `TroopType` (5 tiers each), all populated from formulas in
   `Editor/LegacyOfWarDataGenerator.cs` — a real, playable-if-unbalanced
   starting economy rather than 100+ blank fields to fill in by hand. The
   numbers (costs, timers, attack/defense/production growth curves) are a
   starting point, not final balance — open the generated assets and tweak
   them, or edit the formulas in the generator and rerun it (it updates the
   same assets in place, so any references you've already assigned in the
   Inspector won't break).
2. **Manager GameObjects** — create one empty GameObject per manager (or one
   `Managers` parent with a child each), and add these components: `CityGrid`
   (assign the Building Catalog, and set `slotLayout` to one `BuildingType`
   entry per city slot you plan to show — put `Capitol` first), `ResourceManager`,
   `TroopManager` (assign the Troop Catalog), `WorldMapManager`,
   `MarchController`, `AllianceManager`, `IAPManager`, and finally
   `GameManager` (this one should tick last, so its `Start()` sees the others
   already present — script execution order rarely matters here since
   `GameManager.Start()` just calls into the others, but if you see null
   references, set `GameManager` after the rest in `Edit > Project Settings >
   Script Execution Order`, or simply keep it on its own GameObject added
   last in the Hierarchy).
3. **UI Canvas** — build a Canvas with panels for the resource bar, build
   menu, training panel, and shop, using the `UI/` scripts as the
   controllers: e.g. a `BuildMenuUI` on the build panel with a `rowContainer`
   (a vertical layout group) and a `rowPrefab` (a UI prefab with
   `BuildingRowUI` plus its Text/Button children wired in the Inspector).
   Same pattern for `TrainingPanelUI`/`TroopTrainingRowUI` and
   `ShopPanelUI`/`ShopRowUI`. `ResourceBarUI` just needs four/five `TMP_Text`
   references, no prefab needed.
4. Press Play. With data assets in place you should be able to upgrade the
   Capitol, watch resources tick up, queue troops, and (once you wire a
   simple "send march" button calling `MarchController.Instance.TrySendMarch`)
   attack a wilds tile from the world map.

## In-App Purchase setup

Product IDs are centralized in `Monetization/IAPProductIds.cs` and must be
created **with exactly matching IDs** in both stores:

| ID | Type | Grants |
|---|---|---|
| `com.legacyofwar.gems.small` | Consumable | 80 gems |
| `com.legacyofwar.gems.medium` | Consumable | 500 gems |
| `com.legacyofwar.gems.large` | Consumable | 1,200 gems |
| `com.legacyofwar.gems.mega` | Consumable | 6,500 gems |
| `com.legacyofwar.gems.supreme` | Consumable | 14,000 gems |
| `com.legacyofwar.starterpack` | Non-consumable | 300 gems, one-time |
| `com.legacyofwar.vip.monthly` | Auto-renewing subscription | 30 days of VIP |

Set up:
1. **App Store Connect**: create the app, then add these as In-App
   Purchases (four Consumables, one Non-Consumable, one Auto-Renewable
   Subscription in a subscription group). Apple requires a subscription
   T&Cs/privacy-policy URL and localized pricing before they can go live.
2. **Google Play Console**: under Monetize > Products, create matching
   Managed Products (consumables/non-consumable) and a Subscription.
3. Change your package/bundle identifier away from `com.legacyofwar.*`
   placeholders to your real one, and update the product ID prefix to match
   (`Player Settings > Other Settings > Package Name`, and update
   `IAPProductIds.cs` to match whatever you actually register in the
   stores).
4. Test with **App Store Connect Sandbox testers** and **Google Play's
   License/Internal testing tracks** before going live — real money
   purchases cannot be rehearsed any other way.
5. **Before shipping**, replace `LocalReceiptValidator` (see the warning in
   `Monetization/IReceiptValidator.cs`) with server-side validation. Both
   Apple and Google require this in practice if you don't want purchases to
   be trivially fakeable.
6. Both stores require a **"Restore Purchases"** button for non-consumable
   and subscription products — add a UI button calling into
   `IAPManager`/`_extensionProvider`'s restore APIs (Apple)
   or relying on Google Play's automatic restore (Android); this isn't
   wired up yet.

## Multiplayer roadmap (the biggest remaining piece)

To go from this prototype to an actual "shared world, real alliances, real
PvP" game, you need, roughly in order:
1. A backend (dedicated server you own, or a BaaS like PlayFab, Nakama, or
   Photon Fusion) to own the canonical world map, player accounts, and
   alliance membership.
2. Move `ResourceManager`, `CityGrid`, `TroopManager` state to be
   server-authoritative (or at least server-verified) — a purely
   client-authoritative economy in a PvP game invites cheating.
3. Real-time or polling sync for the world map and alliance chat.
4. Matchmaking/targeting rules for PvP (protection for new players, kill/
   power scoring, etc. — genre-standard patterns worth researching once
   you're at this stage).
5. Anti-cheat and rate limiting on the server for anything that grants
   resources, troops, or currency.

## Compliance checklist before submission

- Privacy policy URL (required by both stores; more so with any account
  system).
- Apple: age rating questionnaire will flag "Simulated Gambling"-adjacent
  concerns if you add loot boxes/gacha later — currently this game has
  none (gems are a direct-purchase currency, not randomized).
- If you ever target players under 13/16, COPPA/GDPR-K rules restrict
  behavioral ads and data collection — out of scope for the current build
  since there's no analytics/ads SDK wired in at all.
- Both stores require IAP prices/products to be reachable and functional
  before app review — have at least the sandbox purchase flow working
  end-to-end before submitting.
