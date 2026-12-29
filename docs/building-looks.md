# Colours, icons and movement of the buildings

The mod's buildings use the models of vanilla buildings. This page covers how CANDU I and II get
their own colours, where the icons in the build menu come from, and what moves on a reactor.
Tested in game by
the maintainer (game 0.8.9, December 2026).

## Colours

| Reactor | Vanilla model | Paint that changes | New colour | Source |
|---|---|---|---|---|
| CANDU I | Nuclear reactor | light blue bands on the walls | green `#468C55` | Design: one colour per tier (maintainer) |
| CANDU II | Nuclear reactor II | sand bands on the walls | blue `#3563AA` | Design: same |
| CANDU III | Nuclear reactor II | none, keeps the vanilla look | | Design: left out for now (maintainer) |

The exact shades are a design choice: muted, like the game's own paints.

`Visuals/BuildingPainter` replaces the material of the walls (texture `Base-2048-albedo`) with a copy
whose texture is repainted by `Logic/BuildingPaint`. Shading, dirt and every other colour stay. The
vanilla reactors are not touched. The placement preview keeps the vanilla colours, because the game
builds it without the hook. On CANDU I the band around the reactor pool has the same paint and turns green too; on
CANDU II that band is orange and stays so.

Each painted texture is 2048 × 2048, uncompressed with mipmaps: about 22 MB of video memory per
reactor type, only when at least one is built. The repainting itself took about 80 ms on .NET 8,
outside the game (not measured in game); it happens once per type and game session.

### Values

Measured on the files of game 0.8.9, except where noted (asset bundles `nuclearreactort1_62d4`,
`nuclearreactort2_453c`, `layoutentity_848f`).

| Picture | Hue | Saturation: none, full | Median saturation, brightness |
|---|---|---|---|
| CANDU I walls | 200° to 225° | 0.08, 0.16 | 0.26, 0.61 |
| CANDU II walls | 23° to 40° (the pool's orange is 16° to 20°) | 0.16, 0.21 | 0.273, 0.647 |
| CANDU I icon | 200° to 226° | 0.10, 0.18 | 0.255, 0.68 |
| CANDU II icon | 22° to 42° | 0.13, 0.20 | 0.30, 0.70 (note) |

Note: the brightness is not a median. It lies between the band around the dome, in shade (0.64), and
the lit band of the building behind it (0.73); the median of all the paint is 0.63. The result was
chosen by eye.

In the icons, the glass dome (and on CANDU I the bluish pipes on the left) has the colour of the
paint, so those areas are left out by position.

## Icons

Without an icon of its own, a mod's building points to `TODO/LayoutEntity/{id}.png` and the menu
shows "Coming soon". All seven buildings now give a path (`Data/BuildingIconPaths`):

| Building | Icon |
|---|---|
| CANDU I, CANDU II | the vanilla icon repainted like the building (`Visuals/BuildingIcons`) |
| CANDU III | vanilla Nuclear reactor II |
| Fusion reactor | vanilla Fast breeder reactor |
| Heat Exchanger | vanilla Thermal desalinator |
| Incineration Plant II | vanilla Incineration plant |
| Tritium Separator | vanilla Electrolyzer II |

The vanilla icons are used by path; nothing is copied into this repository.

## Movement of the reactors

The CANDU reactors of version 0.3.0 were reported not to move at all in game. **No cause was found and
no code was changed for it.** What was checked on game 0.8.9:

- `Mafi.Unity.Entities.Static.NuclearReactorMb` moves two parts of the model, `Rods` and
  `FuelExchange`. The control rods follow the power level, so they stand still at constant power.
  The fuel crane plays its 11 s animation once every two spent rods.
- Both parts, each with an Animator that is on, are in the two prefabs the CANDU reactors use.
- That class takes every reactor of type `NuclearReactorProto` and never looks at its ID or mod. The
  CANDU reactors are not semi-instanced, so the missing baked animations that stopped the machines of
  Geology & Reservoir Engineering are not the cause here.

The first time a CANDU I or II is shown, `BuildingPainter` writes one line in the game log with the
model's class and, for each part, whether its Animator is there, on, and has a controller:

    [Fusion Horizon] Candu_Reactor_T1_build: model NuclearReactorMb, Rods: enabled=True, controller=True, speed=1, FuelExchange: enabled=True, controller=True, speed=1

These are the values in the log of the maintainer's test, for both reactors. If the reactors stand
still again, a different value in that line points to the cause.

## Game code it relies on

| Member (game 0.8.9) | Use | Confidence |
|---|---|---|
| `IEntityMbInitializer.InitIfNeeded`, called by `MbBasedEntitiesRenderer.AddEntityOnSync` | painting a new model | verified in game |
| `StaticEntityMb.EnsureBlueprintMaterial`, `EnsureDefaultMaterial` | keep and restore the paint during construction | probable: read from the IL; the test in game was reported OK as a whole |
| `AssetsDb.SetRuntimeOverride`, `TryGetRuntimeOverride`, `TryGetSharedAsset` | icons | verified in game for the first session; probable for the next ones without a restart |
| `customIconPath` of `NuclearReactorProto.Gfx`, `SetCustomIconPath` of the machine builder | icon paths | verified in game |

Geology & Reservoir Engineering 2.0.0 uses the same members (except the reactor's `Gfx`) and was
tested in game on 0.8.8.
