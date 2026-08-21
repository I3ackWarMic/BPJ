# Controller Input Mapping Guide

## Overview
This document describes the gamepad/controller input mappings for IteraQuest. The game uses Unity's new Input System for modern gamepad support (PS5, PS4, Xbox controllers, etc.).

## Input Mapping Summary

### Camera Control
- **Right Stick (Up/Down/Left/Right)**: Rotate camera in all directions
- **Mouse (Right-click or Alt+Left-click)**: Alternative mouse-based camera control (unchanged)

### Menu Navigation
- **D-Pad (Up/Down/Left/Right)** or **Left Stick**: Navigate between menu buttons
- **South Button (A / X)**: Select/confirm menu option
- **East Button (B / O)**: Cancel/go back (framework ready for implementation)

### Movement
- **Left Stick**: Move character forward/backward and strafe left/right
- **WASD Keys**: Alternative keyboard-based movement (unchanged)

### Combat Actions
- **West Button (Y / Triangle)**: Action/ability button (framework ready)
- **North Button (X / Square)**: Primary attack button (framework ready)
- **Left Trigger (LT)**: Left trigger value (0-1, framework ready)
- **Right Trigger (RT)**: Right trigger value (0-1, framework ready)

## Implementation Details

### Files Modified/Created

#### 1. `Assets/Scripts/Player/ThirdPersonOrbitCamera.cs`
- Added gamepad right stick input support for camera rotation
- New parameter: `GamepadSensitivity` (default 200f) - adjust to fine-tune rotation speed
- Maintains backward compatibility with mouse controls

#### 2. `Assets/Scripts/Input/GamepadInputHelper.cs` (NEW)
- Centralized static helper class for all gamepad input
- Provides convenient methods for checking controller state
- Methods include:
  - `GetMovementInput()` - Left stick movement
  - `GetCameraInput()` - Right stick rotation
  - `GetMenuNavigationInput()` - D-Pad or left stick for UI navigation
  - `IsSelectPressedThisFrame()` - South button (A/X)
  - `IsCancelPressedThisFrame()` - East button (B/O)
  - `IsActionPressedThisFrame()` - West button (Y/Triangle)
  - `IsPrimaryAttackPressedThisFrame()` - North button (X/Square)
  - `GetLeftTrigger()` / `GetRightTrigger()` - Analog trigger values
  - `IsGamepadConnected()` - Check if controller is available

#### 3. `Assets/Scripts/UI/HudController.cs`
- Added gamepad menu navigation support
- D-Pad or left stick navigate between buttons
- South button (A/X) selects the highlighted button
- Implements button highlighting with `_menuNavigationCooldown` (0.2s between navigations for smooth control)
- Supports all three menus: Character Select, Defeat Choice, Boss Ready

### Button Layout Reference
- **South Button**: A (Xbox), X (PS4), Cross (PS5) - Confirm/Select
- **East Button**: B (Xbox), O (PS4), Circle (PS5) - Cancel/Back
- **West Button**: Y (Xbox), Triangle (PS4), Triangle (PS5) - Action
- **North Button**: X (Xbox), Square (PS4), Square (PS5) - Primary Attack
- **D-Pad**: Arrow directions for menu navigation
- **Left Stick**: Movement or menu navigation
- **Right Stick**: Camera rotation
- **Left/Right Triggers**: Analog input (ready for abilities)

## Usage Instructions

### For Players
1. Connect a gamepad (PS5, PS4, Xbox controller, etc.)
2. Use **Right Stick** to rotate the camera
3. Use **D-Pad** or **Left Stick** to navigate menus
4. Press **South Button (A/X)** to select menu options
5. Use **Left Stick** to move your character

### For Developers
To use gamepad input in your scripts:

```csharp
using UnityEngine;
using IteraQuest;

public class MyGameplayScript : MonoBehaviour
{
    private void Update()
    {
        // Check if gamepad is connected
        if (!GamepadInputHelper.IsGamepadConnected()) return;

        // Get movement input
        Vector2 moveInput = GamepadInputHelper.GetMovementInput();

        // Check button press this frame
        if (GamepadInputHelper.IsSelectPressedThisFrame())
        {
            // Do something when A/X is pressed
        }

        // Get analog trigger value
        float rightTrigger = GamepadInputHelper.GetRightTrigger();
    }
}
```

## Customization

### Adjust Camera Sensitivity
Edit `Assets/Scripts/Player/ThirdPersonOrbitCamera.cs`:
- `Sensitivity` = Mouse sensitivity (default 140f)
- `GamepadSensitivity` = Gamepad sensitivity (default 200f)

### Adjust Menu Navigation Cooldown
Edit `Assets/Scripts/UI/HudController.cs`:
- `_menuNavigationCooldown = 0.2f;` - Decrease for faster navigation, increase for slower

### Add More Input Actions
Add new methods to `GamepadInputHelper.cs` following the existing pattern:

```csharp
public static bool IsMyButtonPressedThisFrame()
{
    if (Gamepad.current == null) return false;
    return Gamepad.current.buttonName.wasPressedThisFrame;
}
```

## Tested Platforms
- Windows 10/11 with Xbox controllers
- PS4/PS5 controllers (via USB or Bluetooth)
- Generic gamepads compatible with Unity Input System

## Backward Compatibility
All changes are fully backward compatible:
- Mouse controls still work for camera rotation
- Keyboard (WASD) still works for movement
- Menu can still be navigated with mouse clicks
- All existing game functionality is preserved

## Future Enhancements
Potential areas for expansion:
- Haptic feedback / vibration on attacks/damage
- Adaptive triggers support (PS5)
- Custom button remapping
- Turbo/rapid-fire options
- Accessibility features (button hold times, stick dead zones)
