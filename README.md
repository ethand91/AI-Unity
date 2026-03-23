# 🍸 THE VIRTUAL BAR uwu

ok LISTEN. i made a bar. in vrchat. and also on the web. because why not. im fine.

## whats in here nya~

```
virtual-bar/
├── index.html          ← the launcher thingy!! click the button senpai
├── style.css           ← it looks SO good trust me
├── app.js              ← the brains. smart juice.
└── vrchat-world/       ← THE ACTUAL BAR (unity project)
    ├── Assets/
    │   ├── Scenes/
    │   │   └── VirtualBar.unity    ← open this one!! the scene!! THE SCENE!!
    │   └── Scripts/Bar/
    │       ├── DrinkDispenser.cs   ← 🍺 tap go brrr
    │       ├── DrinkPickup.cs      ← hold drink. sip drink. get tipsy. perfect.
    │       ├── BarStool.cs         ← sit DOWN bestie
    │       ├── JukeboxController.cs← MUSIC !!! 🎵
    │       ├── BarMirror.cs        ← mirror on the wall whos the drunkest of them all
    │       ├── LightDimmer.cs      ← vibes control. very important.
    │       └── WorldSetup.cs       ← the glue that holds this disaster together
    ├── Packages/
    │   └── manifest.json           ← DO NOT TOUCH. i mean it. i will cry.
    └── SETUP.md                    ← read this or suffer (lovingly)
```

## the web launcher 🌐

open `index.html` in a browser. paste your world id. pick your instance type. press the big purple button. DONE. you're in. welcome to the bar. drinks are on me.

> vrchat has to be installed for the launch button to work btw. i cant teleport you through sheer willpower. i tried.

## the unity world 🏗️

### okay so here's the thing

you need **Unity 2022.3.22f1**. not unity 6. NOT unity 6. i know unity 6 is right there. i know it looks tempting. DO NOT.

i learned this the hard way. we don't talk about it.

### setting up (windows recommended bestie)

look. if you're on mac apple silicon. i love you. but consider windows for this part. the mprotect eacces error will eat your soul and steal your lunch money. i have seen things.

**on windows like a normal person:**
1. install unity hub
2. install unity **2022.3.22f1** (check the archive tab in unity hub)
3. install vcc (vrchat creator companion) from vrchat.com
4. open vcc → add existing project → pick the `vrchat-world` folder
5. in vcc → manage project → add "vrchat sdk - worlds"
6. open project through vcc (THROUGH VCC!! not unity hub directly!!)
7. open `Assets/Scenes/VirtualBar.unity`
8. build the bar (see SETUP.md for details nya~)

**on mac:** godspeed. here's a prayer 🕯️

### what the scripts do

| script | vibe |
|--------|------|
| `DrinkDispenser` | you click the tap. drink appears. cooldown so you cant spam it like a gremlin (5 seconds bestie calm down) |
| `DrinkPickup` | the actual drink!! hold it!! press trigger to SIP!! the glass drains!! its so real!! |
| `BarStool` | sit on it. it says "taken by [your name]" so everyone knows its YOURS |
| `JukeboxController` | interact to skip tracks. everyone hears the same song. synchronized bar experience 🎶 |
| `BarMirror` | toggle the mirror. turn it off if you dont want to see yourself. valid. |
| `LightDimmer` | cycles through warm → purple mood → basically off. for the vibe. |
| `WorldSetup` | says hi when you join. tracks who left. very responsible. |

## known issues / things that are Fine Actually™

- `Icons.meta` guid warning — its a vrchat sdk bug not mine. not my problem. moving on.
- oculus spatializer error on mac — x86 only plugin. arm64 mac goes 🤷‍♀️
- unity froze — `killall -9 Unity` and we never speak of this again

## vrchat upload checklist

- [ ] world id filled in on VRCWorld descriptor
- [ ] spawn point assigned
- [ ] all script fields wired up in inspector (see SETUP.md!!)
- [ ] test in clientsim first so you dont upload a broken bar
- [ ] set to private first. PRIVATE FIRST.
- [ ] thumbnail that isnt just a grey void please

## requirements

- vrchat account (free)
- unity 2022.3.22f1 (free)
- vcc (free)
- windows pc (recommended) (not free but like)
- one (1) functioning brain cell (optional)

---

*made with love and a concerning amount of determination* 🍸✨

*if something is broken its a feature*
