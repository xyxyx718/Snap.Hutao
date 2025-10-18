# 配置自定义注入 DLL

从 Snap Hutao vNext 开始，可以通过两种方式让启动流程在岛屿模式下尝试注入第三方 DLL：

1. **应用设置（原有方式）**：`LaunchExecutionArbitraryLibrary` 仍然会从应用本地设置（`ApplicationDataCompositeValue`）中读取。如果你已经通过调试工具或其它方式成功写入该键，行为不会发生变化。
2. **文本清单（新增方式）**：现在可以在数据目录（通常是 `%LOCALAPPDATA%\Packages\<Snap Hutao 包名>\LocalState\Hutao`）下手动创建一个 `LaunchExecutionArbitraryLibrary.txt` 文件。启动器会把文件中的每一行视作一个待注入的 DLL 路径，与设置中的条目合并后去重再逐一尝试。

## 文本清单格式
- 每行代表一个 DLL 的绝对路径。
- 允许使用 `#` 或 `//` 开头的注释行。
- 空行会被忽略。
- 文件示例：
  ```txt
  # 我的调试 Hook
  D:\Tools\MyInject\DebugHook.dll
  // 发布环境
  D:\Tools\MyInject\ReleaseHook.dll
  ```

## 常见问题
- **文件不存在或扩展名不是 `.dll`**：该条目会被跳过且不会中断启动。
- **DLL 路径重复**：启动器会自动去重，不会重复注入。
- **仍需管理员权限**：和原有流程一致，只有在岛屿模式并以管理员身份运行时才会尝试注入。

通过这种方式，可以在不需要 WinRT 包身份的情况下维护 DLL 列表，避免了在 PowerShell 中直接访问 `ApplicationData.Current.LocalSettings` 时出现 `0x80073D54` 等错误。
