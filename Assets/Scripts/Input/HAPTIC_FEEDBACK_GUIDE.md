# Haptic Feedback System Guide

## Overview
The HapticFeedbackManager provides a centralized system for gamepad haptic feedback (vibration) throughout IteraQuest. It supports predefined patterns for common game events and custom vibration control.

## Features
- **Predefined Patterns**: Light tap, medium pulse, strong impact, double-tap, rapid vibration, success/failure patterns
- **Coroutine-based Patterns**: Complex vibration sequences that play over time
- **Cross-Platform Support**: Works with PS5, PS4, Xbox controllers, and generic gamepads
- **Easy Integration**: Simple static method calls - no setup required
- **Automatic Singleton**: HapticFeedbackCoroutineRunner manages itself automatically

## Current Implementation

### Player Combat
- **Attack Hit**: `PlayMediumPulse()` for normal attacks, `PlayDoubleTap()` for critical hits
- **Take Damage**: `PlayMediumPulse()` for normal damage, `PlayStrongImpact()` for critical health (<20%)
- **Death**: `PlayFailurePattern()` when player is defeated
- **Level Up**: `PlaySuccessPattern()` when gaining a level

### Monster/Boss Interactions
- **Normal Enemy Hit**: `PlayMediumPulse()` when striking enemies
- **Boss Hit**: `PlayStrongImpact()` when striking bosses (stronger feedback)

### Menu Interactions
- **Menu Navigation**: `PlayLightTap()` when moving between menu options
- **Menu Selection**: `PlayLightTap()` when confirming a menu choice
- **Menu Cancel**: `PlayLightTap()` when canceling an action

## Usage Examples

### Basic Haptic Patterns
```csharp
using IteraQuest;

// Simple taps and pulses
HapticFeedbackManager.PlayLightTap();        // Light feedback
HapticFeedbackManager.PlayMediumPulse();     // Medium feedback
HapticFeedbackManager.PlayStrongImpact();    // Strong feedback
HapticFeedbackManager.PlayDoubleTap();       // Double-tap pattern
HapticFeedbackManager.PlaySuccessPattern();  // Ascending vibration
HapticFeedbackManager.PlayFailurePattern();  // Descending vibration
HapticFeedbackManager.PlayRapidVibration(0.5f); // Rapid vibration for 0.5s
```

### Custom Vibration
```csharp
// Custom rumble with precise control
// Parameters: lowFrequency (0-1), highFrequency (0-1), duration (seconds)
HapticFeedbackManager.PlayRumble(0.8f, 0.6f, 0.3f);

// Stop all haptic feedback
HapticFeedbackManager.Stop();

// Check if haptic is available
if (HapticFeedbackManager.IsHapticAvailable())
{
    HapticFeedbackManager.PlayMediumPulse();
}
```

### Integration in Scripts
```csharp
public class MyGameplaySystem : MonoBehaviour
{
    public void OnEnemyDefeated()
    {
        HapticFeedbackManager.PlaySuccessPattern();
    }

    public void OnPlayerHit(float damage)
    {
        if (damage > 50f)
            HapticFeedbackManager.PlayStrongImpact();
        else
            HapticFeedbackManager.PlayMediumPulse();
    }
}
```

## Haptic Pattern Reference

### PreDefined Patterns

#### PlayLightTap()
- **Duration**: ~0.1 seconds
- **Intensity**: Low (0.5 low, 0.3 high frequency)
- **Use Cases**: Menu navigation, minor interactions
- **Description**: A quick, subtle vibration

#### PlayMediumPulse()
- **Duration**: ~0.2 seconds
- **Intensity**: Medium (0.8 low, 0.6 high frequency)
- **Use Cases**: Normal attacks, regular damage
- **Description**: A balanced, noticeable vibration

#### PlayStrongImpact()
- **Duration**: ~0.2 seconds
- **Intensity**: High (1.0 low, 1.0 high frequency)
- **Use Cases**: Heavy impacts, boss hits, critical damage
- **Description**: A forceful, significant vibration

#### PlayDoubleTap()
- **Duration**: ~0.3 seconds total (two taps with 0.2s delay)
- **Intensity**: High
- **Use Cases**: Critical hits, important achievements
- **Description**: Two rapid, strong pulses

#### PlayRapidVibration(duration)
- **Duration**: Custom (default 0.3 seconds)
- **Intensity**: Alternating medium (0.7 low, 0.5 high)
- **Use Cases**: Charging abilities, sustained effects
- **Description**: Rapid on-off vibration pattern

