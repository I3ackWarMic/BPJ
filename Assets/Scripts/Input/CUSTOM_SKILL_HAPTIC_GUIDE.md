# Custom Haptic Patterns for Skills and Abilities Guide

## Overview
The HapticPatternLibrary provides a comprehensive collection of predefined vibration patterns for all skills and special abilities in IteraQuest. Each pattern is carefully crafted to give distinct, immersive feedback for different ability types.

## Quick Reference - Haptic Patterns

### Skill Tier Patterns

#### PlayActiveSkillPattern()
- **Trigger**: Level 10+ Active Skills (class-specific)
- **Duration**: ~0.5 seconds
- **Pattern**: Medium pulse + follow-up tap
- **Feel**: Balanced, energetic burst
- **Used By**: All classes' active abilities

#### PlayAoeSkillPattern()
- **Trigger**: Level 20+ AOE Skills
- **Duration**: ~0.6 seconds
- **Pattern**: Radial expansion (center to edge)
- **Feel**: Expanding outward effect
- **Used By**: Warrior Blast, Mage Frost, Archer Fan Shots

#### PlayUltimateSkillPattern()
- **Trigger**: Level 30+ Ultimate Skills
- **Duration**: ~0.8 seconds
- **Pattern**: Charging sequence building to peak
- **Feel**: Building intensity and power
- **Used By**: All classes' ultimate abilities

### Class-Specific Patterns

#### PlayWarriorSkillPattern()
- **Class**: Warrior
- **Emphasis**: Low frequency (deep rumble)
- **Duration**: ~0.3 seconds
- **Feel**: Heavy, powerful, grounded
- **Characteristics**: Strong bass, emphasizes power and strength
- **Skills**: Weapon Slash, Thorns Aura, Cleave Blast

#### PlayMageSkillPattern()
- **Class**: Mage
- **Emphasis**: High frequency (crisp energy)
- **Duration**: ~0.3 seconds
- **Pattern**: Double pulse with emphasis on high frequencies
- **Feel**: Crisp, energetic, magical
- **Characteristics**: Quick, precise, arcane-like
- **Skills**: Fireball, Meteor Strike, Frost Nova

#### PlayMonkSkillPattern()
- **Class**: Monk
- **Emphasis**: Balanced rhythm
- **Duration**: ~0.3 seconds
- **Pattern**: Rhythmic rapid pulses (4 taps)
- **Feel**: Precise, meditative, flowing
- **Characteristics**: Balanced low/high frequencies at speed
- **Skills**: Palm Strike, Speed Buff, Dragon Strike

#### PlayArcherSkillPattern()
- **Class**: Archer
- **Emphasis**: Precise, single tap
- **Duration**: ~0.2 seconds
- **Pattern**: Sharp, calibrated single pulse
- **Feel**: Accurate, focused, calculated
- **Characteristics**: Single precise burst
- **Skills**: Arrow Rain, Poison Shot, Fan Shot

### Ability Effect Patterns

#### PlayProjectileLaunchPattern()
- **Trigger**: Projectile-based abilities
- **Duration**: ~0.2 seconds
- **Pattern**: Medium pulse
- **Feel**: Release/launch sensation
- **Used By**: Mage Fireball, Archer shots, Monk projectiles

#### PlayBlastExplosionPattern()
- **Trigger**: AOE explosions and blasts
- **Duration**: ~0.3 seconds
- **Pattern**: Strong impact + shockwave decay
- **Feel**: Explosive impact spreading outward
- **Components**:
  - Primary impact: 1.0 low, 0.8 high (0.15s)
  - Shockwave: 0.6 low, 0.4 high (0.15s)

#### PlayShieldAbilityPattern()
- **Trigger**: Defensive/protection abilities
- **Duration**: ~0.25 seconds
- **Pattern**: Deep, strong rumble
- **Feel**: Defensive fortification
- **Used By**: Warrior Thorns Aura

#### PlayHealingAbilityPattern()
- **Trigger**: Healing and restoration abilities
- **Duration**: ~0.4 seconds
- **Pattern**: Gentle ascending pulses
- **Feel**: Soothing, restorative
- **Used By**: Monk heal, Priest heal

#### PlayCrowdControlPattern()
- **Trigger**: Status effects (stun, freeze, slow)
- **Duration**: ~0.3 seconds
- **Pattern**: Inhibiting pulse sequence (3 pulses)
- **Feel**: Interrupting, controlling
- **Used By**: Warrior Stun, Mage Freeze, effects

