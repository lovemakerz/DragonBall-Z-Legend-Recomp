exec(open('diff.py').read().split('def compare')[0])
from PIL import ImageDraw, ImageFont
a=Image.new("RGB",(1110,630),'#101824')
d=ImageDraw.Draw(a)
def label(x,y,t,size=21,color="#f7fafb"):
 d.text((x,y),t,font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',size),fill=color)
label(25,15,"Décors   /   Même scène, trois rendus",26)
for i,(folder,name) in enumerate([('team43','V180   4:3'),('team','V180   16:9'),('seam','Test parois   16:9')]):
 x=25+i*360
 label(x,69,name,20,'#72e5c4')
 for n,box,y,scale in [(32,(390,548,475,613),106,4),(692,(486,240,826,380),423,1)]:
  im=load(next(Path(folder,folder).glob(str(n+10000)+'-*.rgba'))).crop(box)
  a.paste(im.resize((im.width*scale,im.height*scale),0),(x,y))
label(25,375,"Image 32   ·   Fente verticale au milieu de la paroi, agrandissement ×4",17)
label(25,577,"Image 692   ·   Rocher au loin, échelle réelle",17)
a.save("Comparaison.png")
