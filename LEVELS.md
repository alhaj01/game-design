# Parking Rush: scenes, levels, race mode

## Scenes (File > Build Profiles has them in this order)
| Scene | What it is |
| --- | --- |
| `MainMenu` | Title screen: Classic Parking, Race - Green Valley, Race - Night City, Garage, Quit |
| `Garage` | Buy cars with coins, see their stats, pick the car for each player |
| `Level1` - `Level5` | The classic parking levels (one scene each) |
| `Race1` | Green Valley: sunny lap race, 3 laps, 2 ramps, 3 boost pads, cones, an ice patch |
| `Race2` | Night City: night lap race, 3 laps, 2 ramps, 3 boost pads, cones, 2 ice patches |

Open `MainMenu` and press Play to start. Esc opens the pause menu in every level and race.

## Surfaces (ice, mud, sand)
Levels 3 and 4 have an ice puddle, a mud pool and a sand patch each (the races only have ice). Each one is a prefab in `Assets/Prefabs/Surfaces`
(`IceZone`, `MudZone`, `SandZone`): an irregular patch (a transparent texture), some decoration (mud clods and a glossy puddle, dunes with drifting dust,
ice shards with sparkles) and a trigger collider shaped like the patch. The `SurfaceZone` component holds the numbers: speed, grip and steering, plus the
kind of particles and the colour of the tire tracks. The car has a `SurfaceSensor` that asks every physics step "which patch is under me?", so the effect
ends the moment you drive off the patch. Drag a zone prefab into a scene and scale it; copy a prefab and change the numbers for a new surface.

## Race mode (2 players, split-screen)
Player 1: W A S D, Left Shift respawns. Player 2: arrow keys, Right Shift respawns. 3 laps; first to finish wins.
Each race scene has: `Track` (road, kerbs, walls), `Obstacles` (ramps, boost pads, knockable cones), `Collectibles`, `Checkpoints` (invisible gates, 0 is the start line), two `RaceCar` prefabs,
two cameras with `FollowCamera` (the left and right half of the screen), a HUD for each player and one `RaceManager` that counts laps.
`RaceManager` counts a lap only when the checkpoints are passed in order, so nobody can skip a corner.

**Ramps** launch the car because it keeps its upward speed when it leaves the slope (the body tilts only for looks). **Boost pads** (`BoostPad`) give a burst of speed
while you hold the throttle. The cones are real physics objects, so they fly when hit. Press Left Shift / Right Shift to respawn at the last checkpoint.

## Coins, gems and the Garage
Coins (worth 1) and gems (worth 5) are the `Coin` and `Gem` prefabs with a `Collectable` script; they are placed through every level and race, and gems sit on risky spots
(on ice, over a ramp jump). Coins are saved with `PlayerData` (PlayerPrefs), so they stay after you close the game. In the **Garage** you spend them on cars.
Each car is a `CarData` asset in `Assets/Resources/Cars` (name, price, model prefab and stats), listed in the `CarCatalog` asset. To add a car: duplicate a CarData
(Create > Parking Rush > Car), set its model and stats, and add it to the catalog. `CarSkin` (on the car) swaps in the chosen car and applies its stats when a level starts.
Player 1 and player 2 each pick their own car.

## Particles, tire tracks and sound
`CarEffects` (on every car) switches particle systems from the `Effects` prefab on and off: dust on sand, mud splashes, snow spray on ice, tire smoke when sliding, flames when boosting,
sparks and smoke when you crash, dust when you land a jump, and tire tracks (`TrailRenderer`) whose colour comes from the surface. Collecting a coin and winning play particles too.
The sounds in `Assets/Audio` (engine, crash, win, lose) are now assigned in every scene; coin and boost sounds were made in code. Race cars have an engine sound that follows their speed.

## Scripts (code is only for behaviour)
`RaceManager`, `RaceCarController`, `Checkpoint`, `FollowCamera`, `RaceHud`, `BoostPad`, `RaceCarAudio` (race) - `SurfaceZone`, `SurfaceSensor` (surfaces) -
`Collectable`, `PlayerData`, `CarData`, `CarCatalog`, `CarSkin`, `GarageController`, `CoinDisplay` (coins and cars) - `CarEffects`, `ScrollTexture` (looks) -
`ClassicHud`, `PauseMenu`, `SceneLoader`, `Turntable` (UI). The HUD, menus and pause menu are normal UI objects on Canvases; the scripts only fill them in.

