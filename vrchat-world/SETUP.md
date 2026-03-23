# 🍸 Virtual Bar — VRChat World Setup Guide

## Prerequisites

| Tool | Version |
|------|---------|
| Unity Hub | Latest |
| Unity | **2022.3.22f1** ⚠️ VRChat pins this — do not use a different version |
| VRChat Creator Companion (VCC) | Latest |

---

## Step 1 — Open the project in VCC

1. Open **VRChat Creator Companion**
2. Click **Add Existing Project** → select the `vrchat-world/` folder
3. VCC will install the VRChat Worlds SDK and UdonSharp packages automatically
   (defined in `Packages/manifest.json`)
4. Click **Open Project** — Unity launches

---

## Step 2 — Open the scene

`Assets/Scenes/VirtualBar.unity`

---

## Step 3 — Build the bar geometry (do once in Unity)

The scene YAML provides the structural transforms. In Unity, apply materials to:

| Object | Suggested material |
|---|---|
| Floor | Dark wood planks texture |
| BarCounter | Dark oak + specular |
| Walls (add 4 quads) | Brick / panelled wood |
| BarMirrorObject | Add `VRC_MirrorReflection` component |

### Quick geometry checklist
- [ ] Add 4 wall planes around the floor
- [ ] Add 6–8 **BarStool** prefab instances along the counter front
- [ ] Add 2–3 **DrinkDispenser** objects on top of the counter
- [ ] Add a **Jukebox** mesh in the corner with the `JukeboxController` script
- [ ] Add a **LightSwitch** interact object on a wall with `LightDimmer` script
- [ ] Add point lights above the counter (assign to `LightDimmer.barLights`)

---

## Step 4 — Set up the VRCWorld descriptor

Select the **VRCWorld** GameObject → Inspector:
- **Name:** The Virtual Bar
- **Description:** A cozy bar to hang out in
- **Capacity:** 32
- **Spawn:** drag in the `SpawnPoint` transform

---

## Step 5 — Configure scripts

### DrinkDispenser
- Assign a **Drink prefab** (a cup/glass mesh with `DrinkPickup` + `VRC_Pickup` components)
- Assign `SpawnPoint` (an empty child transform on the tap top)
- Set `drinkName`

### BarStool
- Add a `VRCStation` component to each stool
- Assign `station` field → the `VRCStation` on the same object
- Set `enterPlayerLocation` to a sitting-height empty child transform

### JukeboxController
- Drag AudioClips into `tracks[]`
- Fill `trackNames[]` with matching names
- Assign an `AudioSource` (set to 3D spatial blend)

### LightDimmer
- Drag all Point/Spot lights into `barLights[]`

### WorldSetup
- Assign references to `jukebox`, `lightDimmer`, and `dispensers[]`

---

## Step 6 — Upload

1. **VRChat SDK panel** → `Build & Publish`
2. Fill in world name, description, tags, and thumbnail
3. Set visibility to **Private** for testing, **Public** when ready
4. Hit **Upload**

---

## Recommended free assets

| Asset | Use |
|---|---|
| [Synty Polygon City](https://syntystore.com) | Bar props |
| [KayKit Dungeon Pack](https://kaylousberg.itch.io) | Rustic furniture |
| Unity Asset Store — "Bar Ambience" audio | Background sounds |

---

## File overview

```
vrchat-world/
├── Assets/
│   ├── Scenes/
│   │   └── VirtualBar.unity        ← main scene
│   └── Scripts/Bar/
│       ├── WorldSetup.cs           ← world manager, player events
│       ├── DrinkDispenser.cs       ← tap / bottle interact
│       ├── DrinkPickup.cs          ← holdable drink with sip mechanic
│       ├── BarStool.cs             ← sittable stools, synced state
│       ├── JukeboxController.cs    ← music player, skip-to-next
│       ├── BarMirror.cs            ← toggleable VRC mirror
│       └── LightDimmer.cs          ← cycling ambiance lighting
├── Packages/
│   └── manifest.json               ← VRChat SDK + UdonSharp deps
└── ProjectSettings/
    └── ProjectVersion.txt          ← Unity 2022.3.22f1
```
