# Ibtikari - The Search for a Lost Name

## Overview

**Ibtikari** is an interactive 3D adventure game developed for the **Project 2 Market Event**, hosted by the **Innovation, Creativity and Entrepreneurship Center at BAU (Beirut Arab University)**.

In this immersive mini-game, players embark on a journey to help Ibtikari, the event's virtual character, recover their lost name during the market event. Players navigate through an interactive 3D environment, solving puzzles and exploring the event space to reunite Ibtikari with their identity.

## ScreenShots

<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/38e43f36-1300-4f2e-9eed-046ca45e5de4" />

<p align="center">
  <img width="300" alt="image" src="https://github.com/user-attachments/assets/7faa7f36-540a-4a5b-9c17-5f2de93077f3" />
<img width="300" alt="image" src="https://github.com/user-attachments/assets/66d50ac1-c932-413b-98df-3ea6d12a1904" />

</p>

<p align="center">
<img width="300" alt="image" src="https://github.com/user-attachments/assets/30ed3dd4-b281-4d90-951c-17e68481f2f5" />
<img width="300" alt="image" src="https://github.com/user-attachments/assets/cdfc5e96-e42f-46fd-af29-4fa948162674" />
</p>

## Project Information

- **Event**: Project 2 Market Event
- **Organization**: Innovation, Creativity and Entrepreneurship Center at BAU
- **Roles**: Project Planner, Game Developer, Technical Artist
- **Release Date**: October 2024

## Technical Stack

### Game Engine & Tools
- **Unity Engine** - Game development engine
- **Blender** - 3D modeling and asset creation
- **Photoshop** - UI/UX design and graphics
- **AI Tools** - UI design assistance and content generation

### Key Features
- Third-person 3D exploration gameplay
- Dynamic camera system with collision detection
- Player movement and animation system
- Score tracking and leaderboard functionality
- Multiple game scenes (Menu, Game, Win/Lose states)
- Sound management and particle effects
- Cutscene system for storytelling
- BAU IT faculty environment

## Project Structure

```
Assets/
├── 3d models/              # 3D model assets (Blender exports)
│   ├── 3d-model.fbx
│   ├── Ballones.fbx
│   ├── computer.fbx
│   ├── Hydroponics.fbx
│   └── Materials (*.mat)
├── animations/             # Character and object animations
├── fonts/                  # UI fonts
├── Ibtikari/              # Character-specific assets
├── Input/                 # Input configuration
├── letters/               # Letter/text assets
├── mat/                   # Additional materials
├── NPC/                   # Non-player character assets
├── prefabs/               # Reusable game object prefabs
├── Scenes/                # Game scenes
│   ├── Start
│   ├── Game
│   ├── Win
│   ├── Lose
│   └── Menu
├── Scripts/               # Core game scripts (C#)
├── Sound/                 # Audio assets and effects
├── sprites/               # 2D sprites for UI
├── Sci-Fi UI/            # UI theme assets
├── SCI-FI_UI_SFX_PACK/   # Sound effects pack
├── TextMesh Pro/          # TextMesh Pro resources
├── timeline/              # Timeline animations
└── Violet Theme Ui/       # Alternative UI theme
```

## Core Scripts

### Game Management
- **Scene_Manager.cs** - Handles scene transitions, loading, and fade effects
- **MenuManager.cs** - Main menu and UI management
- **CutSceneManager.cs** - Manages cutscenes and storytelling sequences

### Player Systems
- **PlayerManager.cs** - Core player logic and game state management
- **PlayerMovement.cs** - Character movement mechanics
- **AnimatorManager.cs** - Animation state management and control
- **PlayerSoundManager.cs** - Sound effects and audio playback
- **InputManager.cs** - Input handling from keyboard/controller

### Camera System
- **CameraManager.cs** - Third-person camera following the player with collision detection and smooth interpolation

### Game Features
- **ScoreManager.cs** - Score tracking and leaderboard display (top 10 players)
- **Timer.cs** - Gameplay timer and countdown functionality
- **ParticleControl.cs** - Particle effects management
- **SavedData.cs** - Player data persistence (names and scores)

### Utilities
- **ResetBool.cs** - Animation state reset utilities
- **ResetJumping.cs** - Jump state management

## Gameplay Mechanics

### Objective
Help Ibtikari recover their lost name by exploring the event venue and solving challenges.

### Game Flow
1. **Start Scene** - Introduction and character setup
2. **Game Scene** - Main exploration and puzzle-solving
3. **Win/Lose Scenes** - Game conclusion with score tracking
4. **Leaderboard** - View top 10 player times

### Features
- **3D Exploration** - Navigate through a detailed event environment
- **Smooth Camera System** - Dynamic third-person camera with collision awareness
- **Player Animation** - Contextual character animations for movement and actions
- **Scoring System** - Time-based scoring (minutes:seconds format)
- **Data Persistence** - Save player names and scores for leaderboard display

## Controls

- **Movement** - WASD or Gamepad Left Stick
- **Camera** - Mouse/Right Stick
- **Interact** - Space/Gamepad Button
- **Menu Navigation** - Arrow Keys or Gamepad D-Pad

## Audio

The project includes:
- Sci-Fi UI sound effects pack for menu interactions
- Background music and ambient sounds
- Player action sound effects
- Cutscene voice over

## Development Notes

### Technical Highlights
- **Camera Collision Detection** - Prevents camera clipping through objects using sphere casts
- **Smooth Damping** - Player and camera movement use Vector3.SmoothDamp for fluid motion
- **Data Serialization** - Player scores saved using Unity's serialization system
- **Animation Blending** - Smooth transitions between animation states
- **Scene Management** - Singleton pattern for persistent scene manager

### Performance Considerations
- Optimized 3D models from Blender
- Efficient particle systems for visual effects
- Proper layer management for collision and rendering

## Art Style

The game features a **sci-fi aesthetic** with:
- Modern UI design elements
- Custom 3D-modeled environments
- Professional character design (Ibtikari)
- Thematic visual effects and particle systems

## Credits

### Team
- **Project Planner** - Motaz Shaheen
- **Game Developer** - Motaz Shaheen, Abdalrahman Atyani
- - **3D artist** - Anas Daraghmah, Ahmad Shobaki
- **Technical Artist** - Abdalrahman Atyani

### Tools & Resources
- **3D Modeling**: Blender
- **Game Engine**: Unity
- **UI Design**: Photoshop + AI Tools
- **Audio**: SCI-FI_UI_SFX_PACK

## Future Enhancements

Potential improvements for future versions:
- Additional puzzle mechanics
- Mobile optimization
- Extended narrative storyline
- More interactive NPCs and dialogue systems

## License

This project was developed for the Project 2 Market Event at BAU. All rights reserved to:
Abdalrahman Atyani
Motaz Shaheen
Anas Daraghmah
Ahmad Alshobaki

---

**Enjoy your journey in finding Ibtikari's lost name! Good luck! 🎮**
