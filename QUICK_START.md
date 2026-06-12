# NEON DREAMS - Quick Start Guide

## 5-Minute Setup

### Step 1: Get Unity
```
1. Download Unity Hub: https://unity.com/download
2. Install Unity 2022.3 LTS
3. Install Visual Studio (optional)
```

### Step 2: Open Project
```
1. Open Unity Hub
2. Click "Open" → Select NeonDreamsUnity folder
3. Wait for import (2-5 minutes)
```

### Step 3: Create Scene
```
1. File → New Scene → 3D
2. Save as "MainGame"
```

### Step 4: Add Player
```
1. Right-click Hierarchy → Create Empty → Name: "Player"
2. Add Component → Rigidbody
   - Use Gravity: ✓
   - Freeze Rotation: X, Y, Z
3. Add Component → Capsule Collider
4. Add Component → PlayerController (script)
5. Drag Main Camera onto Player
   - Set Position: (0, 1.6, 0)
```

### Step 5: Add Systems
```
1. Create Empty → Name: "GameManager"
   - Add GameManager script
2. Create Empty → Name: "WorldGenerator"
   - Add WorldGenerator script
3. Create Empty → Name: "QuestManager"
   - Add QuestManager script
```

### Step 6: Play!
```
1. Press Play button
2. Use WASD to move
3. Shift to sprint
4. Space to jump
5. Mouse to look around
```

---

## Controls

| Key | Action |
|-----|--------|
| W/A/S/D | Move |
| Mouse | Look |
| Shift | Sprint |
| Space | Jump |
| C | Crouch |
| Ctrl | Dodge |
| Left Click | Attack |
| E | Interact |
| I | Inventory |
| Q | Quests |
| B | Shop |
| P | Premium Store |
| M | Map |
| H | Hacking Minigame |
| ESC | Pause |

---

## First Things to Do

### 1. Explore the City
- The world generates 8 districts automatically
- Walk around to discover different areas

### 2. Check Your Stats
- Press I to see health, armor, skills
- Start with 100 HP, 50 Armor, ¥500

### 3. Open Shop (B)
- Buy better weapons
- Purchase augmentations

### 4. Start Quests (Q)
- Talk to NPCs marked with "!"
- Complete missions for credits/XP

---

## Common Issues

### Player falls through floor?
```
Fix: Add CapsuleCollider to Player
```

### Can't move?
```
Fix: Check Rigidbody is attached and Use Gravity is ON
```

### Camera stuck?
```
Fix: Parent Camera to Player, set position (0, 1.6, 0)
```

---

## Want More?

See `DEVELOPER_DOCS.md` for:
- Full script documentation
- Creating custom quests
- Adding new weapons
- Building for release

---

## Support

- Discord: [Coming Soon]
- Email: dev@neondreams.game
