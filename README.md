# 灵语 (VocalFlow)

VocalFlow 是一个 Windows 原生 AI 输入引擎原型，定位为高频办公与专业沟通场景。

## 当前阶段（MVP 启动）

本次提交完成了第一阶段代码骨架：

- WPF 悬浮胶囊 UI 框架（快捷键触发、状态灯、声波动画占位、ASR 预览）。
- 本地 ASR 抽象层（预留 Whisper.cpp / Sherpa-onnx 适配器）。
- OpenAI 兼容 SSE 流式客户端。
- Advanced Context 内核（滑动窗口 + 应用级隔离 + 全局摘要调度）。
- Long-Term Memory 关键词沉淀与 Prompt 注入。
- UI Automation 光标前文抓取 POC 工具。

## 目录结构

- `src/VocalFlow.App`: WPF 前端与应用编排。
- `src/VocalFlow.Core`: ASR、LLM、Context、Memory 核心模块。
- `src/VocalFlow.UiaProbe`: UIA 光标前文抓取 POC。

## 下一步建议

1. 接入实际音频采集与热键系统。
2. 实现 Text Injection（SendInput / UIA ValuePattern 回退链）。
3. 将摘要器与词典持久化到 SQLite。
