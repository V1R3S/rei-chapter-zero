"""Village and high grass. Makes out/*.wav, manifest.json and work/*.png. Run with Blender's python -I."""
import sys, os, json
sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools')
from dsp import *
HERE=ROOT+'/audio-production/village-grass'; OUT=HERE+'/out/'; MAN=[]
src={}
def S(i,mono=True):
    if (i,mono) not in src: src[i,mono]=load(i,mono)
    return src[i,mono]
def smooth(x,ms):
    n=int(SR*ms/1000)|1; k=np.hanning(n+2)[1:-1]; k/=k.sum(); p=np.pad(x.astype(np.float64),n,mode='reflect' if len(x)>n else 'edge')
    L=2**int(np.ceil(np.log2(len(p)+n))); return np.fft.irfft(np.fft.rfft(p,L)*np.fft.rfft(k,L),L)[n+n//2:n+n//2+len(x)]
def env(a,ms): return np.sqrt(np.maximum(smooth(np.square(to_mono(a) if a.ndim==1 else np.sqrt((a**2).mean(1))),ms),1e-13))
def mul(a,g): return (a*(g if a.ndim==1 else g[:,None])).astype(np.float32)
def level(a,ms,amount=1.0):
    """Evens out slow level changes. amount 1 = completely flat."""
    e=env(a,ms); return mul(a,(e.mean()/e)**amount)
def tame(a,fast=12,slow=500,over=1.35):
    """Pulls short events down to `over` times the surrounding level, so that a loop holds no landmark."""
    f=env(a,fast); s=np.exp(smooth(np.log(env(a,60)),slow)); g=np.minimum(1,over*s/f); return mul(a,smooth(g,8))
def denoise(a,noise,strength=1.5,floor=-24):
    """Spectral gate for mono short sounds. noise = a stretch of the same recording without the event."""
    N=1024; H=256; w=np.sqrt(np.hanning(N+1)[:-1]); fr=lambda x:np.fft.rfft(np.lib.stride_tricks.sliding_window_view(x,N)[::H]*w,axis=1)
    p=np.sqrt((np.abs(fr(noise))**2).mean(0)); x=np.pad(a,(N,N+H)); X=fr(x); m=np.abs(X)
    mm=np.sqrt((m**2+np.roll(m,1,1)**2+np.roll(m,-1,1)**2)/3); G=np.clip(1-(strength*p/np.maximum(mm,1e-9))**2,10**(floor/20),1)**.5
    Y=np.fft.irfft(X*G,N,axis=1)*w; o=np.zeros(len(x)); 
    for i in range(len(Y)): o[i*H:i*H+N]+=Y[i]
    return (o[N:N+len(a)]/2).astype(np.float32)
def shape(n,attack,hold,decay,power=1.0):
    """Swish envelope in seconds: rounded rise, short body, smooth fall to exact zero."""
    t=np.arange(n)/SR; g=np.where(t<attack,np.sin(np.clip(t/attack,0,1)*np.pi/2)**2,1.0); d=np.clip((t-attack-hold)/decay,0,1); return g*np.cos(d*np.pi/2)**(2*power)
def join(parts,x):
    o=parts[0]; n=int(x*SR); w=np.sin(np.linspace(0,np.pi/2,n))[:,None]; v=w[::-1]
    for b in parts[1:]: o=np.concatenate([o[:-n],o[-n:]*v+b[:n]*w,b[n:]])
    return o.astype(np.float32)
def limit(a,ceil):
    p=smooth(np.minimum(1,10**(ceil/20)/np.maximum(np.array([1e-9]),pmax(np.abs(a) if a.ndim==1 else np.abs(a).max(1),64))),1.5); return mul(a,p)
def pmax(x,n):
    r=x.copy()
    for k in (1,2,4,8,16,32,64):
        if k>n: break
        r=np.maximum(r,np.maximum(np.roll(r,k),np.roll(r,-k)))
    return r
def put(name,cue,a,ids,target,trigger,treatment,spatial='3d',dist=None,concerns='',is_loop=False,pk=-3.0):
    p=OUT+name+'.wav'
    if is_loop:
        a=to_peak(a,-9)
        save(p,a); a=gain(a,-20-loud(p)['S'])
        a3=np.concatenate([a,a,a]); a=limit(a3,-4.0)[len(a):2*len(a)] if peak(a)>-4 else a
        save(p,a); L=loud(p); a=gain(a,min(0,-20-L['S'])); save(p,a); L=loud(p); run=target-L['S']
    else: a=to_peak(a,pk); save(p,a); L=loud(p); run=target-peak(a)
    f=frames(a,10); act=f[f>f.max()-30]
    MAN.append(dict(cue=cue,file=name+'.wav',sources=ids,kind='loop' if is_loop else 'oneshot',channels=a.ndim,seconds=round(len(a)/SR,3),peak_dbfs=round(peak(a),1),lufs_s=round(L['S'],1) if is_loop else None,true_peak=L['TP'],rms_active=round(float(10*np.log10(np.mean(10**(act/10)))),1),runtime_gain_db=round(min(0,run),1),loop=is_loop,spatial=spatial,max_distance_m=dist,trigger=trigger,treatment=treatment,concerns=concerns))

# --- air loops
w=eq(S(688899,False),[(150,-60),(300,-6),(450,0),(1200,0),(2500,-5),(5000,-20),(9000,-50)])
a=join([level(cut(w,7,25),900,.85),level(cut(w,36.5,52.5),900,.85)],3)
put('village_air','village.air',loop(tame(a),3),[688899],-35,'in the village','two calm stretches (7-25 s, 36.5-52.5 s) joined; level ridden; below 300 Hz and above 3 kHz cut: thin, sheltered, far',spatial='2d',is_loop=True)
g=eq(S(845415,False),[(500,-60),(1000,-12),(1800,3),(4000,2),(5500,-4),(7000,-11),(9000,-16),(12000,-26),(16000,-45)])
hi=eq(g,[(3000,-60),(5000,0)]); lo=g-hi; g=level(lo,700,.7)+level(hi,700,.85)
s1=level(cut(g,2,10.8),700,.8); s2=level(cut(g,12,19.6),700,.8); s3=level(cut(g,29.6,38.2),700,.8)
k=min(rms(s1),rms(s2),rms(s3)); s1,s2,s3=[gain(s,k-rms(s)) for s in(s1,s2,s3)]
a=join([s1,s2,s3,s2[::-1,::-1]],1.95); n=int(2.2*SR); a=loop(tame(a,over=1.3),2.2); a=level(np.concatenate([a,a,a]),700,.6)[len(a):2*len(a)]
swell=10**((1.5*np.cos(2*np.pi*2*np.arange(len(a))/len(a))+1.0*np.cos(2*np.pi*3*np.arange(len(a))/len(a)+1))/20)
put('grass_air','grass.air',mul(a,swell),[845415],-34,'in the high grass','wind rumble below 1 kHz and the sharp 6-10 kHz band cut; levels ridden in two bands; three quiet stretches, one also backwards with sides swapped; slow swells of +-2.5 dB',spatial='2d',is_loop=True,concerns='the 8 kHz band of the recording may hold insects; must not read as rain')

# --- waterfall, mill
a=eq(cut(S(348824),4,15.5),[(90,-60),(180,-6),(300,0),(1500,0),(3500,-6),(7000,-30)])
put('waterfall_far','village.waterfall',loop(tame(level(a,900,.8)),1.5),[348824],-36,'at the ravine; also useful in the gorge','even stretch, low end and top cut',dist=45,is_loop=True)
a=speed(eq(cut(S(345846),14.95,23.25),[(60,-60),(110,-9),(220,-3),(400,5),(700,9),(1300,10),(2200,0),(4000,-26)]),.85)
put('mill_inside','grass.mill.inside',loop(tame(level(a,700,.6),over=1.2),len(a)/SR-8),[345846],-36,'inside the mill','slowed to 85 %; clicks tamed; dull above 2 kHz, 400-1200 Hz lifted so small speakers carry it',dist=12,is_loop=True,concerns='wheels have a natural uneven pulse; listen that no thump marks the 8 s repeat')

# --- shutter: the real wooden one
def first(a,db_=-20):
    """Starts 1 ms before the sound reaches db_ under its peak."""
    i=int(np.argmax(np.abs(a)>np.abs(a).max()*10**(db_/20))); return a[max(0,i-44):]
def end(a,sec,tail): return fade(a[:int(sec*SR)],.001,tail)
T='rarely, after a gust; not in a rhythm'; CO='same strike in all three variants (the recording has two; "caught" uses the other one)'
def wood(ch,r,low,top,ln):
    """The clunk at 10.26 s of the real shutter. Starts on the strike, so the slide before it is gone."""
    q=first(eq(cut(S(444793,False)[:,ch],10.225,10.62),[(low*.55,-60),(low,0),(900,0),(top,-6),(top*2.2,-24),(12000,-50)]),-14)
    q=speed(q,r)[:int(ln*SR)]; return mul(to_peak(q,-3),shape(len(q),.0008,.05,ln-.051,1.3))
put('village_shutter-1','village.shutter.01',wood(0,1.18,230,2600,.26),[444793],-27,T,'real wooden shutter, clunk at 10.26 s, 18 % faster (lighter), below 230 Hz cut, starts on the strike',dist=20,concerns=CO)
put('village_shutter-2','village.shutter.02',mix((wood(1,1.32,260,2200,.22),0,0),(wood(0,1.10,240,1300,.27),.23,-8)),[444793],-27,T,'the same clunk twice: other microphone and speed, the second 0.23 s later, 8 dB weaker and duller',dist=20,concerns=CO+'; must not be a knock on a door')
put('village_shutter-3','village.shutter.03',mix((wood(0,1.45,320,1500,.12),0,-10),(wood(1,1.10,230,1900,.30),.13,0)),[444793],-27,T,'a light touch, 0.13 s later the leaf falls to',dist=20,pk=-4,concerns=CO)

# --- bell held by a hand
b=cut(S(554655),.488,3.0); t=np.arange(len(b))/SR; o=np.zeros(len(b),np.float32); c=1.15
edges=[(0,250,.10),(250,480,.085),(480,1100,.055),(1100,22050,.035)]
F=np.fft.rfftfreq(len(b)+SR,1/SR); X=np.fft.rfft(b,len(b)+SR); H=1/(1+np.exp(-(np.log2(np.maximum(F,1))[None]-np.log2([250,480,1100])[:,None])*18))
bands=[1-H[0],H[0]*(1-H[1]),H[0]*H[1]*(1-H[2]),H[0]*H[1]*H[2]]
for m,(_,_,tau) in zip(bands,edges): o+=(np.fft.irfft(X*m,len(b)+SR)[:len(b)]*np.where(t<c,1,np.exp(-np.maximum(t-c,0)/tau))).astype(np.float32)
o=eq(o,[(60,-60),(120,-3),(250,0),(1500,0),(4000,-6),(9000,-20)])
put('village_bell','village.bell',end(o,2.0,.35),[554655],-27,'once, near the tower','starts on the strike; after 1.15 s every band is damped within 0.05-0.1 s, the high ones first',dist=40,concerns='one clipped sample in the source at the strike; partials 174, 363, 947 Hz are not in D minor')

# --- cloth
cl=S(701647); fl=S(688899)
def cloth(t0,d,r,top): return tame(speed(eq(cut(cl,t0,t0+d),[(80,-60),(160,0),(1500,0),(top,-8),(top*2,-26)]),r),fast=15,slow=300,over=1.25)
a=cloth(5.25,1.0,.75,3500); put('village_washing-1','village.washing.01',mul(a,shape(len(a),.22,.35,len(a)/SR-.58)),[701647],-27,'when the cloth swings, irregular','one loose stretch, slowed to 75 %, hard flaps rounded, slow in and out',dist=14,concerns='slow attack on purpose')
a=cloth(3.8,.8,.72,3000); put('village_washing-2','village.washing.02',mul(a,shape(len(a),.15,.25,len(a)/SR-.41)),[701647],-27,'when the cloth swings, irregular','as -1, other take',dist=14,pk=-4,concerns='slow attack on purpose')
a=level(cloth(9.15,1.2,.62,1800),220,.6); n=len(a); wd=speed(eq(cut(fl,31.6,33.2),[(120,-60),(250,0),(1200,0),(4000,-18),(8000,-40)]),.8)[:n]
sw=np.sin(np.pi*np.clip(np.arange(n)/n,0,1)**.8)**2
a=to_peak(a,-6); wd=gain(wd,rms(a)-4-rms(wd)); a[:len(wd)]+=wd
put('mill_sail','grass.mill.sail',mul(a,sw),[701647,688899],-21,'once per sail that passes the lowest point; loudest at about 0.8 s','cloth slowed to 62 % plus a wind gust, one swell',dist=30,concerns='target taken between details and stands because the player times the run by it (-21); cloth only: no wooden turn in the sources outside; loudest point is in the middle, trigger early')

# --- grass: one dry swish each
hy=S(776155)
STEM=[12.2,37.6,38.5,48.3,52.8,78.3,97.1,50.0]
def swish(t,ln,r,eqp,flat=45):
    x=cut(hy,t,t+ln*r+.02); x=speed(x,r)[:int(ln*SR)]; x=eq(x,eqp); return gain(level(x,flat,.85),0)
RUN=[(97.02,.70),(98.42,.66),(98.9,.64),(63.45,.80),(99.5,.68),(100.05,.62),(67.95,.80),(97.85,.66)]
tilt=[(500,-60),(900,-6),(1300,0),(2200,2),(4500,-2),(6000,-7),(8000,-14),(11000,-26),(15000,-50)]
for i,((t0,r),st) in enumerate(zip(RUN,STEM)):
    ln=[.34,.30,.36,.32,.28,.33,.38,.31][i]; low=t0<90
    e=[(f,d+(3 if (low and f<2300 and f>800) else 0)) for f,d in tilt]
    a=swish(t0,ln,r,e); q=swish(st,ln,.62,[(700,-60),(1400,0),(5000,0),(7000,-8),(10000,-30)],120); q=gain(q,rms(a)-3-rms(q))
    n=min(len(a),len(q)); a=a[:n]+q[:n]; a=limit(a,rms(a)+10.5)
    a=mul(a,shape(n,.006,.05,ln-.057,1.1)); a=eq(a,[(400,-60),(700,0)]); a=fade(a,.002,.02)
    put(f'grass_run-{i+1}',f'grass.run.{i+1:02d}',a,[776155],-20,'one per step in the grass','one hand movement slowed to %d %% plus stem ticks of the same recording; evened out, then one envelope: 6 ms rise, smooth fall'%(r*100),spatial='player',pk=[-3,-4,-3,-3.5,-4,-3,-3.5,-4][i],concerns='must be dry stems, not paper or white noise')
for i,(t0,r) in enumerate([(98.98-.02,.5),(61.7,.62),(101.85,.6)][:3]):
    if i==2: t0=80.4
    a=swish(t0,.62,r,[(350,-60),(600,-4),(900,0),(2200,0),(3500,-6),(5500,-16),(9000,-40)],70); a=limit(a,rms(a)+10.5); a=mul(a,shape(len(a),[.09,.11,.07][i],.07,[.44,.42,.46][i],1.2))
    put(f'grass_other-{i+1}',f'grass.other.{i+1:02d}',fade(a,.002,.02),[776155],-29,'while you stand still; engine places it a few metres away','one hand movement slowed to %d %%, darker than your own swish, one slow rise and fall'%(r*100),dist=15,concerns='slow rise on purpose; target -29 is a proposal, so that it stays under your own steps')

# --- swing
rp=S(231438)
for i,(t0,d,r) in enumerate([(98.76,.62,.72),(99.96,.62,.68),(81.70,.56,.68)]):
    a=speed(denoise(cut(rp,t0,t0+d),cut(rp,99.46+.06,99.46+.18) if i<2 else cut(rp,82.44,82.56),1.2,-18),r)
    a=eq(a,[(110,-60),(200,0),(900,2),(2500,0),(4000,-8),(7000,-20),(11000,-45)]); n=len(a); a=limit(level(a,90,.4),rms(a)+12)
    a=mul(a,shape(n,.05,.25,n/SR-.31)); a=fade(a,.004,.05)
    put(f'swing-{i+1}',f'grass.swing.{i+1:02d}',a,[231438],-27,'alternate at the two ends of the swing','one rope flex, slowed to %d %%, top cut'%(r*100),dist=14,pk=[-3,-4,-3.5][i],concerns='must be hemp, not a door hinge')
# --- grass steps 6 to 8 dB above the bed: RMS from 1 to 6 kHz, first 150 ms of the step against the whole loop, both at runtime gain
def body(name):
    w=wave.open(OUT+name+'.wav'); x=np.frombuffer(w.readframes(w.getnframes()),'<i2').reshape(-1,w.getnchannels())/32768.
    return eq(x.mean(1).astype(np.float32),[(800,-60),(1000,0),(6000,0),(7000,-60)])
GM={m['file'][:-4]:m for m in MAN}; bed=rms(body('grass_air'))+GM['grass_air']['runtime_gain_db']
runs=[f'grass_run-{i}' for i in range(1,9)]; over=[rms(body(n)[:int(.15*SR)])+GM[n]['runtime_gain_db']-bed for n in runs]
drop=float(np.mean(over))-7
for n,o in zip(runs,over): GM[n]['runtime_gain_db']=round(GM[n]['runtime_gain_db']-drop,1); print(n,'gain',GM[n]['runtime_gain_db'],'over bed %.1f'%(o-drop),'listener peak %.1f'%(GM[n]['runtime_gain_db']+GM[n]['peak_dbfs']))
json.dump(MAN,open(HERE+'/manifest.json','w'),indent=1)

# --- pictures and numbers for checking
W=HERE+'/work/'; bad=0
for m in MAN:
    p=OUT+m['file']; a=load(p); x=to_mono(a) if m['channels']==2 else a[:,0]; f=frames(x,10); k=np.abs(np.fft.rfft(x))**2; hz=np.fft.rfftfreq(len(x),1/SR); cent=(k*hz).sum()/k.sum()
    s16=k[(hz>1000)&(hz<6000)].sum()/k.sum(); i=np.argmax(np.abs(x)>np.abs(x).max()*.1)
    ex=''
    if m['loop']:
        d=np.abs(np.diff(np.concatenate([x[-200:],x[:200]]))); e=frames(x,500); f50=frames(x,50); ex='seamjump/typ %.2f  500ms range %.1f  seam step %.1f  50ms max-median %.1f'%(d[199]/d.mean(),e.max()-e.min(),e[0]-e[-1],f50.max()-np.median(f50))
    else: ex='onset %dms peak@%dms last5ms %.0f env:%s'%(i/44.1,np.argmax(np.abs(x))/44.1,rms(x[-220:]),' '.join(str(int(-q)) for q in frames(x,40)))
    print(m['file'],m['seconds'],'pk',m['peak_dbfs'],'S',m['lufs_s'],'TP',m['true_peak'],'gain',m['runtime_gain_db'],'cent %d 1-6k %.0f%%'%(cent,100*s16),ex)
def pic(files,name,h=240,stop=12000,sec=None):
    a=[]; [a.extend(['-i',OUT+f+'.wav']) for f in files]
    pad=f'apad=whole_dur={sec},atrim=0:{sec},' if sec else ''
    g=';'.join(f'[{i}]{pad}aformat=channel_layouts=mono,showspectrumpic=s=700x{h}:legend=0:scale=log:start=0:stop={stop}:drange=80[v{i}]' for i in range(len(files)))
    n=len(files); lay='|'.join(('0' if i%2==0 else 'w0')+'_'+('0' if i<2 else '+'.join(['h0']*(i//2))) for i in range(n))
    subprocess.run([FF,'-v','error','-y',*a,'-filter_complex',g+';'+''.join(f'[v{i}]' for i in range(n))+f'xstack=inputs={n}:layout={lay}:fill=gray','-frames:v','1',W+name],check=True)
pic(['village_air','grass_air','waterfall_far','mill_inside'],'loops.png',300)
pic([f'grass_run-{i}' for i in range(1,9)],'run.png',200,sec=.6)
pic(['grass_other-1','grass_other-2','grass_other-3','swing-1','swing-2','swing-3'],'other.png',220,sec=1.0)
pic(['village_shutter-1','village_shutter-2','village_shutter-3','village_shutter-3'],'shutter.png',300,8000,sec=.6)
pic(['village_shutter-1','village_shutter-2','village_shutter-3','village_bell','village_washing-1','village_washing-2','mill_sail','mill_sail'],'village.png',220,8000,sec=2)
