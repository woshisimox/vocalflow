# Type4Me (Windows)

这是一个基于 PowerShell + WinForms 的 **Windows 版本 Type4Me**，用于将你输入的文本按设定速度自动“打字”到目标窗口。

## 功能

- 自定义输入文本（多行）
- 可调节打字速度（Chars/sec）
- 可设置随机抖动（Jitter）让节奏更自然
- 3 秒倒计时后开始，方便切换到目标窗口
- 可中途停止

## 运行要求

- Windows 10/11
- PowerShell 5.1+（系统默认）
- 允许执行本地脚本（仅当前会话）：

```powershell
Set-ExecutionPolicy -Scope Process Bypass
```

## 使用方法

1. 打开 PowerShell，进入本目录。
2. 执行：

```powershell
.\type4me.ps1
```

3. 在窗口中输入要输出的文本。
4. 设置 `Chars/sec` 和 `Jitter (ms)`。
5. 点击 **Start (3s countdown)**。
6. 在 3 秒内切换到你要输入内容的目标应用（例如记事本、聊天框、IDE）。
7. 程序会自动逐字符输入。

## 注意事项

- 本工具使用 `System.Windows.Forms.SendKeys`，输入会发送到当前焦点窗口；请确保焦点正确。
- 某些管理员权限窗口或游戏反作弊场景可能拦截模拟输入。
- 请勿用于违反平台条款或法律法规的用途。
