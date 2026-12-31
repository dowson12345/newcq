# python -B bake.py <Huolong Assets/ResourcesAB> 1001
from pathlib import Path
from PIL import Image
import struct,sys,re,io,array,functools
src=Path(sys.argv[1]); key=sys.argv[2]
out=Path(__file__).resolve().parents[4]/'ResourcesAB/NewCqWorld'/key
out.mkdir(parents=True,exist_ok=True)
f=io.BytesIO((src/'mapData'/(key+'.bytes')).read_bytes())
def read(fmt): return struct.unpack('<'+fmt,f.read(struct.calcsize('<'+fmt)))
def num():return read('I')[0]
def string():return f.read(num()).decode()
th,tw,h,w,flag=read('HHIIB'); assert flag==1
walk=f.read(w*h); (out/'grid.bytes').write_bytes(f.getvalue()[:13+w*h]);print(out,w,h)
def layer(size):return f.read(w*h*size) if read('B')[0] else bytes(w*h*size)
mid,bg,obj=[array.array('I',layer(4)) for _ in range(3)]; layer(1)
sets=[(string(),num()) for _ in range(num())];objects=[]
for _ in range(num()):
 name=string();H,W,y,x,g,t,*_=read('HHffIB6i');objects.append((int(y),int(x),g))
objects.sort();tiles={}
for name,start in sets:
 f=io.BytesIO((src/'MapTile'/(name+'.bytes')).read_bytes());string();read('HH')
 for _ in range(num()):
  i,W,H=read('IHH');path=string();sprite=string();tiles[start+i]=(path,sprite)
print(len(tiles),len(objects))
@functools.lru_cache(35)
def atlas(path):
 a=Image.open(src/path).convert('RGBA');text=(src/(path+'.meta')).read_text(encoding='utf8');rects={}
 for n,x,y,W,H in re.findall(r'name: (\S+)\s+rect:\s+serializedVersion: \d+\s+x: (\d+)\s+y: (\d+)\s+width: (\d+)\s+height: (\d+)',text):
  x,y,W,H=map(int,(x,y,W,H));rects[n.strip("'")]=(x,a.height-y-H,x+W,a.height-y)
 return a,rects
@functools.lru_cache(None)
def tile(g):
 if g not in tiles:return None
 path,n=tiles[g];a,r=atlas(path);return a.crop(r[n]) if n in r else None
def draw(x,y,g):
 if g:
  a=tile(g)
  if a:canvas.paste(a,(x,y-top-a.height),a)
for top in range(0,h*th,1024):
 canvas=Image.new('RGB',(w*tw,1024))
 for data in (bg,mid,obj):
  for j in range(top//th,min(h,(top+1024)//th+(32 if data is obj else 2))):
   for i in range(w):draw(i*tw,(j+1)*th,data[j*w+i])
 for y,x,g in objects:
  if top<y<top+2048:draw(x,y,g)
 for x in range(0,w*tw,1024):canvas.crop((x,0,x+1024,1024)).save(out/('%d_%d.jpg'%(x//1024,top//1024)),quality=84)
 print(top)
