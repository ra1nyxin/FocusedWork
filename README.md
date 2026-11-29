# 更专注的保持工作 FocusedWork

复制人在休息时段继续工作，同时保留原版的吃饭、如厕、睡觉和休息时段士气加成。模组阻止复制人执行原版休闲和消毒任务，将膀胱基础增长量和体力净消耗速度减少一半，体力恢复速度不变。

复制人不会获得双脚湿透、全身湿透或肺部不适效果，也不会因吸入污染氧而咳嗽；其他下水机制和疾病咳嗽保持原样。无可执行工作时，复制人仍会进入原版闲置状态。洗手、医疗及其他基本需求不受消毒任务限制影响。

野生及种植的可收获作物会自动标记为成熟后收获，不能通过植物按钮或收获工具关闭。复制人仍需能够到达并执行收获任务。模组会将植物的自动收获设置写入存档；禁用模组后可以再次手动更改。

Duplicants continue working during downtime while retaining normal meals, toilet use, sleep, and the vanilla downtime morale bonus. Vanilla recreation and disinfect errands are disabled. Base bladder increase and net stamina consumption are halved; stamina recovery is unchanged. Duplicants are immune to Wet Feet, Soaking Wet and Yucky Lungs, and do not cough from polluted oxygen. Other liquid mechanics and disease coughs remain unchanged. Duplicants can still idle when no work is available. Hand washing and medical needs remain available.

Harvestable wild and planted crops are automatically designated for harvest and cannot be disabled with the plant button or harvest tool. Duplicants must still be able to reach and perform the errand. The setting is saved with the plant and can be changed again after disabling the mod.

## 构建 / Build

Requires .NET Framework 4.8 and the game assemblies. Override `OniManagedDir` when the game is installed elsewhere.

```powershell
.\build.ps1
```

The script installs the mod to `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\FocusedWork`.
