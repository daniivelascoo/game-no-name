import numpy as np
from PIL import Image, ImageFilter
def hx(h): h=h.lstrip('#'); return tuple(int(h[i:i+2],16) for i in (0,2,4))
GLOW=set('gq')
def full(rows,mirror):
    w=max(len(r) for r in rows)
    rows=[r.ljust(w,'.') for r in rows]
    return [r+r[::-1] for r in rows] if mirror else rows
def native(grid,pal):
    """returns RGBA native array with auto outline + shading, glow mask"""
    h=len(grid); w=max(len(r) for r in grid); grid=[r.ljust(w,'.') for r in grid]
    H,W=h+2,w+2
    key=[['.']*W for _ in range(H)]
    for y,r in enumerate(grid):
        for x,c in enumerate(r): key[y+1][x+1]=c
    out=np.zeros((H,W,4),np.uint8); gm=np.zeros((H,W,3),float)
    O=hx(pal.get('O','#0B0A12'))
    def filled(y,x): return 0<=y<H and 0<=x<W and key[y][x]!='.'
    for y in range(H):
        for x in range(W):
            k=key[y][x]
            if k=='.':
                if any(filled(y+dy,x+dx) for dy,dx in((1,0),(-1,0),(0,1),(0,-1))): out[y,x]=(*O,255)
                continue
            p=pal[k]
            if isinstance(p,tuple):
                up=key[y-1][x]; dn=key[y+1][x]; rt=key[y][x+1]; lf=key[y][x-1]
                if up!=k or lf=='.' : c=p[2]
                elif dn!=k or rt=='.': c=p[0]
                else: c=p[1]
            else: c=p
            out[y,x]=(*hx(c),255)
            if k in GLOW: gm[y,x]=hx(c)
    return out,gm
def render(grid,pal,scale,bg,box=None,glow=1.0):
    nat,gm=native(grid,pal)
    h,w=nat.shape[:2]
    bw,bh=box or (w,h)
    canvas=np.zeros((bh,bw,4),np.uint8); gl=np.zeros((bh,bw,3))
    ox=(bw-w)//2; oy=bh-h
    canvas[oy:oy+h,ox:ox+w]=nat; gl[oy:oy+h,ox:ox+w]=gm
    img=Image.new('RGB',(bw*scale,bh*scale),hx(bg))
    spr=Image.fromarray(canvas,'RGBA').resize((bw*scale,bh*scale),Image.NEAREST)
    # soft ground shadow
    sh=Image.new('RGBA',img.size,(0,0,0,0)); 
    import PIL.ImageDraw as D
    d=D.Draw(sh); cx=(ox+w/2)*scale; cy=(bh-1.2)*scale
    d.ellipse([cx-w*scale*0.38,cy-scale*0.9,cx+w*scale*0.38,cy+scale*0.9],fill=(0,0,0,110))
    img=Image.alpha_composite(img.convert('RGBA'),sh)
    if glow and gm.any():
        G=Image.fromarray(np.clip(gl,0,255).astype(np.uint8)).resize(img.size,Image.NEAREST).filter(ImageFilter.GaussianBlur(scale*2.2))
        a=np.array(img).astype(float); a[...,:3]+=np.array(G).astype(float)*0.85*glow
        img=Image.fromarray(np.clip(a,0,255).astype(np.uint8))
    img=Image.alpha_composite(img,spr)
    if glow and gm.any():
        G2=Image.fromarray(np.clip(gl,0,255).astype(np.uint8)).resize(img.size,Image.NEAREST).filter(ImageFilter.GaussianBlur(scale*0.8))
        a=np.array(img).astype(float); a[...,:3]+=np.array(G2).astype(float)*0.35*glow
        img=Image.fromarray(np.clip(a,0,255).astype(np.uint8))
    return img.convert('RGB')