## Classic levels
Open `Level1` and press Play (or use the main menu). When you park, the next scene (Level2, Level3, Level4) loads by itself.
After level 4 you get a "YOU WIN" screen, and R starts over from level 1.

## How the levels work
**Each level is its own scene** (`Level1` ... `Level4` in `Assets/Scenes`, all listed in Build Profiles). Everything in a level
(parked cars, barriers, cones, pedestrians, the parking spot, the car's start position) is a normal object in that scene's
Hierarchy, so you design a level by opening its scene and moving things. Nothing is built by code.
`LevelManager` (on the `LevelSystem` object of each scene) holds that level's number, name, time limit and crash limit
in the Inspector, and loads the next scene with `SceneManager.LoadScene("Level" + n)`.

**Prefabs** (`Assets/Prefabs`): `ParkedCars/ParkedCar_01..19`, `Barrier`, `Cone`, `Pedestrian_Red/Blue/Yellow`. Each one already has its
mesh and collider set up in the editor. To build or change a level, drag prefabs into the scene (they sit under `Level_Layout`) and move,
rotate or scale them. A `Barrier` is a cube you stretch to the length you need.
A pedestrian walks from where you place it to that spot plus the **Walk Offset** (set on its `Pedestrian` component), then back.
Select it to see a yellow line showing the path. Speed and start delay are on the same component.

| Level | Name | The one idea | Time |
| --- | --- | --- | --- |
| 1 | Corner Bay | Drive down the aisle and turn into the only free bay between two parked cars (one bay is closed with cones, so it is not the free one) | 45 s |
| 2 | Parallel Street | Reverse into a 5 m gap at the kerb between two parked cars | 60 s |
| 3 | School Crossing | Two children cross the zebra crossing, then wait on the pavement: wait for a gap, then park. Cones narrow the road so you cannot swerve round them | 55 s |
| 4 | Muddy Site | Three ways to the bay: straight through the mud channel (slow, but it holds a gem), or round either side (dry, but a worker walks across each way) | 60 s |
| 5 | Frozen Lot | Cross the ice sheet (it keeps you sliding), then brake on the strip of grit (sand) in front of the bay. Cars frozen into the ice flank the way | 65 s |

Every layout is checked by a route planner that uses the car's real driving numbers (6 m/s, turning, reversing) and the real objects of the level:
all five are solvable, the coins lie along the best route, and the time limits are set from the fastest run (they leave room for human precision).

## Rules added
- **Timer:** starts when you first press a driving key. Time up = fail. Turns red under 10 s.
- **Pedestrians:** touching one fails the level instantly.
- **Crash cooldown:** several contacts within 0.35 s count as one crash (one bump used to sometimes count twice).
- **R:** retry the current level (or restart the game after winning).
- **Keys 1-5:** jump to a level (for testing). Untick *Allow Level Skip Keys* on `LevelSystem` for the final game.

## Crash feedback
`CrashFeedback`: the car body flashes red and the camera shakes. Strength and length are tweakable in the Inspector.

## Sound (you add the files)
Drop your sound files into `Assets/Audio/`, then select `LevelSystem` in the scene and drag them onto the
**Game Audio** slots: Engine Loop, Crash Sound, Win Sound, Lose Sound. Empty slots are skipped, so nothing breaks without them.
The engine pitch follows your speed. The win sound should be under about 2.5 s because the next level loads after that
(you can change *Next Level Delay* on `LevelManager`).

## Changing a level
Open the level's scene and edit it like any Unity scene: drag in, move, duplicate or delete prefabs, or move the
`ParkingSpot` and `Car`. Change time and crashes on `LevelSystem > Level Manager`. Keep the spot axis-aligned (not rotated)
because `ParkingSpot.cs` checks the car's bounding box. Scenes must be named `Level1` ... `Level4`.

## Files
Scripts: `LevelManager.cs` (scene flow), `Pedestrian.cs`, `CrashFeedback.cs`, `GameAudio.cs`, `GameManager.cs`, `CrashCounter.cs`.
Scenes: `MainMenu`, `Garage`, `Level1-5`, `Race1-2` (see the table at the top).
