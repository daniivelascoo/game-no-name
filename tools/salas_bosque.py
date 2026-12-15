import math, random, os
import os
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "src/Game/content/worlds/bosque/rooms")
os.makedirs(OUT,exist_ok=True)
class R:
    def __init__(s,W,H,seed): s.W,s.H=W,H; s.g=[[' ']*W for _ in range(H)]; s.r=random.Random(seed)
    def fill(s,fn,ch='.'):
        for y in range(s.H):
            for x in range(s.W):
                if fn(x+.5,y+.5): s.g[y][x]=ch
    def isf(s,x,y): return 0<=x<s.W and 0<=y<s.H and s.g[y][x] in '.,m'
    def door(s,d,c):
        # carve 2-wide corridor from edge until floor reached, then mark edge door
        if d in 'NS':
            ys=range(0,s.H) if d=='N' else range(s.H-1,-1,-1)
            for y in ys:
                if s.isf(c,y) and s.isf(c+1,y) and y!=(0 if d=='N' else s.H-1): break
                s.g[y][c]='.'; s.g[y][c+1]='.'
            e=0 if d=='N' else s.H-1; ch='^' if d=='N' else 'v'
            s.g[e][c]=ch; s.g[e][c+1]=ch
        else:
            xs=range(0,s.W) if d=='W' else range(s.W-1,-1,-1)
            for x in xs:
                if s.isf(x,c) and s.isf(x,c+1) and x!=(0 if d=='W' else s.W-1): break
                s.g[c][x]='.'; s.g[c+1][x]='.'
            e=0 if d=='W' else s.W-1; ch='<' if d=='W' else '>'
            s.g[c][e]=ch; s.g[c+1][e]=ch
    def patches(s,ch,n,rad):
        for _ in range(n):
            cx,cy=s.r.uniform(0,s.W),s.r.uniform(0,s.H); rr=s.r.uniform(*rad)
            for y in range(s.H):
                for x in range(s.W):
                    if s.g[y][x]=='.' and (x-cx)**2+(y-cy)**2<rr*rr and s.r.random()<0.85: s.g[y][x]=ch
    def near_door(s,x,y,dist=4):
        for yy in range(max(0,y-dist),min(s.H,y+dist+1)):
            for xx in range(max(0,x-dist),min(s.W,x+dist+1)):
                if s.g[yy][xx] in '^v<>': return True
        return False
    def place(s,ch,fx,fy,blocking=False):
        tx,ty=int(fx*s.W),int(fy*s.H); best=None
        for y in range(s.H):
            for x in range(s.W):
                if s.g[y][x] in '.,' and not s.near_door(x,y,3):
                    d=(x-tx)**2+(y-ty)**2
                    if best is None or d<best[0]: best=(d,x,y)
        _,x,y=best; s.g[y][x]=ch
    def rocks(s,n):
        k=0; tries=0
        while k<n and tries<500:
            tries+=1; x,y=s.r.randrange(s.W),s.r.randrange(s.H)
            if s.g[y][x]=='.' and not s.near_door(x,y,4) and all(s.isf(x+dx,y+dy) for dx in(-1,0,1) for dy in(-1,0,1)):
                s.g[y][x]='o'; k+=1
    def save(s,id,name,typ):
        txt=f"id: {id}\nname: {name}\ntype: {typ}\n---\n"+"\n".join("".join(r).rstrip() for r in s.g)+"\n"
        open(f"{OUT}/{id}.room","w").write(txt)

ell=lambda cx,cy,a,b:(lambda x,y:((x-cx)/a)**2+((y-cy)/b)**2<=1)
box=lambda x0,y0,x1,y1:(lambda x,y:x0<=x<x1 and y0<=y<y1)
U=lambda *fs:(lambda x,y:any(f(x,y) for f in fs))

