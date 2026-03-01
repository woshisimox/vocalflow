from __future__ import annotations

from dataclasses import dataclass
from typing import Protocol


class Step(Protocol):
    def run(self, text: str) -> str:
        """Process text and return new text."""


@dataclass(slots=True)
class StripWhitespace:
    def run(self, text: str) -> str:
        return text.strip()


@dataclass(slots=True)
class ToLower:
    def run(self, text: str) -> str:
        return text.lower()


@dataclass(slots=True)
class KeywordReplace:
    source: str
    target: str

    def run(self, text: str) -> str:
        return text.replace(self.source, self.target)


@dataclass(slots=True)
class Pipeline:
    steps: list[Step]

    def run(self, text: str) -> str:
        for step in self.steps:
            text = step.run(text)
        return text
