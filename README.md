# Fogbell

A night-time harbour game where you steer a small boat through thick fog using only your ears: follow the bell buoys, avoid the rocks and find your way home.

## Team

| Name | Student No | GitHub | Role |
|------|------------|--------|------|
| Demir Hayıt | 240404016 | [dmrhyt06-sketch](https://github.com/dmrhyt06-sketch) | Sound design & recording |
| Emir Kilik | 240404205 | [MagarasGamelock](https://github.com/MagarasGamelock) | Unity integration |

Level & gameplay design is shared between both members.

---

## 1. Concept

You are a ferry pilot whose boat got caught in heavy fog at night, far from the harbour. You can see almost nothing, only grey fog and the dim light of your own lantern. Bell buoys mark a safe route home. Each buoy rings with its own pitch, so you steer toward the sound you hear. Rocks hidden in the fog are surrounded by crashing waves, and the lighthouse foghorn tells you roughly where the harbour is. The goal is to reach the harbour by following the buoys one by one, without hitting the rocks three times and sinking.

## 2. Genre & Mood

**Genre:** Audio-driven exploration / navigation.

**Mood:** Lonely, tense and quiet, with a feeling of relief each time you reach a buoy. The fog should make the player feel small and lost, and sound should be their only friend. Arriving at the harbour should feel warm and safe compared to the cold open water.

## 3. Core Loop

Listen for the active bell → turn the boat toward it → move forward while listening for waves (rocks) → reach the buoy (chime) → the next bell starts ringing → … → hear the harbour → arrive home.

## 4. Controls

| Key   | Action |
|-------|--------|
| W / S | Throttle forward / backward |
| A / D | Steer left / right |
| Space | Sound the boat's horn (echo comes back from nearby rocks) |
| Esc   | Pause |

Headphones are strongly recommended. Left/right direction is a core part of the game.

## 5. Scope

**How big:** One harbour level with about 6 bell buoys and around 8 rocks, about 5–8 minutes of play. One scene, one boat, one ending (harbour arrival) and one fail state (sinking).

**What is NOT in the game:**
- No combat, enemies or weapons
- No inventory, shop or upgrades
- No multiple levels or open world
- No detailed water simulation. The sea is a flat plane under the fog.
- No story cutscenes. Only a short text intro.

## 6. Audio Vision

**What does the world sound like?**
Calm but threatening open sea at night: low wind, soft water lapping against the hull, creaking wood, distant seagulls and a far-away foghorn. The boat's engine is a steady hum close to the player. The fog absorbs sound, so distant sounds are muffled (low-pass filtered) and become clearer as you get closer. Near the harbour, warm sounds appear: a dock bell, wind chimes and voices.

**The 3 most important sounds and why:**
1. **Bell buoy (3D, unique pitch per buoy):** This is the main navigation tool. The player finds the route only by hearing which direction the bell is coming from.
2. **Waves crashing on rocks (3D loop):** This is the danger warning. It gets louder and sharper as the player gets close to a rock, so they can steer away before hitting it.
3. **Boat engine (pitch follows speed):** This is the player's own feedback. It tells them how fast they are going without any speedometer, and it is the sound that is always there with them.

**How does sound help the player play?**
- **Direction:** Stereo panning of the bell shows whether the next buoy is to the left, right or straight ahead.
- **Distance:** Volume and low-pass filtering show how far a buoy or rock is.
- **Danger:** The crashing-wave loop warns about rocks the player cannot see.
- **Speed:** Engine pitch rises and falls with speed.
- **Progress:** A chime confirms each buoy reached, and the next bell starts ringing with a new pitch.
- **Horn echo:** Pressing Space sends out a horn blast. Its echo comes back faster from nearby rocks, so the player can "scan" the fog with sound.

## 7. Sound List

Update this table as you work.

| # | Sound | Category | Trigger | Where / When | Source | Why | Status |
|---|-------|----------|---------|--------------|--------|-----|--------|
| 1 | Night sea wind | Ambience | Always on (2D loop) | Whole level | Internet – Freesound [link TBD] | Sets the cold, lonely mood | Planned |
| 2 | Water lapping on hull | Ambience | Always on (2D loop) | Whole level, on the boat | Own recording (water in a bathtub/bucket) | Makes the player feel they are on a small boat | Planned |
| 3 | Boat engine hum | SFX | Speed | While the boat is moving, pitch follows speed | Own recording (hair dryer / fan, pitched down) | Speed feedback without UI | Planned |
| 4 | Wooden hull creak | Foley | Movement | Random while turning | Own recording (old chair/door creak) | Physical feel of the boat | Planned |
| 5 | Bell buoy ring | SFX | Distance (3D) | Active buoy rings every 3 s, unique pitch per buoy | Own recording (small bell) | Main navigation sound | Planned |
| 6 | Buoy reached chime | SFX | Enter area | When the boat reaches the active buoy | AI – ElevenLabs SFX, prompt: "soft high bright chime, single hit, calm" | Progress / reward feedback | Planned |
| 7 | Waves crashing on rocks | Ambience | Distance (3D) | Loop on every rock | Internet – Freesound [link TBD] | Warns about hidden danger | Planned |
| 8 | Hull hitting rock | SFX | Collision | When the boat hits a rock | Own recording (wood knock + crack) | Damage feedback | Planned |
| 9 | Player horn | SFX | Key press (Space) | When the player presses Space | Internet – Pixabay [link TBD] | Lets the player use echo to scan for rocks | Planned |
| 10 | Horn echo | SFX | Distance (3D) | Plays back from rocks in range after a delay | Same as #9, with reverb and delay | Echo-location mechanic | Planned |
| 11 | Lighthouse foghorn | Ambience | Distance (3D) | Every 15 s from the harbour | Internet – Freesound [link TBD] | Gives a rough direction toward home | Planned |
| 12 | Seagulls (distant) | Ambience | Distance (3D) | Near the harbour | Internet – Pixabay [link TBD] | Tells the player that land is near | Planned |
| 13 | Harbour dock bell & wind chimes | Ambience | Enter area | Last part of the level | Own recording | Warm "almost home" feeling | Planned |
| 14 | Harbour arrival stinger | Music | Game state | When the player wins | AI – Suno, prompt: "short warm acoustic guitar and soft strings, relief, 8 seconds" | Emotional reward at the end | Planned |
| 15 | Boat sinking | SFX | Game state | When hull reaches 0 | Own recording (water bubbling + wood crack) | Clear fail feedback | Planned |
| 16 | Low tension drone | Music | Distance (3D) | Gets louder near rocks | AI – Suno, prompt: "dark ambient low drone, uneasy, no melody, loop" | Raises tension near danger | Planned |
| 17 | Menu click | UI | UI click | Main menu and pause menu buttons | Own recording (wooden click) | Menu feedback that fits the nautical theme | Planned |
| 18 | Intro narration | Voice | Game state | Start of the game | Own recording (team member voice) | Explains the situation in one or two lines | Planned |

**Category:** Ambience / Foley / SFX / UI / Music / Voice
**Trigger:** UI click · Distance (3D) · Enter area · Key press · Collision · Movement · Speed · Game state
**Source:** Own recording / Internet (link) / AI (tool + prompt)
**Status:** Planned / Implemented / Final

## 8. Credits & Licences

List every sound or asset you didn't make yourselves, with its link and licence.

| Asset | Author | Link | Licence |
|-------|--------|------|---------|
| *(none yet, add each Internet / AI sound here when it is added to the project)* | | | |