# 1 inicio
r=R(30,18,1); r.fill(ell(15,9,12.5,7.2)); r.patches(',',4,(1.5,3)); 
for d,c in [('N',14),('S',14),('W',8),('E',8)]: r.door(d,c)
r.place('p',.5,.5); r.rocks(2); r.save("inicio_claro","Claro del farol","start")
# 2 cruce
r=R(34,22,2); r.fill(U(box(1,7,33,15),box(13,1,21,21),ell(17,11,7,6))); r.patches(',',5,(1.5,3))
for d,c in [('N',16),('S',16),('W',10),('E',10)]: r.door(d,c)
for f in [(.2,.45),(.8,.5),(.5,.15),(.5,.85)]: r.place('e',*f)
r.rocks(3); r.save("cruce","Cruce de senderos","combat")
# 3 ele
r=R(32,22,3); r.fill(U(box(2,1,12,21),box(2,12,31,21))); r.patches(',',5,(1.5,3))
for d,c in [('N',6),('S',6),('W',15),('E',15)]: r.door(d,c)
for f in [(.2,.25),(.55,.75),(.85,.7)]: r.place('e',*f)
r.rocks(3); r.save("ele","Recodo de los helechos","combat")
# 4 estanque
r=R(34,22,4); r.fill(ell(17,11,15.5,9.8)); r.fill(ell(17,10,7,4.2),'w'); r.patches(',',4,(1.5,2.5))
for d,c in [('N',16),('S',16),('W',10),('E',10)]: r.door(d,c)
for f in [(.15,.5),(.85,.5),(.5,.85)]: r.place('e',*f)
r.save("estanque","Estanque de los nenúfares","combat")
# 5 pasillo codo
r=R(36,18,5); r.fill(U(box(0,2,21,7),box(16,2,21,16),box(16,11,36,16),ell(18,9,4.5,4)))
r.patches(',',3,(1,2))
r.door('W',3); r.door('E',12); r.door('N',17)
for f in [(.3,.25),(.52,.55),(.8,.75)]: r.place('e',*f)
r.save("codo","Sendero del codo","combat")
# 6 claro rocas
r=R(32,20,6); r.fill(U(ell(10,9,8,6.5),ell(21,11,9,7),ell(16,6,6,4.5))); r.patches(',',4,(1.5,3))
for d,c in [('N',15),('S',15),('W',9),('E',10)]: r.door(d,c)
for f in [(.25,.4),(.7,.6),(.5,.3),(.6,.8)]: r.place('e',*f)
r.rocks(7); r.save("claro_rocas","Pedregal musgoso","combat")
# 7 diamante
r=R(30,22,7); r.fill(lambda x,y:abs(x-15)/14+abs(y-11)/10.5<=1); r.patches(',',3,(1.5,2.5))
for d,c in [('N',14),('S',14),('W',10),('E',10)]: r.door(d,c)
for f in [(.3,.5),(.7,.5),(.5,.3)]: r.place('e',*f)
r.rocks(2); r.save("diamante","Claro del rombo","combat")
# 8 anillo
r=R(34,24,8); r.fill(ell(17,12,16,11)); r.fill(ell(17,12,6.5,4.5),'#'); r.patches(',',4,(1.5,3))
for d,c in [('N',16),('S',16),('W',11),('E',11)]: r.door(d,c)
for f in [(.15,.3),(.85,.3),(.15,.75),(.85,.75)]: r.place('e',*f)
r.save("anillo","Corro del roble viejo","combat")
# 9 musgo
r=R(38,24,9); r.fill(U(ell(12,12,10,9),ell(27,11,10,8.5),box(10,9,28,15))); r.patches('m',7,(2,3.5)); r.patches(',',3,(1.5,2.5))
r.door('W',11); r.door('E',10); r.door('S',19)
for f in [(.2,.4),(.45,.5),(.75,.35),(.7,.7)]: r.place('e',*f)
r.rocks(3); r.save("musgo","Hondonada del musgo","combat")
# 10 sendero estrecho
r=R(40,14,10); r.fill(lambda x,y:abs(y-(7+3*math.sin(x/6)))<2.6 or ell(20,7,4,4.5)(x,y)); r.patches(',',3,(1,2))
r.door('W',7); r.door('E',6); r.door('N',20)
for f in [(.3,.5),(.7,.5)]: r.place('e',*f)
r.save("sendero","Sendero estrecho","combat")
# 11 bifurcacion T
r=R(30,24,11); r.fill(U(box(1,2,29,10),box(11,2,19,23),ell(15,6,9,4.5))); r.patches(',',4,(1.5,2.5))
r.door('W',5); r.door('E',5); r.door('S',14); r.door('N',14)
for f in [(.15,.25),(.85,.25),(.5,.7)]: r.place('e',*f)
r.save("bifurcacion","Bifurcación de las raíces","combat")
# 12 tesoro
r=R(22,16,12); r.fill(ell(11,8,9,6.3)); r.patches(',',3,(1,2))
for d,c in [('N',10),('S',10),('W',7),('E',7)]: r.door(d,c)
r.place('c',.5,.45); r.save("tesoro","Hueco del cofre","treasure")
# 13 arena jefe
r=R(40,26,13); r.fill(ell(20,13,18.5,12)); r.patches(',',3,(1.5,2.5))
for d,c in [('N',19),('S',19),('W',12),('E',12)]: r.door(d,c)
for fx,fy in [(.25,.3),(.75,.3),(.25,.72),(.75,.72)]:
    x,y=int(fx*r.W),int(fy*r.H); r.g[y][x]='r'
r.place('b',.5,.3); r.save("arena_guardian","Claro de las Runas","boss")
print(sorted(os.listdir(OUT)))
