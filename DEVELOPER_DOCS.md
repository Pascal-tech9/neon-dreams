# NEON DREAMS - Developer Documentation

## Table of Contents

1. [Project Overview](#project-overview)
2. [Getting Started](#getting-started)
3. [Project Structure](#project-structure)
4. [Core Systems](#core-systems)
5. [Script Documentation](#script-documentation)
6. [Setting Up Scenes](#setting-up-scenes)
7. [Creating Content](#creating-content)
8. [Building & Deployment](#building--deployment)
9. [Development Roadmap](#development-roadmap)

---

## Project Overview

**Neon Dreams** is a cyberpunk open-world action RPG set in the dystopian metropolis of Neo-Eden. The game features:

- **Open World**: 8 distinct districts with procedural generation
- **Combat System**: Melee, ranged, and tech weapons
- **Hacking**: Neural interface minigames
- **Augmentations**: Cybernetic upgrades (25+ unique implants)
- **Quest System**: Main storyline + 20+ side missions
- **Day/Night Cycle**: Dynamic weather and time system
- **Reputation**: Faction-based gameplay

### Technology Stack

| Component | Technology |
|-----------|------------|
| Engine | Unity 2022.3 LTS |
| Language | C# (.NET 4.x) |
| Rendering | Universal Render Pipeline (URP) |
| Physics | Unity Physics |
| UI | Unity UI (UGUI) |
| Version Control | Git |

---

## Getting Started

### Prerequisites

```
- Unity Hub (latest version)
- Unity Editor 2022.3 LTS
- Visual Studio 2022 or VS Code
- Git
```

### Installation Steps

1. **Clone or Download the Project**
   ```bash
   git clone https://github.com/your-repo/neon-dreams.git
   cd neon-dreams/NeonDreamsUnity
   ```

2. **Open in Unity**
   - Open Unity Hub
   - Click "Open" → Navigate to `NeonDreamsUnity/`
   - Wait for Unity to import assets

3. **Configure Project Settings**
   - Go to `Edit → Project Settings`
   - Ensure "Universal Render Pipeline" is selected
   - Set Target Platform: Windows/Mac/Linux

4. **Verify Setup**
   - Open `Assets/Scenes/MainGame.unity`
   - Press Play to run the default scene

---

## Project Structure

```
NeonDreamsUnity/
├── Assets/
│   ├── Scripts/
│   │   ├── Player/           # Player movement & combat
│   │   ├── World/            # World generation
│   │   ├── AI/                # NPC & enemy AI
│   │   ├── Gameplay/         # Combat, hacking, crafting
│   │   ├── Systems/           # Game manager, quests, save
│   │   └── UI/                # Menus, HUDs
│   ├── Prefabs/               # Reusable game objects
│   ├── Scenes/                # Game scenes
│   ├── Materials/             # Shaders & materials
│   ├── Models/               # 3D assets
│   ├── Animations/           # Animation controllers
│   ├── Audio/                 # Music & SFX
│   └── Shaders/              # Custom shaders
├── Packages/                  # Unity packages
├── ProjectSettings/          # Unity settings
└── project.json             # Project config
```

---

## Core Systems

### 1. Player Controller System

**Location**: `Assets/Scripts/Player/`

The player controller handles all character movement, combat, and abilities.

#### Features

| Feature | Description |
|---------|-------------|
| Movement | Physics-based with acceleration |
| Jump | Single + double jump |
| Sprint | Shift to run faster |
| Crouch | C key for stealth |
| Dodge | Ctrl to roll/dodge |
| Combat | Melee + ranged weapons |
| Skills | 8 upgradeable skills |

#### Movement Parameters

```csharp
walkSpeed = 5f
runSpeed = 10f
sprintSpeed = 15f
crouchSpeed = 2.5f
jumpForce = 8f
doubleJumpForce = 7f
gravity = -20f
```

### 2. World Generation System

**Location**: `Assets/Scripts/World/WorldGenerator.cs`

Procedurally generates Neo-Eden city with 8 districts.

#### Districts

| District | Difficulty | Theme |
|----------|------------|-------|
| Corporate Sector | ★★★ | Clean, futuristic |
| Undercity | ★ | Gritty, neon |
| Waterfront | ★★ | Industrial, foggy |
| Entertainment | ★★ | Clubs, holograms |
| The Sprawl | ★ | Residential |
| Tech District | ★★★ | High-tech |
| Industrial | ★★ | Factories |
| Neo Eden Park | ★ | Green space |

#### Generation Parameters

```csharp
worldWidth = 200 tiles
worldHeight = 200 tiles
tileSize = 10 units
chunkSize = 16 tiles
```

### 3. Quest System

**Location**: `Assets/Scripts/Systems/QuestManager.cs`

Manages all quests, objectives, and rewards.

#### Quest Types

- **Main**: Story-critical missions
- **Side**: Optional content
- **Daily**: Repeatable challenges
- **Weekly**: Larger events

#### Objective Types

```csharp
Kill        // Defeat enemies
Collect     // Gather items
Talk        // Speak to NPCs
GoTo        // Reach location
Hack        // Complete hacking
Escort      // Protect NPC
Defend      // Hold position
Craft       // Create items
UseItem     // Use specific item
```

### 4. Combat System

**Location**: `Assets/Scripts/Gameplay/`

#### Weapon Types

| Type | Examples | Range |
|------|----------|-------|
| Melee | Knife, Katana, Baton | 2m |
| Pistol | Pistol, Revolver | 50m |
| SMG | SMG, Rapid Fire | 30m |
| Rifle | Assault Rifle | 80m |
| Shotgun | Pump Shotgun | 15m |
| Tech | Laser Rifle | 100m |
| Heavy | Minigun, Rocket | 150m |

#### Damage Calculation

```
FinalDamage = BaseDamage × (1 + CombatSkill/100) × AugmentationBonuses
```

### 5. Augmentation System

**Categories**

| Category | Body Part | Examples |
|----------|-----------|----------|
| Optical | Eyes | Target ID, Night Vision |
| Neural | Brain | Sandevistan, Quick Hack |
| Arm | Arms | Weapon Mount, Monowire |
| Leg | Legs | Double Jump, Sprint |
| Body | Torso | Armor Plating, Health Boost |

---

## Script Documentation

### PlayerController.cs

```csharp
// Main player controller class
public class PlayerController : MonoBehaviour

// Properties
public float CurrentHealth { get; }
public float MaxHealth { get; }
public float CurrentArmor { get; }
public float Credits { get; }
public int Level { get; }

// Methods
public void TakeDamage(float damage)
public void AddExperience(float amount)
public void AddCredits(float amount)
public bool SpendCredits(float amount)
public void InstallAugmentation(Augmentation aug)
public void EquipWeapon(Weapon weapon)

// Skills (read-only)
public float HackingSkill { get; }
public float CombatSkill { get; }
public float StealthSkill { get; }
public float SocialSkill { get; }
```

### WorldGenerator.cs

```csharp
public class WorldGenerator : MonoBehaviour

// Properties
public District GetDistrictAtPosition(Vector3 position)
public string GetDistrictNameAtPosition(Vector3 position)
public float GetDifficultyAtPosition(Vector3 position)

// District Types
DistrictType.Corporate
DistrictType.Undercity
DistrictType.Waterfront
DistrictType.Entertainment
DistrictType.Sprawl
DistrictType.TechDistrict
DistrictType.Industrial
DistrictType.Park
```

### QuestManager.cs

```csharp
public class QuestManager : MonoBehaviour

// Methods
public bool StartQuest(string questId)
public void UpdateQuestObjective(string objectiveId, int amount = 1)
public void CompleteQuest(string questId)
public void FailQuest(string questId)

// Quest Info
public List<Quest> GetActiveQuests()
public List<Quest> GetCompletedQuests()
public List<Quest> GetAvailableQuests()
public Quest GetQuest(string questId)
```

### GameManager.cs

```csharp
public class GameManager : MonoBehaviour

// Singleton
public static GameManager Instance { get; }

// Game State
public GameState CurrentState { get; }
public float CurrentTime { get; }  // 0-24 hours
public WeatherType CurrentWeather { get; }

// Methods
public void SetGameState(GameState newState)
public void TogglePause()
public void QuickSave()
public void QuickLoad()
public void ChangeWeather(WeatherType type)

// Player Management
public void AddCredits(float amount)
public bool SpendCredits(float amount)
public void StartQuest(string questId)
public void CompleteQuest(string questId)

// Time
public string GetTimeOfDay()  // Returns "Morning", "Afternoon", "Evening", "Night"
```

---

## Setting Up Scenes

### 1. Main Game Scene

1. Create new scene: `File → New Scene → 3D`
2. Save as `MainGame.unity`

#### Required GameObjects

```
Main Camera
  - Add AudioListener
  
Directional Light
  - Set Mode: Mixed
  - Shadow Type: Soft Shadows
  
Player
  - Add PlayerController script
  - Add Rigidbody (Use Gravity = true)
  - Add CapsuleCollider
  
WorldGenerator
  - Add WorldGenerator script
  
GameManager
  - Add GameManager script
  
UIManager
  - Add UIManager script
  
QuestManager
  - Add QuestManager script
```

### 2. Player Setup

```csharp
// Attach to Player GameObject
Components:
├── Rigidbody
│   ├── Mass: 70
│   ├── Drag: 0
│   ├── Angular Drag: 0.05
│   ├── Use Gravity: true
│   ├── Is Kinematic: false
│   └── Constraints: Freeze Rotation
├── CapsuleCollider
│   ├── Height: 1.8
│   ├── Radius: 0.4
│   └── Center: (0, 0.9, 0)
├── PlayerController (script)
│   ├── Walk Speed: 5
│   ├── Run Speed: 10
│   ├── Sprint Speed: 15
│   ├── Jump Force: 8
│   ├── Max Health: 100
│   ├── Max Armor: 50
│   ├── Ground Layer: Default
│   └── Player Camera: [Main Camera]
└── AudioSource (optional)
```

### 3. Camera Setup

```csharp
Main Camera
├── Transform Position: (0, 1.6, 0) relative to player
├── AudioListener
├── Camera Component
│   ├── Clear Flags: Skybox
│   ├── Culling Mask: Everything
│   ├── Field of View: 60
│   ├── Near Clip: 0.1
│   └── Far Clip: 1000
└── Audio Listener
```

### 4. Creating Districts

```csharp
// In WorldGenerator Inspector
District Count: 8
District Size: 50
Building Prefabs: [Assign building prefabs]
Road Prefabs: [Assign road prefabs]
District Materials:
  ├── Corporate: Cyan material
  ├── Undercity: Orange material  
  ├── Waterfront: Green material
  ├── Entertainment: Magenta material
  └── ...
```

---

## Creating Content

### Adding New Quests

1. Open `QuestManager.cs`
2. Add new quest in `LoadQuestDatabase()`:

```csharp
AddQuest(new Quest
{
    id = "quest_id",
    title = "Quest Title",
    description = "Quest description...",
    type = Quest.QuestType.Side,
    requiredLevel = 1,
    objectives = new List<Quest.Objective>
    {
        new Quest.Objective
        {
            description = "Your objective",
            type = Quest.Objective.ObjectiveType.Kill,
            targetId = "enemy_type",
            requiredAmount = 5
        }
    },
    rewards = new Quest.QuestRewards
    {
        credits = 500,
        experience = 100
    }
});
```

### Adding New Weapons

1. Add weapon data in `PlayerController.cs`:

```csharp
weapons.Add(new Weapon(
    "weapon_id",
    "Weapon Name",
    damage: 50,
    range: 50,
    cost: 1000
));
```

### Adding New Augmentations

1. Add in `Augmentation` class:

```csharp
public static readonly Dictionary<string, Augmentation> Augmentations = 
    new Dictionary<string, Augmentation>
{
    {"new_augment", new Augmentation(
        id: "new_augment",
        name: "New Augmentation",
        description: "Effect description",
        cost: 1000,
        type: "optical",
        skillBonuses: new Dictionary<string, float> {{"perception", 10}}
    )}
};
```

### Creating Custom Districts

1. In `WorldGenerator.cs`, modify `InitializeDistricts()`:

```csharp
districts.Add(new District
{
    name = "New District",
    position = new Vector2(x, z),
    radius = 40f,
    type = DistrictType.Custom,
    color = new Color(r, g, b),
    tiles = new List<Vector2Int>()
});
```

---

## Building & Deployment

### Windows Build

1. **Configure Build Settings**
   - `File → Build Settings`
   - Select "Windows"
   - Click "Switch Platform"

2. **Player Settings**
   - Click "Player Settings"
   - Set Company Name: "Neon Dreams Studio"
   - Set Product Name: "Neon Dreams"
   - Set Version: "0.1.0"

3. **Build**
   - Click "Build"
   - Select output folder
   - Wait for compilation
   - Run the .exe

### Recommended Build Settings

```
Compression Format: Brotli
Code Optimization: Speed
Strip Engine Code: Enabled
Target Architecture: x64
```

---

## Development Roadmap

### Phase 1: Core (Months 1-2)
- [x] Player controller with physics
- [x] World generation (8 districts)
- [x] Basic combat system
- [ ] Weapon system (20+ weapons)
- [ ] Augmentation system (25+ augments)

### Phase 2: Content (Months 3-4)
- [ ] Quest system (main + side quests)
- [ ] NPC AI system
- [ ] Hacking minigame
- [ ] Day/night cycle
- [ ] Weather system

### Phase 3: Features (Months 5-6)
- [ ] Vehicle system
- [ ] Faction reputation
- [ ] Crafting system
- [ ] Save/Load system
- [ ] Multiplayer (optional)

### Phase 4: Polish (Months 7-8)
- [ ] UI/HUD enhancement
- [ ] Sound design
- [ ] Performance optimization
- [ ] Bug fixing
- [ ] Beta testing

### Phase 5: Release (Month 9+)
- [ ] Marketing
- [ ] Steam page
- [ ] Launch
- [ ] Post-launch support

---

## Troubleshooting

### Common Issues

**1. Player falls through floor**
- Check Rigidbody is attached
- Verify Ground Layer is set correctly
- Increase `stickToGroundForce`

**2. Camera jittering**
- Parent camera to player
- Set Camera follow script to LateUpdate

**3. Performance issues**
- Enable GPU instancing on materials
- Use LOD for buildings
- Reduce draw distance

**4. Quest not completing**
- Verify objective ID matches
- Check quest state is "InProgress"

---

## Contributing

### Code Style

- Use camelCase for variables
- Use PascalCase for methods/classes
- Add XML documentation for public methods
- Keep methods under 50 lines

### Git Workflow

```bash
# Create branch
git checkout -b feature/feature-name

# Make changes
# ...

# Commit
git add .
git commit -m "Description"

# Push
git push origin feature/feature-name

# Create pull request
```

---

## License

Copyright © 2026 Neon Dreams Studio. All rights reserved.

---

## Contact

- Discord: [Join our server]
- Email: dev@neondreams.game
- Website: https://neondreams.game

---

*Documentation Version: 1.0*  
*Last Updated: March 2026*  
*Lead Developer: Neon Dreams Studio*
