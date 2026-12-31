"""Read-only audit of inline Unity YAML m_Script references. No Unity import.
Run: python -B Tests/CheckPrefab.py [--source PROJECT] [prefab ...]
Exit 0: all GUIDs indexed; 1: unresolved references; 2: input error.
Metadata presence does not establish compilation or Unity's automatic remapping.
"""
import argparse
from collections import Counter, defaultdict
import json
import os
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]
DEFAULTS = ('Resources/ResourcesAB/Prefabs/UI/DialogLogin.prefab',
            'ResourcesAB/Prefabs/UI/denglujiemian/DialogCreateHero.prefab',
            'ResourcesAB/Prefabs/UI/DialogSelectHero.prefab')
# UnityEngine.UI DLL MonoScript local IDs, verified against the serialized fields.
DLL = {
    'f5f67c52d1564df4a8936ccd202a3bd8': {
        -765806418: ('Image', 'm_Sprite'), 1392445389: ('Button', 'm_OnClick'),
        708705254: ('Text', 'm_FontData')},
    'f70555f144d8491a825f0804e09c671c': {
        -900027084: ('Outline', 'm_EffectDistance'),
        -2095666955: ('GridLayoutGroup', 'm_CellSize')},
}
FIELDS = {'QKUGUIImage': 'image', 'QKUGUIButton': 'button', 'QKUGUIText': 'text',
          'QKUGUITextPro': 'textpro', 'QKUGUICheckBox': 'checkBox',
          'QKUGUIInputField': 'inputField', 'QKUGUIInputFieldPro': 'inputField'}
SPECIAL = {'QKUGUIPanel': 'panel marker + sound settings', 'QKAudioClip': 'clip playback',
           'UIAnimation': 'sprite frames', 'DeviceAdaptPosition': 'device offset'}


def target_roots(root):
    yield root / 'Assets'
    packages = root / 'Packages'
    yield packages
    lock = json.loads((packages / 'packages-lock.json').read_text('utf-8-sig'))
    for name, info in lock['dependencies'].items():
        if (packages / name).is_dir():
            continue
        path = root / 'Library/PackageCache' / (name + '@' + info['version'])
        if path.is_dir():
            yield path
        elif name in ('com.unity.ugui', 'com.unity.textmeshpro'):
            raise ValueError(f'Missing package cache: {path}')


def index(roots):
    result = {}
    for root in roots:
        for folder, dirs, files in os.walk(root):
            dirs[:] = [d for d in dirs if not d.startswith('.') and not d.endswith('~')]
            for name in files:
                if not name.lower().endswith(('.cs.meta', '.dll.meta')):
                    continue
                meta = Path(folder) / name
                with meta.open('rb') as stream:
                    match = re.search(rb'(?m)^guid: ([0-9a-fA-F]{32})', stream.read(512))
                asset = meta.with_suffix('')
                if match and asset.is_file():
                    result[match[1].decode().lower()] = asset
    return result


def audit(path, target, old, standards):
    text = path.read_text('utf-8-sig')
    if not text.startswith('%YAML'):
        raise ValueError(f'Expected Unity text YAML: {path}')
    groups = defaultdict(list)
    objects = {}
    blocks = re.split(r'(?m)^--- !u!\d+ &(-?\d+).*$', text)
    for oid, body in zip(blocks[1::2], blocks[2::2]):
        ref = re.search(r'(?m)^  m_Script: (.*)', body)
        if not ref:
            continue
        guid = re.search(r'guid: ([0-9a-fA-F]{32})', ref[1])
        fid = re.search(r'fileID: (-?\d+)', ref[1])
        key = (guid[1].lower() if guid else 'NULL', int(fid[1]) if fid else 0)
        groups[key].append((oid, body))
        objects[oid] = key
    if len(objects) != len(re.findall(r'(?m)^  m_Script:', text)):
        raise ValueError(f'Unsupported script reference in {path}')

    def label(key):
        guid, fid = key
        if fid in DLL.get(guid, {}):
            return DLL[guid][fid][0]
        asset = target.get(guid) or old.get(guid)
        return asset.stem if asset else '?'

    print('\n', path)
    missing = Counter()
    for (guid, fid), rows in groups.items():
        name = label((guid, fid))
        status = 'FOUND' if guid in target else 'MISSING'
        if guid not in target:
            missing[guid] += len(rows)
        evidence = f'&{rows[0][0]}'
        if name in FIELDS:
            field = FIELDS[name]
            links = Counter()
            for _, body in rows:
                link = re.search(r'(?m)^  ' + field + r': \{fileID: (-?\d+)\}', body)
                links[label(objects[link[1]]) if link and link[1] in objects else 'unbound'] += 1
            evidence += f' {field} -> {dict(links)}'
        elif fid in DLL.get(guid, {}):
            field = DLL[guid][fid][1]
            count = sum('\n  ' + field + ':' in body for _, body in rows)
            evidence += f' {field}={count}/{len(rows)} -> {standards.get(name, "?")}'
        elif name in SPECIAL:
            evidence += ' no 1:1 equivalent: ' + SPECIAL[name]
        print(f'{status:7} {len(rows):3} {guid} {fid:11} {name} {evidence}')
    print(f'{len(missing)}/{len({g for g, _ in groups})} GUIDs missing; '
          f'{sum(missing.values())}/{len(objects)} references unresolved')
    return missing


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source', type=Path, default=Path('F:/bingxue/QK2DGame_3job_huolongbaye(juezhan)'))
    parser.add_argument('--target', type=Path, default=ROOT)
    parser.add_argument('prefabs', nargs='*', help='absolute or relative to source Assets')
    args = parser.parse_args()
    source = args.source / 'Assets'
    try:
        target = index(target_roots(args.target))
        old = index([source / 'Scripts'])
        standards = {p.stem: g for g, p in target.items() if 'com.unity.ugui' in p.as_posix()}
        missing = Counter()
        for item in args.prefabs or DEFAULTS:
            missing.update(audit(source / item, target, old, standards))
        print(f'\nTOTAL missing GUIDs={len(missing)}, references={sum(missing.values())}')
        for guid in sorted(missing.keys() & old.keys()):
            print(guid, old[guid].relative_to(source))
        return int(bool(missing))
    except (ValueError, OSError, KeyError) as exc:
        parser.error(str(exc))


if __name__ == '__main__':
    raise SystemExit(main())
