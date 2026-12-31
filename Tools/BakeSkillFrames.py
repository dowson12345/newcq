"""Bake the existing Unity sprite curves for the map's RawImage renderer."""
import json, re
from pathlib import Path
from PIL import Image

sprites = {}
for meta in Path('Assets/Arts/Actor/Magic').rglob('*.png.meta'):
    text = meta.read_text(encoding='utf-8-sig')
    guid = re.search(r'guid: (\w+)', text)[1]
    sprites[guid] = meta

cache = {}
def sheet(guid):
    if guid in cache:
        return cache[guid]
    meta = sprites[guid]
    path = meta.with_suffix('')
    text = meta.read_text(encoding='utf-8-sig')
    assert 'textureType: 8' in text, path
    result = {}
    with Image.open(path) as image:
        W, H = image.size
        alpha = image.convert('RGBA').getchannel('A')
    for block in text.split('      rect:\n')[1:]:
        key = re.search(r'internalID: (-?\d+)', block)[1]
        x,y,w,h = [int(re.search(r'\n        '+k+r': (\d+)',block)[1]) for k in ('x','y','width','height')]
        px,py = map(float,re.search(r'pivot: \{x: (.*?), y: (.*?)\}',block).groups())
        assert x+w<=W and y+h<=H and w*h>0, path
        visible = alpha.crop((x,H-y-h,x+w,H-y)).getbbox() is not None
        result[key] = (dict(path=path.as_posix(),u=x/W,v=y/H,du=w/W,dv=h/H,w=w,h=h,px=px,py=py),visible)
    cache[guid] = result
    return result

rows=[]
for p in sorted(Path('Assets/Contrl/Actor/Magic').glob('[123]???/*.anim')):
    if p.parent.name not in '1001 1002 1003 1004 1005 1007 1008 1009 1010 1011 2002 2004 2005 2007 2010 2011 2012 2013 2016 2017 3001 3003 3004 3005 3006 3007 3009 3010 3011 3012 3013 3014 3015 3016 3017'.split() or p.stem=='3010': continue
    text=p.read_text(encoding='utf-8-sig')
    curve=text.split('m_PPtrCurves:')[1].split('attribute:')[0]
    frames=[]
    visible=False
    for time,key,guid in re.findall(r'- time: (\S+)\s+value: \{fileID: (-?\d+), guid: (\w+)',curve):
        atlas=sheet(guid)
        if key not in atlas:
            # Legacy Unity sequential Sprite IDs begin at 21300000.
            index=(int(key)-21300000)//2
            if not 0<=index<len(atlas):
                print('unmatched',p,key); continue
            key=list(atlas)[index]
        frame,lit=atlas[key]
        frames.append(dict(frame,time=float(time)))
        visible |= lit
    assert frames and visible, p
    flip = re.search(r'\n        value: (\S+)',text.split('m_PPtrCurves:')[0])
    rows.append(dict(name=p.parent.name+'/'+p.stem,length=float(re.search(r'm_StopTime: (\S+)',text)[1]),flip=bool(flip and float(flip[1])),frames=frames))
print(len(rows),'clips',len(cache),'textures',sum(len(r['frames']) for r in rows),'frames')
Path('Assets/ResourcesAB/NewCqData/skill_frames.json').write_text(json.dumps(dict(rows=rows),separators=(',',':')),encoding='utf8')
