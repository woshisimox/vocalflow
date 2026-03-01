# vocalflow

`vocalflow` 是一个轻量的语音文本处理流程示例项目。

## 功能

- 定义可组合的处理步骤（pipeline step）
- 提供内置步骤：去空白、转小写、关键词替换
- 支持通过 Python API 或命令行执行

## 快速开始

```bash
python -m venv .venv
source .venv/bin/activate
pip install -e .
```

命令行示例：

```bash
vocalflow "  Hello WORLD  " --replace WORLD:Codex
```

输出：

```text
hello codex
```

## 测试

```bash
pytest
```
