import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
sys.path.insert(0, HERE)
import numpy as np, sys, os
from PIL import Image

from spr import native, full
exec(open(os.path.join(HERE, 'personajes.py')).read())
OUT=os.path.join(REPO, "src/Game/art")
for d in ["tiles","sprites","fx","ui"]: os.makedirs(f"{OUT}/{d}",exist_ok=True)
def hx(h): h=h.lstrip('#'); return np.array([int(h[i:i+2],16) for i in (0,2,4)],np.uint8)
B=np.array([[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]])/16
rng=np.random.default_rng(3)
def noise(seed,scale=4,n=16):
    r=np.random.default_rng(seed); g=r.random((n//scale+2,n//scale+2))
    ys=np.arange(n)/scale; xs=np.arange(n)/scale; y0=ys.astype(int); x0=xs.astype(int)
    fy=(ys-y0)[:,None]; fx=(xs-x0)[None,:]
    a=g[y0][:,x0]; b=g[y0][:,x0+1]; c=g[y0+1][:,x0]; d=g[y0+1][:,x0+1]
    return a*(1-fx)*(1-fy)+b*fx*(1-fy)+c*(1-fx)*fy+d*fx*fy
def rgba(): return np.zeros((16,16,4),np.uint8)
def paint(t,mask,c): t[mask,:3]=hx(c); t[mask,3]=255
YY,XX=np.mgrid[0:16,0:16]; BT=B[YY%4,XX%4]
def ground(seed,cols,th=(0.45,0.7)):
    t=rgba(); n=noise(seed)+0.25*noise(seed+50,2)
    paint(t,np.ones((16,16),bool),cols[0]); paint(t,n>th[0],cols[1]); paint(t,n>th[1],cols[2]); return t
G=['#3E7430','#4C8A36','#5E9E3E']
tiles=[]
tiles.append(ground(1,G))                                   #0 grass A
tiles.append(ground(2,G))                                   #1 grass B
t=ground(3,G); r=np.random.default_rng(9)
for _ in range(5):
    x,y=r.integers(1,15,2); c=['#F4D35E','#F2A0C0','#FFFFFF','#B6A0F0'][r.integers(0,4)]; t[y,x,:3]=hx(c); t[y+1 if y<15 else y,x,:3]=hx('#2F5E28')
tiles.append(t)                                             #2 grass flowers
t=ground(4,['#3A6E2E','#467E34','#55903C'])
rt=np.random.default_rng(44)
for _ in range(7):
    x=int(rt.integers(1,15)); y=int(rt.integers(4,16)); h=int(rt.integers(3,6))
    for k in range(h):
        xx=x+(k//2)*(1 if rt.random()<0.5 else -1)
        if 0<=xx<16 and 0<=y-k<16: t[y-k,xx,:3]=hx('#7CC04E' if k>=h-2 else '#2F5E28'); t[y-k,xx,3]=255
    if 0<=x+1<16: t[y,x+1,:3]=hx('#2F5E28')
tiles.append(t)                                             #3 tall grass
tiles.append(ground(5,['#2E5A2A','#3F7A3A','#5A9A48'],(0.4,0.65)))  #4 moss
t=ground(6,['#2A2420','#3A322C','#4E4238'],(0.45,0.7))
for _ in range(6):
    x,y=np.random.default_rng(_).integers(0,16,2); t[y,x,:3]=hx('#F86020')
tiles.append(t)                                             #5 burned moss
tiles.append(ground(7,['#8C6A3E','#A07A48','#B08A55'],(0.5,0.75)))  #6 dirt (door)
for f in range(2):
    t=ground(8,['#2A6F80','#2E7E92','#3A8FA0'],(0.5,0.75))
    for k in range(3):
        y=(3+k*5+f*2)%16; x0=(k*6+f*3)%12
        t[y,x0:x0+4,:3]=hx('#9FE0E0')
    tiles.append(t)                                         #7,8 water
t=ground(1,G); m=((XX-7.5)**2/36+(YY-9)**2/25)<=1; paint(t,m,'#5A5A52'); paint(t,m&(((XX-6)**2/16+(YY-7.5)**2/9)<=1),'#7A7A70'); paint(t,m&(((XX-5)**2+(YY-6)**2)<=2),'#A8A898')
paint(t,m&(YY>=12)&(BT>0.4),'#3A3A34'); tiles.append(t)    #9 rock
t=ground(2,G); paint(t,(XX>=6)&(XX<=9)&(YY>=9),'#4A3122'); paint(t,(XX==6)&(YY>=9),'#6B4A30')
c=((XX-7.5)**2+(YY-6)**2)<=42; paint(t,c,'#173528'); paint(t,c&(((XX-6.5)**2+(YY-5)**2)<=22),'#22473A'); paint(t,c&(((XX-5)**2+(YY-3.5)**2)<=6),'#2F6247')
tiles.append(t)                                             #10 tree (wall)
for s in (11,12):
    t=ground(s,['#0E1E18','#142A20','#1A3428'],(0.4,0.7)); tiles.append(t)   #11,12 canopy void
for lit in (False,True):
    t=ground(1,G); m=(XX>=4)&(XX<=11)&(YY>=2)&(YY<=14); paint(t,m,'#5A5A52'); paint(t,m&(XX<=5),'#7A7A70'); paint(t,(YY==14)&m,'#3A3A34')
    rune=((XX==7)|(XX==8))&(YY>=5)&(YY<=11)|((YY==8)&(XX>=6)&(XX<=9))
    paint(t,rune,'#D8FF60' if lit else '#3A3A34'); tiles.append(t)       #13,14 rune
for opn in (False,True):
    t=ground(2,G); paint(t,(XX>=3)&(XX<=12)&(YY>=6)&(YY<=13),'#6A4228'); paint(t,(XX>=3)&(XX<=12)&(YY==6),'#8A5A36')
    paint(t,(XX>=3)&(XX<=12)&(YY==9),'#C8A048'); paint(t,(XX>=7)&(XX<=8)&(YY>=8)&(YY<=10),'#F8D878')
    if opn: paint(t,(XX>=3)&(XX<=12)&(YY>=3)&(YY<=6),'#4A2E18'); paint(t,(XX>=5)&(XX<=10)&(YY>=7)&(YY<=8),'#FFE070')
    tiles.append(t)                                         #15,16 chest
t=rgba(); 
for x in range(0,16,3): paint(t,(abs(XX-x-YY*0.3%3)<1.2)&(YY>=1),'#4A3122')
paint(t,((XX+YY)%5==0)&(YY>2),'#2E5A2A'); paint(t,((XX*3+YY)%7==0),'#8A2A36'); tiles.append(t)  #17 bramble gate
# rims: leaves overhanging from void into floor
def rim(direction):
    t=rgba(); n=noise(40,3)
    depth=(4+3*n[0 if direction in 'ns' else slice(None), :] ) if False else None
    for i in range(16):
        d=int(3+4*noise(41,3)[i%16,(i*7)%16])
        for k in range(d):
            if direction=='n': y,x=k,i
            elif direction=='s': y,x=15-k,i
            elif direction=='w': y,x=i,k
            else: y,x=i,15-k
            c='#173528' if k<d-1 else '#22473A'
            if k==d-1 and BT[y,x]>0.5: c='#2F6247'
            t[y,x,:3]=hx(c); t[y,x,3]=255
    return t
for d in 'nswe': tiles.append(rim(d))                      #18 n,19 s,20 w,21 e
atlas=np.zeros((16,16*len(tiles),4),np.uint8)
for i,t in enumerate(tiles): atlas[:,i*16:(i+1)*16]=t
Image.fromarray(atlas,'RGBA').save(f"{OUT}/tiles/bosque_atlas.png"); print("tiles",len(tiles))
# sprites native
def save_native(grid,pal,name):
    nat,_=native(grid,pal); Image.fromarray(nat,'RGBA').save(f"{OUT}/sprites/{name}.png")
save_native(HERO1,HP1,"tilo")
names={'seta':['brotin','seta_agria','rey_moho'],'escarabajo':['escarabajo_verde','escarabajo_cornudo','escarabajo_runico']}
for fam,lst in names.items():
    for (g,p),n in zip(E[fam],lst): save_native(full(g,True),p,n)
g,p=BOSS['guardian']; save_native(full(g,True),p,"guardian")
# fx
def orb(r=3):
    s=2*r+2; t=np.zeros((s,s,4),np.uint8); y,x=np.mgrid[0:s,0:s]; d=np.sqrt((x-s/2+.5)**2+(y-s/2+.5)**2)
    t[d<=r]=[255,255,255,255]; t[(d<=r)&(d>r-1.2),:3]=200; return t
Image.fromarray(orb(3),'RGBA').save(f"{OUT}/fx/orb.png")
s=32; t=np.zeros((s,s,4),np.uint8); y,x=np.mgrid[0:s,0:s]; d=np.sqrt((x-4)**2+(y-16)**2); ang=np.arctan2(y-16,x-4)
m=(d>=18)&(d<=25)&(np.abs(ang)<1.1); t[m]=[255,255,255,255]; t[m&(d>=23),:3]=200
Image.fromarray(t,'RGBA').save(f"{OUT}/fx/slash.png")
t=np.zeros((16,16,4),np.uint8)
for i,(x0,h) in enumerate([(3,9),(7,13),(11,8)]):
    for k in range(h):
        w=max(0,2-k//4)
        t[15-k,x0-w:x0+w+1]=hx('#4A3122').tolist()+[255]
    t[15-h+1,x0]=hx('#7A5634').tolist()+[255]
Image.fromarray(t,'RGBA').save(f"{OUT}/fx/roots.png")
s=128; y,x=np.mgrid[0:s,0:s]; d=np.sqrt((x-63.5)**2+(y-63.5)**2)/64; a=np.clip(1-d,0,1)**1.6
t=np.zeros((s,s,4),np.uint8); t[...,:3]=255; t[...,3]=(a*255).astype(np.uint8)
Image.fromarray(t,'RGBA').save(f"{OUT}/fx/light.png")
s=8; t=np.zeros((s,s,4),np.uint8); y,x=np.mgrid[0:s,0:s]; d=np.sqrt((x-3.5)**2+(y-3.5)**2)
t[...,:3]=255; t[...,3]=(np.clip(1-d/4,0,1)*255).astype(np.uint8); Image.fromarray(t,'RGBA').save(f"{OUT}/fx/soft.png")
# hearts
H=[".oo.oo.","ohhohho","ohhhhho",".ohhho.","..oho..","...o..."]
for name,fill in [("heart_full","full"),("heart_half","half"),("heart_empty","empty")]:
    t=np.zeros((6,7,4),np.uint8)
    for yy,row in enumerate(H):
        for xx,ch in enumerate(row):
            if ch=='o': t[yy,xx]=[20,10,16,255]
            elif ch=='h':
                red=fill=="full" or (fill=="half" and xx<=3)
                t[yy,xx]=[216,40,52,255] if red else [70,60,80,255]
    Image.fromarray(t,'RGBA').save(f"{OUT}/ui/{name}.png")
print(sorted(os.listdir(f"{OUT}/sprites")))