#### PlaySuccessPattern()
- **Duration**: ~0.5 seconds
- **Intensity**: Ascending (0.3 ? 1.0)
- **Use Cases**: Level ups, quest completion, boss victory
- **Description**: Gradually increasing vibration intensity

#### PlayFailurePattern()
- **Duration**: ~0.5 seconds
- **Intensity**: Descending (1.0 ? 0.2)
- **Use Cases**: Death, defeat, failed actions
- **Description**: Gradually decreasing vibration intensity

## Customization

### Adjust Haptic Intensities
Edit `Assets/Scripts/Input/HapticFeedbackManager.cs`:
```csharp
public static void PlayLightTap()
{
    if (Gamepad.current == null) return;
    PlayRumble(0.5f, 0.3f, ShortPulseDuration); // Adjust these values
}
```

### Adjust Pattern Durations
```csharp
private const float ShortPulseDuration = 0.1f;     // Change for light taps
private const float MediumPulseDuration = 0.2f;    // Change for medium pulses
private const float LongPulseDuration = 0.4f;      // Change for long effects
```

### Create Custom Patterns
Add new static methods to `HapticFeedbackManager`:
```csharp
public static void PlayCustomPattern()
{
    if (Gamepad.current == null) return;
    HapticFeedbackCoroutineRunner.Instance.StartCoroutine(CustomPatternCoroutine());
}

private static System.Collections.IEnumerator CustomPatternCoroutine()
{
    // Your custom pattern logic
    yield break;
}
```

## Motor Frequencies Explained

### Low Frequency Motor
- Frequency: ~100 Hz
- Sensation: Deep, rumbling vibration
- Use: Bass feedback, heavy impacts
- Range: 0-1 (0 = off, 1 = maximum)

### High Frequency Motor
- Frequency: ~300 Hz
- Sensation: Quick, crisp vibration
- Use: Detailed feedback, rapid effects
- Range: 0-1 (0 = off, 1 = maximum)

### Typical Combinations
- **Light**: Low=0.3-0.5, High=0.2-0.3
- **Medium**: Low=0.6-0.8, High=0.4-0.6
- **Strong**: Low=0.9-1.0, High=0.7-1.0

## Performance Considerations
- **Low Impact**: Haptic feedback has negligible performance cost
- **No Frame Rate Impact**: Runs on separate motor control thread
- **Safe Usage**: Automatically stops if gamepad disconnects
- **Memory**: Uses minimal memory for coroutine-based patterns

## Platform-Specific Notes

### PS5 DualSense
- Supports both standard rumble and advanced haptic features
- Current implementation uses standard rumble for compatibility
- Future versions could add adaptive triggers and speaker feedback

### PS4/PS5 (USB)
- Full rumble support
- No additional driver setup needed on Windows

### Xbox Controllers
- Full rumble support on Windows 11+
- Requires Windows drivers for older versions

### Generic Gamepads
- Basic rumble support if device supports it
- Gracefully handles devices without haptic support

## Backward Compatibility
- All haptic calls are **optional** - game works fine without a gamepad
- `IsHapticAvailable()` safely checks before any vibration attempt
- No impact on keyboard/mouse gameplay

## Troubleshooting

### Haptic Feedback Not Working
1. Ensure gamepad is connected
2. Check gamepad supports haptic (most modern controllers do)
3. Verify Windows drivers are updated
4. Call `HapticFeedbackManager.IsHapticAvailable()` to debug

### Too Weak/Strong Vibration
- Adjust frequency values in haptic method calls
- Most gamepads allow vibration intensity settings in their own software
- Check game volume/audio settings (some systems link haptic to audio)

### Patterns Not Playing in Sequence
- Patterns use coroutines and should play in queue
- If needed, call `HapticFeedbackManager.Stop()` before playing new patterns
- Ensure `HapticFeedbackCoroutineRunner` is not destroyed

## Future Enhancements
- [ ] Haptic event system (subscribe to damage/hit events)
- [ ] Customizable intensity profiles (difficulty-based)
- [ ] Performance metrics (CPU/GPU rendering affects timing)
- [ ] Haptic audio visualization
- [ ] PlayStation 5 DualSense adaptive trigger support
- [ ] iOS/Android mobile haptic support
- [ ] Button-press vibration confirmation
- [ ] Enemy-type specific vibration patterns
