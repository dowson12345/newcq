"""Run python Tools/export_actor_parts.py with Pillow >= 9.1. Close Unity during bulk export."""
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
import json
import math
import re
import uuid
from PIL import Image, ImageOps

BASE = Path(__file__).resolve().parents[1] / 'Assets/ResourcesAB'
SOURCE = BASE / 'Android/Player'
WORLD = BASE / 'NewCqWorld'
DATA = BASE / 'NewCqData'
ACTIONS = [('stand', 4, 4), ('run', 6, 10), ('attack', 6, 6 / .45)]
COLS = 12
ROWS = math.ceil(sum(count * 8 for _, count, _ in ACTIONS) / COLS)
SPRITE = re.compile(r'name: (\w+_\d+)\s+rect:\s+serializedVersion: \d+\s+'
                    r'x: (\d+)\s+y: (\d+)\s+width: (\d+)\s+height: (\d+)\s+'
                    r'alignment: \d+\s+pivot: \{x: (.*?), y: (.*?)\}')


def meta(file, template):
    dest = file.with_suffix(file.suffix + '.meta')
    if not dest.exists():
        text = re.sub('guid: [0-9a-f]+', 'guid: ' + uuid.uuid4().hex, template.read_text())
        dest.write_text(text.replace('maxTextureSize: 2048', 'maxTextureSize: 4096')
                        .replace('spriteMode: 1', 'spriteMode: 0'))


def read_frames(folder):
    sprites = {}
    for path in sorted(folder.glob('*.png.meta')):
        with Image.open(path.with_suffix('')) as source:
            for name, x, y, w, h, u, v in SPRITE.findall(path.read_text()):
                if name.split('_')[0] not in {a for a, _, _ in ACTIONS}:
                    continue
                x, y, w, h = map(int, (x, y, w, h))
                y = source.height - y - h
                image = source.crop((x, y, x+w, y+h)).convert('RGBA')
                sprites[name] = image, -round(float(u)*w), round(float(v)*h)-h
    for action, count, _ in ACTIONS:
        for face in range(8):
            for t in range(1, count+1):
                name = f'{action}_{face}{t:04}'
                if name in sprites:
                    yield sprites[name]
                elif face > 4:
                    im, x, y = sprites[f'{action}_{8-face}{t:04}']
                    yield ImageOps.mirror(im), -x-im.width, y
                else:
                    raise ValueError(f'Missing {folder}/{name}')


def export(job):
    folder, sheet = job
    target = WORLD / (sheet + '.png')
    frames = list(read_frames(folder))
    # Align trimmed source sprites around the shared pivot, with a transparent gutter.
    w = math.ceil(max(max(-x, x+im.width) for im,x,y in frames)*.32+2)*4
    h = math.ceil(max(max(-y, y+im.height) for im,x,y in frames)*.32+2)*4
    scale = min(1, 4096/max(w*COLS, h*ROWS))
    atlas = Image.new('RGBA', (COLS*w, ROWS*h))
    for n, (im,x,y) in enumerate(frames):
        # 16/25 source scale, exact central pixel origin for every model.
        half = 25 * math.ceil(max(w,h)/32)
        canvas = Image.new('RGBA', (2*half, 2*half))
        canvas.paste(im, (half+x,half+y))
        mid = half*16//25
        tile = canvas.resize((2*mid,2*mid), Image.Resampling.LANCZOS)
        atlas.paste(tile.crop((mid-w//2,mid-h//2,mid+w//2,mid+h//2)), (n%COLS*w,n//COLS*h))
    if scale < 1:
        atlas = atlas.resize((int(w*scale)*COLS,int(h*scale)*ROWS), Image.Resampling.LANCZOS)
    meta(target, WORLD/'hero.png.meta')
    atlas.save(target)
    return w,h


def main():
    jobs = []
    parts = []
    for kind, slot in {'body': 2, 'weapon': 3}.items():
        root = SOURCE/kind
        for sex in ('male','female'):
            for folder in sorted((root/sex).iterdir()):
                if not folder.is_dir() or not folder.name.isdecimal():
                    continue
                shared = all((root/g/folder.name).is_dir() for g in ('male','female'))
                prefix = kind + (sex[0] if kind == 'weapon' or shared else '')
                sheet = prefix + folder.name
                jobs.append((folder,sheet))
                parts.append(dict(id=int(folder.name), female=sex=='female', slot=slot, sheet=sheet))
    with ProcessPoolExecutor(max_workers=6) as pool:
        for part, (w,h) in zip(parts, pool.map(export, jobs)):
            part.update(width=w, height=h)
    manifest = DATA/'actor_parts.json'
    meta(manifest, DATA/'item_base.json.meta')
    manifest.write_text(json.dumps(dict(columns=COLS, rows=ROWS, maleDefault=30000, femaleDefault=31000,
        actions=[dict(name=a, count=c, fps=f) for a,c,f in ACTIONS], parts=parts), indent=2)+'\n')
    print(f'Exported {len(parts)} parts')


if __name__ == '__main__':
    main()
