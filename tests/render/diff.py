from PIL import Image,ImageChops
from pathlib import Path
import sys
def load(path):
 return Image.frombytes("RGBA",(1280,720),path.read_bytes()).transpose(Image.Transpose.FLIP_TOP_BOTTOM).convert('RGB')
def compare(l,r):
 ls=[]
 for path in sorted(Path(l,l).glob("1????-*.rgba")):
  other=Path(r,r,path.name)
  if not other.exists():continue
  a,b=load(path),load(other)
  delta=ImageChops.difference(a,b)
  if r=='standard':delta=delta.crop((165,212,1115,520))
  count=delta.convert('L').histogram()
  ls.append((sum(count[24:]),int(path.stem.split('-')[0])-10000,delta.getbbox()))
 print(l,r,len(ls),'changed',sum(i[0]>0 for i in ls),'largest',sorted(ls,reverse=True)[:6])
for r in sys.argv[2:]:compare(sys.argv[1],r)
