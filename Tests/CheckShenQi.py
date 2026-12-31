"""Verify the shared runtime against the local ShenQi checkout, without rewriting it."""
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1] / 'Assets/Scripts'
source = Path(sys.argv[1] if len(sys.argv) > 1 else 'D:/workspace/ShenQi')
scripts = source / 'Assets/Scripts'
cache = source / 'Library/PackageCache'


def compare(src, dst, pattern='**/*.cs', strict=True):
    expected = {p.relative_to(src) for p in src.glob(pattern)}
    if not expected:
        raise SystemExit(f'Missing reference: {src}')
    actual = {p.relative_to(dst) for p in dst.glob(pattern)}
    changed = {p for p in expected & actual if (src/p).read_bytes() != (dst/p).read_bytes()}
    errors = changed | (expected - actual)
    if strict:
        errors.update(actual - expected)
    if errors:
        raise SystemExit(f'{dst}: mismatched files: {sorted(map(str, errors))}')
    print(f'PASS {dst.name}: {len(expected)} identical scripts')


compare(next(cache.glob('com.sx.gf@*/Runtime')), root/'Foundation')
compare(scripts/'Game/Modules', root/'Game/Modules')
compare(scripts/'AOT', root/'AOT', '*.cs', strict=False)
compare(scripts/'Behaviour', root/'Behaviour', 'GameEntry.cs')
compare(scripts/'ExceptionCatcher', root/'ExceptionCatcher')
