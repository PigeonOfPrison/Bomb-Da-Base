# Bomb Da Base - Unity 2D Platformer

A **2D platformer game prototype** built with Unity featuring advanced character movement, hierarchical state machine (HSM) architecture, object pooling, and multiple weapon systems.

## 🎮 Game Features

- **Advanced 2D Character Movement**: Jump, double jump, wall slide, dash, crouch
- **Hierarchical State Machine (HSM)**: Modular state-based player controller with separate classes for each state
- **Multiple Weapon Systems**: 
  - Ranged weapons with bullet object pooling
  - Raycast-based instant-hit weapons with visual effects
  - Experimental lobbing weapons (bombs)
- **Object Pooling System**: Efficient memory management for bullets and projectiles
- **Unity's New Input System**: Event-driven input handling with support for multiple control schemes
- **Pathfinding Systems**: Both traditional and DOTS-optimized pathfinding implementations

## 🎨 Art Credits

This project uses free assets from the following talented artists:

- **VFX Effects**: [BDragon1727](https://bdragon1727.itch.io/)
- **Background Images**: [CraftPix](https://craftpix.net)
- **Sprites & Characters**: [Pixel Frog](https://pixelfrog-assets.itch.io/)

All art assets remain under their original authors' licenses. See `ASSETS.md` for detailed attribution.

## 🛠️ Requirements

- **Unity 2022.3 LTS** or newer
- **Git** for version control
- **Git LFS** (optional, for large assets)

### Optional Dependencies

For DOTS pathfinding system:
- Unity DOTS packages (Entities, Jobs, Burst, Collections)

## 📥 Setup Instructions

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd "Bomb Da Base"
   ```

2. **Open in Unity:**
   - Launch Unity Hub
   - Click "Add" and select the project folder
   - Open the project with Unity 2022.3 LTS or newer

3. **Create Required ScriptableObjects:**
   
   **Character Stats:**
   - Right-click in Project window → Create → Character → Stats
   - Name it "PlayerStats" and configure movement, jump, and combat parameters
   - Drag to your Player GameObject's PlayerController script

   **Bullet Data:**
   - Right-click in Project window → Create → Weapons → Bullets  
   - Name it "DefaultBulletData" and configure damage, speed, range, etc.
   - Drag to your weapon scripts

4. **Input System Setup:**
   - The project uses Unity's new Input System with `InputSystem_Actions.inputactions`
   - Input mappings support Keyboard, Gamepad, and Touch controls
   - No additional setup required - inputs are handled via the `PlayerInputManager`

5. **Configure Layers:**
   - Set up appropriate layers for Ground, Walls, Enemies in Project Settings
   - Update layer masks in CharacterStats ScriptableObjects accordingly

## � Setting Up Unity's New Input System

This project uses Unity's modern Input System instead of the legacy Input Manager. If you're creating a similar project from scratch, follow these steps:

### **Quick Setup (Project Already Configured)**
The project already includes `InputSystem_Actions.inputactions` with pre-configured controls. The system should work out of the box.

### **Creating Your Own Input System (For Learning)**

**Step 1: Install Input System Package**
1. Open Package Manager (Window → Package Manager)
2. Search for "Input System" 
3. Click Install
4. Restart Unity when prompted

**Step 2: Create Input Actions Asset**
1. Right-click in Project window → Create → Input Actions
2. Name it "PlayerActions" (or similar)
3. Double-click to open Input Actions window

**Step 3: Configure Action Maps & Actions**
```
Player (Action Map)
├── Move (Value, Vector2)
├── Jump (Button) 
├── Attack (Button)
├── Dash (Button)
├── Crouch (Button)
└── PointerPosition (Value, Vector2)
```

**Step 4: Set Up Bindings**
- **Move**: WASD keys, Arrow keys, Gamepad left stick
- **Jump**: Spacebar, Gamepad A button  
- **Attack**: Mouse left click, Gamepad right trigger
- **Dash**: Left Shift, Gamepad right bumper
- **Crouch**: S key, Down arrow, Gamepad B button

**Step 5: Generate C# Class**
1. Check "Generate C# Class" in Input Actions window
2. Click "Apply" to generate PlayerActions.cs

**Step 6: Create Input Manager Script**
```csharp
public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager Instance;
    public PlayerActionAsset actions { get; private set; }
    
    // Static events for other scripts to subscribe to
    public static Action jumpPerformed;
    public static Action attackPerformed;
    // ... other actions
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        actions = new PlayerActionAsset();
        
        // Subscribe to input events
        actions.Player.Jump.performed += ctx => jumpPerformed?.Invoke();
        actions.Player.Attack.performed += ctx => attackPerformed?.Invoke();
    }
    
    void OnEnable() => actions?.Enable();
    void OnDisable() => actions?.Disable();
}
```

### **Helpful Resources**
- **Detailed Tutorial**: [Code Monkey's Input System Guide](https://youtu.be/Yjee_e4fICc?si=c1SPzYXqKUHqKcSa)
- **Unity Documentation**: [Input System Package](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.4/manual/index.html)

### **Why Use New Input System?**
- ✅ **Multi-platform Support**: Automatic keyboard, gamepad, touch support
- ✅ **Event-Driven**: More efficient than Update() polling  
- ✅ **Rebindable Controls**: Easy runtime control remapping
- ✅ **Action-Based**: Semantic actions instead of raw inputs
- ✅ **Better Gamepad Support**: Native support for multiple controllers

## �🏗️ Architecture Overview

### State Machine System
- **Hierarchical State Machine (HSM)**: Each player state has its own class
- **States Include**: Idle, Walking, Jumping, Falling, Dashing, WallSliding, etc.
- **Modular Design**: Easy to add new states and behaviors

### Weapon Systems
- **Object Pooled Bullets**: Efficient memory management using `ObjectPooler.cs`
- **Configurable Data**: Weapons use ScriptableObjects for easy balancing
- **Multiple Types**: Ranged, raycast, and experimental lobbing weapons

### Input Handling
- **Event-Driven Architecture**: Uses Unity's new Input System
- **Static Actions**: `PlayerInputManager` broadcasts input events
- **Multi-Platform**: Supports keyboard, gamepad, and touch inputs

## 📂 Key Scripts

### Core Systems
- `Assets/Scripts/Player_scripts/PlayerInputManager.cs` - Input handling
- `Assets/Scripts/Utilities/ObjectPooler.cs` - Object pooling for bullets
- `Assets/Scripts/Player_scripts/CharacterStats.cs` - Player configuration ScriptableObject

### Weapon Scripts  
- `Assets/Scripts/Weapons/RangedWeapons/RangedWeapon1.cs` - Main ranged weapon
- `Assets/Scripts/Weapons/RangedWeapons/RaycastRangedWeapon.cs` - Instant-hit weapon
- `Assets/Scripts/Weapons/RangedWeapons/BulletData.cs` - Bullet configuration ScriptableObject
- `Assets/Scripts/Weapons/RangedWeapons/Bullet1.cs` - Bullet behavior

### Optional Systems
- `Assets/Scripts/Utilities/Pathfinding.cs` - Traditional A* pathfinding
- `Assets/Scripts/Utilities/Pathfinding2.cs` - DOTS-optimized pathfinding (requires Unity DOTS packages)

## ⚠️ Important Notes

### DOTS Dependencies
The project includes experimental DOTS-based pathfinding (`Pathfinding2.cs`) that uses:
- `Unity.Mathematics`
- `Unity.Collections`
- `Unity.Jobs`
- `Unity.Burst`

**If you don't need pathfinding:**
- Delete `Assets/Scripts/Utilities/Pathfinding2.cs` to avoid compiler errors
- Or install DOTS packages via Package Manager

### ScriptableObject Setup
The game **requires** these ScriptableObjects to function:

1. **CharacterStats** - Right-click → Create → Character → Stats
2. **BulletData** - Right-click → Create → Weapons → Bullets

Without these, player movement and weapons will not work properly.

## 🎮 Controls

### Keyboard
- **WASD** / **Arrow Keys**: Movement
- **Space**: Jump/Double Jump
- **Left Shift**: Dash  
- **S** / **Down Arrow**: Crouch
- **Mouse Click**: Fire weapon
- **R**: Reload (when applicable)

### Gamepad
- **Left Stick**: Movement
- **A Button**: Jump/Double Jump
- **Right Bumper**: Dash
- **Right Trigger**: Fire weapon

## 📄 License

- **Code**: MIT License (see LICENSE file)
- **Art Assets**: Original licenses apply - see ASSETS.md for details

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch
3. Follow the existing code architecture
4. Update ASSETS.md if adding new third-party assets
5. Submit a pull request

## 📝 Development Notes

- Uses Unity's Universal Render Pipeline (URP)
- Optimized for 2D with object pooling for performance
- Modular architecture makes it easy to extend with new features
- Input system supports multiple control schemes simultaneously
- All major systems are documented with in-code comments

---

**Made with Unity 2022.3 LTS**