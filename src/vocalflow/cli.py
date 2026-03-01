from __future__ import annotations

import argparse

from .pipeline import KeywordReplace, Pipeline, StripWhitespace, ToLower


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(description="Run a vocalflow text pipeline")
    parser.add_argument("text", help="input text")
    parser.add_argument(
        "--replace",
        action="append",
        default=[],
        metavar="SRC:DST",
        help="replace SRC with DST (can be repeated)",
    )
    return parser


def parse_replace(value: str) -> tuple[str, str]:
    if ":" not in value:
        raise ValueError(f"Invalid replace format: {value}. Expected SRC:DST")
    src, dst = value.split(":", 1)
    return src, dst


def main() -> None:
    args = build_parser().parse_args()

    steps = [StripWhitespace(), ToLower()]
    for pair in args.replace:
        src, dst = parse_replace(pair)
        steps.append(KeywordReplace(source=src.lower(), target=dst.lower()))

    pipeline = Pipeline(steps=steps)
    print(pipeline.run(args.text))


if __name__ == "__main__":
    main()
