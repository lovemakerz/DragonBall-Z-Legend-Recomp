exec(open('diff.py').read().split('def compare')[0])
from collections import Counter
cnt=Counter()
for p in sorted(Path('team/team').glob("1????-*.rgba")):
 a,b=load(p),load(Path('seam/seam',p.name))
 delta=ImageChops.difference(a,b)
 box=delta.getbbox()
 if box:
  n=int(p.stem.split('-')[0])-10000
  print(n,box,sum(1 for x in delta.crop(box).get_flattened_data() if any(x)))
  cnt["changed"]+=1
 else:cnt["same"]+=1
print(cnt)
