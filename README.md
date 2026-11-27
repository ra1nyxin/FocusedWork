# 更专注的保持工作 FocusedWork

复制人在休息时段继续工作，同时保留原版的吃饭、如厕、睡觉和休息时段士气加成。模组阻止复制人执行原版休闲和消毒任务，将膀胱基础增长量减少一半。

复制人不会获得双脚湿透、全身湿透或肺部不适效果，也不会因吸入污染氧而咳嗽；其他下水机制和疾病咳嗽保持原样。无可执行工作时，复制人仍会进入原版闲置状态。洗手、医疗及其他基本需求不受消毒任务限制影响。该版本尚需游戏内实测。

Duplicants continue working during downtime while retaining normal meals, toilet use, sleep, and the vanilla downtime morale bonus. Vanilla recreation and disinfect errands are disabled, and the base bladder increase is reduced by half. Duplicants are immune to Wet Feet, Soaking Wet and Yucky Lungs, and do not cough from polluted oxygen. Other liquid mechanics and disease coughs remain unchanged. Duplicants can still idle when no work is available. Hand washing and medical needs remain available. This version needs in-game testing.

## 构建 / Build

Requires .NET Framework 4.8 and the game assemblies. Override `OniManagedDir` when the game is installed elsewhere.

```powershell
.\build.ps1
```

The script installs the mod to `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\FocusedWork`.
