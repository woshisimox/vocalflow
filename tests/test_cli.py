import pytest

from vocalflow.cli import parse_replace


def test_parse_replace_success() -> None:
    assert parse_replace("a:b") == ("a", "b")


def test_parse_replace_failure() -> None:
    with pytest.raises(ValueError):
        parse_replace("ab")
