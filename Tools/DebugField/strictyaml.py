"""Strict YAML subset reader for the debug field generator (669). Standard library only (launchers run python -I -S).

Accepted: comments (#), block mappings `key: value` nested by spaces (2 per level), block lists `- scalar`, and scalars
(plain words, integers, `true`/`false`, quoted strings). Everything else is refused with the line number: tabs, flow
style ({} []), anchors/aliases/tags (& * !), multi-documents (---), multi-line scalars, duplicate keys, odd indentation.
Parameter validation (unknown keys/values) is the caller's job; this reader only guarantees an unambiguous tree.
"""
import re

_KEY = re.compile(r'^[A-Za-z_][A-Za-z0-9_-]*$')


class ConfigError(ValueError):
    pass


def _scalar(text, line):
    t = text.strip()
    if t == '':
        raise ConfigError('line %d: empty value' % line)
    if t[0] in '{[&*!|>%@`' or t in ('---', '...'):
        raise ConfigError('line %d: unsupported YAML construct %r' % (line, t))
    if t[0] in '"\'':
        if len(t) < 2 or t[-1] != t[0] or t[0] in t[1:-1]:
            raise ConfigError('line %d: malformed quoted string' % line)
        return t[1:-1]
    if t in ('true', 'false'):
        return t == 'true'
    if re.fullmatch(r'-?\d+', t):
        return int(t)
    if ': ' in t or t.endswith(':'):
        raise ConfigError('line %d: unexpected mapping inside a value' % line)
    return t


def _strip_comment(raw):
    out, quote = [], None
    for i, ch in enumerate(raw):
        if quote:
            if ch == quote:
                quote = None
        elif ch in '"\'':
            quote = ch
        elif ch == '#' and (i == 0 or raw[i - 1] == ' '):
            break
        out.append(ch)
    return ''.join(out).rstrip()


def parse(text):
    lines = []
    for n, raw in enumerate(text.splitlines(), 1):
        if '\t' in raw:
            raise ConfigError('line %d: tabs are not allowed' % n)
        body = _strip_comment(raw)
        if not body.strip():
            continue
        indent = len(body) - len(body.lstrip(' '))
        if indent % 2:
            raise ConfigError('line %d: indentation must be a multiple of 2 spaces' % n)
        if body.strip() in ('---', '...'):
            raise ConfigError('line %d: multiple documents are not supported' % n)
        lines.append((n, indent // 2, body.strip()))
    pos = 0

    def block(level):
        nonlocal pos
        if pos >= len(lines):
            raise ConfigError('missing nested block')
        if lines[pos][2].startswith('- ') or lines[pos][2] == '-':
            items = []
            while pos < len(lines) and lines[pos][1] == level and (lines[pos][2].startswith('- ') or lines[pos][2] == '-'):
                n, _, body = lines[pos]
                if body == '-':
                    raise ConfigError('line %d: nested list items are not supported' % n)
                items.append(_scalar(body[2:], n))
                pos += 1
            return items
        mapping = {}
        while pos < len(lines) and lines[pos][1] == level:
            n, _, body = lines[pos]
            if body.startswith('- '):
                raise ConfigError('line %d: list item where a key was expected' % n)
            if ':' not in body:
                raise ConfigError('line %d: expected `key: value`' % n)
            key, _, rest = body.partition(':')
            key = key.strip()
            if not _KEY.match(key):
                raise ConfigError('line %d: invalid key %r' % (n, key))
            if key in mapping:
                raise ConfigError('line %d: duplicate key %r' % (n, key))
            pos += 1
            if rest.strip() == '':
                if pos >= len(lines) or lines[pos][1] != level + 1:
                    raise ConfigError('line %d: key %r has no value' % (n, key))
                mapping[key] = block(level + 1)
            else:
                if rest[:1] != ' ':
                    raise ConfigError('line %d: a space is required after `:`' % n)
                mapping[key] = _scalar(rest, n)
        if pos < len(lines) and lines[pos][1] > level:
            raise ConfigError('line %d: unexpected indentation' % lines[pos][0])
        return mapping

    if not lines:
        return {}
    if lines[0][1] != 0:
        raise ConfigError('line %d: document must start at column 0' % lines[0][0])
    tree = block(0)
    if pos != len(lines):
        raise ConfigError('line %d: unexpected content' % lines[pos][0])
    if not isinstance(tree, dict):
        raise ConfigError('the document must be a mapping')
    return tree