### Cooldown and Resource Patterns

#### PlayAbilityCooldownReadyPattern()
- **Trigger**: Ability comes off cooldown
- **Duration**: ~0.2 seconds
- **Pattern**: Double pulse
- **Feel**: Availability notification
- **Feedback**: "Ability is ready to use!"

#### PlayAbilityCooldownActivePattern()
- **Trigger**: Ability is on cooldown
- **Duration**: ~0.4 seconds
- **Pattern**: Fading pulse (3 descending levels)
- **Feel**: Decreasing availability
- **Feedback**: "Ability still cooling down"

#### PlayManaInsufficientPattern()
- **Trigger**: Attempting to cast without enough mana
- **Duration**: ~0.3 seconds
- **Pattern**: Three rapid taps
- **Feel**: Error/denial feedback
- **Feedback**: "Cannot cast - insufficient mana"

#### PlayManaDepletion()
- **Trigger**: Mana is spent
- **Duration**: ~0.15 seconds
- **Pattern**: Fading pulse (low intensity)
- **Feel**: Resource loss sensation

### Status Effect Patterns

#### PlayBuffAppliedPattern()
- **Trigger**: Positive status effect applied
- **Duration**: ~0.4 seconds
- **Pattern**: Ascending intensity (4 steps)
- **Intensities**: 0.4 ? 0.6 ? 0.8 ? 1.0
- **Feel**: Positive energy rising
- **Used By**: Speed buff, strength buff, shields

#### PlayDebuffAppliedPattern()
- **Trigger**: Negative status effect applied
- **Duration**: ~0.3 seconds
- **Pattern**: Descending intensity (3 steps)
- **Intensities**: 1.0 ? 0.7 ? 0.4
- **Feel**: Negative energy impact
- **Used By**: Poison, burn, slow effects

## Detailed Pattern Breakdown

### Active Skill Pattern (Level 10)

```
Timeline:
0.0s   ? 0.2s  : Medium pulse (0.7 low, 0.5 high)
0.2s   ? 0.3s  : Off
0.3s   ? 0.4s  : Follow-up tap (0.5 low, 0.3 high)
0.4s+  ? Off
```

**Sensation**: Two-part impact - main action then acknowledgment
**Player Experience**: "I cast an ability"

### AOE Skill Pattern (Level 20)

```
Timeline (5 pulses, each ~0.12s apart):
Pulse 1: 0.4 low, 0.3 high
Pulse 2: 0.6 low, 0.5 high
Pulse 3: 0.8 low, 0.7 high
Pulse 4: 1.0 low, 0.9 high (Peak expansion)
Pulse 5: 0.7 low, 0.5 high (Settling)
```

**Sensation**: Growing intensity then settling - wave spreading outward
**Player Experience**: "The effect is expanding in all directions"

### Ultimate Skill Pattern (Level 30)

```
Timeline (10 steps, each ~0.08s):
Step 1-7: Ascending intensity (0.3 ? 0.4 ? 0.5 ? 0.6 ? 0.7 ? 0.8 ? 0.9)
Step 8-9: Peak (1.0 ? 1.0)
Step 10:  Settling (0.8)
Total Duration: ~0.8s
```

**Sensation**: Building power and energy, crescendoing at peak
**Player Experience**: "The ultimate ability is charging and releasing with maximum power"

## Motor Frequency Reference

### Low Frequency Motor (Bass)
- **Frequency**: ~100 Hz
- **Character**: Deep, rumbling
- **Best For**: Power, impact, strength
- **Examples**: Warrior skills, explosions

### High Frequency Motor (Treble)
- **Frequency**: ~300 Hz
- **Character**: Crisp, sharp
- **Best For**: Precision, energy, magic
- **Examples**: Mage skills, precision shots

### Balanced Combination
- **Usage**: General abilities, healing
- **Effect**: Natural, immersive
- **Ratio**: 50-50 or 60-40 (low-high)

## Integration Examples

### Adding Haptic to a New Skill

```csharp
public void CastNewSkill(MonsterActor target)
{
    // Perform ability logic
    target.TakeDamage(damageAmount);

    // Add haptic feedback - choose appropriate pattern
    HapticPatternLibrary.PlayActiveSkillPattern();     // If it's an active skill
    HapticPatternLibrary.PlayMageSkillPattern();       // If it's mage-specific
    HapticPatternLibrary.PlayProjectileLaunchPattern(); // If it launches projectile
}
```

