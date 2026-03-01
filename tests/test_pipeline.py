from vocalflow.pipeline import KeywordReplace, Pipeline, StripWhitespace, ToLower


def test_pipeline_basic_flow() -> None:
    pipeline = Pipeline(
        steps=[
            StripWhitespace(),
            ToLower(),
            KeywordReplace(source="world", target="codex"),
        ]
    )

    assert pipeline.run("  Hello WORLD  ") == "hello codex"