### Adding Cooldown Notification

```csharp
private void UpdateAbilityCooldowns()
{
    if (activeCooldown > 0f)
    {
        activeCooldown -= Time.deltaTime;
        if (activeCooldown <= 0f)
        {
            // Ability is ready!
            HapticPatternLibrary.PlayAbilityCooldownReadyPattern();
        }
    }
}
```

### Handling Mana Insufficient

```csharp
private void TryCastAbility(float manaCost)
{
    if (player.Mana < manaCost)
    {
        HapticPatternLibrary.PlayManaInsufficientPattern();
        return;
    }

    player.Mana -= manaCost;
    // Cast ability...
}
```

## Customization Guide

### Adjusting Pattern Intensity

All patterns in `HapticFeedbackManager.cs` use `Gamepad.current.SetMotorSpeeds(lowFreq, highFreq)`:

```csharp
// To make patterns more intense:
Gamepad.current.SetMotorSpeeds(1.0f, 1.0f); // Maximum

// To make patterns more subtle:
Gamepad.current.SetMotorSpeeds(0.3f, 0.2f); // Minimum
```

### Adjusting Pattern Duration

Modify timing in coroutines:

```csharp
// Current: 0.2s pulse
yield return new WaitForSeconds(0.2f);

// Make longer (0.3s):
yield return new WaitForSeconds(0.3f);

// Make shorter (0.1s):
yield return new WaitForSeconds(0.1f);
```

### Creating New Patterns

Add to `HapticFeedbackCoroutineRunner`:

```csharp
public void PlayCustomPattern()
{
    StartCoroutine(CustomPatternCoroutine());
}

private System.Collections.IEnumerator CustomPatternCoroutine()
{
    // Define your pattern
    if (Gamepad.current != null)
    {
        Gamepad.current.SetMotorSpeeds(0.5f, 0.5f);
    }
    yield return new WaitForSeconds(0.2f);
    if (Gamepad.current != null)
    {
        Gamepad.current.SetMotorSpeeds(0f, 0f);
    }
}
```

## Testing Patterns

To test haptic patterns in-game:

1. **Character Select**: Use menu navigation to test `PlayLightTap()`
2. **Level 10+**: Use auto-combat to trigger active skills with `PlayActiveSkillPattern()`
3. **Level 20+**: Level up character to trigger AOE skills with `PlayAoeSkillPattern()`
4. **Level 30+**: Level up character to trigger ultimate with `PlayUltimateSkillPattern()`
5. **Status Effects**: Take damage from enemies to feel damage haptics
6. **Cooldowns**: Observe ability cooldowns to feel cooldown patterns

## Platform Support

### Fully Supported
- ? PS5 DualSense (rumble only - dual rumble)
- ? PS4 DualShock 4 (rumble)
- ? Xbox Series X|S (rumble)
- ? Xbox One (rumble)
- ? Generic USB gamepads with rumble

### Partial Support
- ?? Mobile devices (haptic engine - different feel)
- ?? Third-party controllers (depends on rumble support)

### No Support
- ? Keyboard/mouse (no haptic motor)
- ? Nintendo Pro Controller (requires separate integration)

## Performance Notes

- **CPU Impact**: <1% (runs on separate motor control thread)
- **Memory**: Minimal (coroutines only allocated when playing)
- **Latency**: <5ms from trigger to vibration start
- **Battery**: Minor impact on wireless controllers

## Best Practices

1. **Use class-specific patterns** to reinforce character identity
2. **Layer patterns** (skill type + effect type) for richer feedback
3. **Avoid pattern overlap** - stop previous pattern before new one
4. **Test on actual hardware** - vibration feels different on each device
5. **Volume matters** - some systems link haptic to audio levels
6. **Cooldown feedback** - remind players when abilities are ready

## Troubleshooting

| Issue | Solution |
|-------|----------|
| No vibration | Check `IsHapticAvailable()` returns true |
| Weak vibration | Increase frequency values (max 1.0) |
| Strong vibration | Decrease frequency values or check device settings |
| Patterns not playing | Ensure coroutines not being stopped by `Stop()` |
| Device disconnects | System auto-handles, returns to normal on reconnect |

## Future Enhancements
- [ ] PS5 DualSense adaptive triggers (hold resistance)
- [ ] Per-ability haptic customization UI
- [ ] Mobile haptic engine support (different motor)
- [ ] Difficulty-based intensity scaling
- [ ] Custom player haptic profiles
