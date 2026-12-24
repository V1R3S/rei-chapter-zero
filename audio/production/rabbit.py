"""Builds all rabbit sounds. Run with Blender's python: python.exe -I build.py"""
import sys; sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools')
from dsp import *
D=ROOT+'/audio-production/rabbit'; OUT=D+'/out'; MAN=[]
_c={}
def wav(f):
    """Our own mono 16 bit file, exact level (dsp.load turns a MONO file down by 3 dB when it makes two channels of it)."""
    w=wave.open(f); a=np.frombuffer(w.readframes(w.getnframes()),'<i2').astype(np.float32)/32767; w.close(); return a
def src(i,ch=None):
    if (i,ch) not in _c:
        a=load(i); _c[(i,ch)]=a.mean(1) if ch is None else a[:,ch].copy()
    return _c[(i,ch)]
def stft(a,n=1024,h=256):
    w=np.sqrt(np.hanning(n+1)[:n]); a=np.pad(a,(n,2*n)); k=(len(a)-n)//h
    return np.stack([np.fft.rfft(a[i*h:i*h+n]*w) for i in range(k)]),w
def denoise(a,noise,floor=-16,over=1.6):
    """Gentle spectral gate: gain from a time and frequency smoothed level against a measured quiet stretch."""
    n,h=1024,256; N,w=stft(noise); pn=(np.abs(N[4:-8])**2).mean(0); X,w=stft(a); P=np.abs(X)**2
    k=np.hanning(9)[1:-1]; k/=k.sum()
    P=np.apply_along_axis(lambda v:np.convolve(v,k,'same'),1,P); P=np.apply_along_axis(lambda v:np.convolve(v,k,'same'),0,P)
    g=np.maximum(np.sqrt(np.maximum(1-over*pn/(P+1e-20),0)),10**(floor/20)); X=X*g
    o=np.zeros(len(X)*h+n)
    for i in range(len(X)): o[i*h:i*h+n]+=np.fft.irfft(X[i],n)*w
    return (o[n:n+len(a)]/2).astype(np.float32)
def onset(a,below=30,pre=0.0015,fo=0.02,length=None):
    """Start just before the sound first comes within `below` dB of its peak."""
    p=np.abs(a); i=int(np.argmax(p>p.max()*10**(-below/20))); a=a[max(0,i-int(pre*SR)):]
    if length: a=a[:int(length*SR)]
    return fade(a,0.001,fo)
def shape(a,pts):
    """Volume curve [(seconds, dB)...]"""
    t=np.arange(len(a))/SR; return (a*10**(np.interp(t,[p[0] for p in pts],[p[1] for p in pts])/20)).astype(np.float32)
def soft(a,drive):
    """Rounds the first spike a little so that the body carries the level."""
    return (np.tanh(a/np.abs(a).max()*drive)).astype(np.float32)
def out(name,cue,a,sources,trigger,treatment,concerns,target,pk=-3.0,isloop=False,spatial='player'):
    f=f'{OUT}/{name}.wav'
    if isloop:
        # periodic high pass has already happened; find the level: -20 LUFS-S or true peak under -3.2
        g=0
        for _ in range(3):
            save(f,gain(to_peak(a,-6),g)); l=loud_loop(f); g+=min(-20-l['S'],-3.3-l['TP'])
        save(f,gain(to_peak(a,-6),g))
    else:
        a=to_peak(a,pk); save(f,a)
        tp=loud(f)['TP']
        if tp>-1.1: a=gain(a,-1.2-tp); save(f,a)
    b=wav(f); l=loud_loop(f) if isloop else loud(f); fr=frames(b,10); act=fr[fr>fr.max()-20]
    lev=l['S'] if isloop else peak(b)
    MAN.append(dict(cue='rabbit.'+cue,file=name+'.wav',sources=sources,kind='loop' if isloop else 'oneshot',channels=1,seconds=round(len(b)/SR,3),
        peak_dbfs=round(peak(b),1),lufs_s=l['S'] if isloop else None,true_peak=l['TP'],rms_active=round(float(10*np.log10(np.mean(10**(act/10)))),1),
        runtime_gain_db=round(min(0,target-lev),1),loop=isloop,spatial=spatial,max_distance_m=None,trigger=trigger,treatment=treatment,concerns=concerns))
def loud_loop(f):
    """Loudness of a loop as it is played: three times in a row."""
    a=wav(f); p=D+'/work/_loop.wav'; save(p,np.tile(a,3),24); return loud(p)

# ---------- steps: one paw, three traces ----------
TAKES=[0.02,0.475,0.945,1.43,1.905,2.355,2.80,3.30]
def paw(k,rate):
    a=cut(src(702399),TAKES[k],TAKES[k]+0.24)
    a=eq(speed(a,rate),[(60,-40),(110,-14),(180,-5),(300,2),(600,9),(1500,11),(3500,8),(6000,0),(10000,-14),(16000,-30)])
    return to_peak(soft(onset(a,24),1.6),0)
RATE=[1.62,1.5,1.7,1.56,1.66]; PK=[-3,-3.8,-3.3,-4.4,-3.6]
# stone: bright and short
for v,k in enumerate([0,2,4,5,7]):
    t0=[0.12,1.19,2.33,3.56,4.92][v]           # well after the shoe strike: only grit
    g=eq(cut(src(813622),t0,t0+0.1),[(1200,-50),(2200,0),(7000,0),(10000,-15)])
    g=to_peak(fade(g,0.003,0.06),0)
    p=eq(paw(k,RATE[v]*1.12),[(120,-24),(200,-11),(350,-5),(600,-1),(1500,4),(3500,6),(6000,0),(10000,-10)])
    a=mix((to_peak(soft(p,1.3),0),0,0),(g,0.003,-13))[:int(.085*SR)]
    out(f'step_stone-{v+1}',f'step.stone.{v+1:02d}',onset(shape(fade(a,0,.015),[(0,0),(.012,0),(.035,-4),(.085,-38)]),24),[702399,813622],'one step on stone or road','Padded paw take, fast and short, body thinned, soft top lifted; grit from the tail of a stone step 13 dB under it; the shoe strike is not used','',-28,PK[v])
# earth: dull, slow start, crumbs after the paw
for v,k in enumerate([1,2,3,4,6]):
    t0=[0.32,0.93,1.70,2.42,3.17][v]
    g=eq(cut(src(813621),t0,t0+0.11),[(300,-50),(700,-6),(1100,0),(2500,-2),(4500,-14),(9000,-40)])
    g=to_peak(fade(g,0.015,0.05),0)
    p=eq(paw(k,RATE[v]*0.85),[(110,-20),(160,0),(260,0),(400,-9),(700,-22),(1500,-36),(4000,-50)])
    a=mix((to_peak(fade(p,.005,.02),0),0,0),(g,0.012,-15))[:int(.125*SR)]
    out(f'step_earth-{v+1}',f'step.earth.{v+1:02d}',onset(shape(fade(a,0,.025),[(0,0),(.015,1),(.035,5),(.07,3),(.125,-34)]),24),[702399,813621],'one step on soil or grass','Same paw, slower and dull with a rounded start; crumbs of a dirt scuff 15 dB under it, a moment later','',-28,PK[v])
# wood: knock and a short hollow note
for v,k in enumerate([0,3,5,6,7]):
    p=eq(paw(k,RATE[v]),[(120,-24),(200,-8),(320,0),(700,3),(1500,4),(3000,0),(6000,-12)]); t=np.arange(int(.1*SR))/SR; r=1+0.02*(v-2)
    ir=sum(q*np.sin(2*np.pi*f*r*t)*np.exp(-t/d) for f,q,d in((330,1,.013),(480,.9,.011),(1050,.45,.006)))
    n=len(p)+len(ir); h=np.fft.irfft(np.fft.rfft(p,n)*np.fft.rfft(ir,n),n).astype(np.float32)
    h=eq(h,[(120,-30),(240,-6),(320,0)])
    a=mix((to_peak(p,0),0,0),(to_peak(h,0),0,-3))[:int(.12*SR)]
    out(f'step_wood-{v+1}',f'step.wood.{v+1:02d}',onset(shape(fade(a,0,.02),[(0,0),(.05,0),(.12,-26)]),24),[702399],'one step on planks, roofs or wagons','Same paw, already recorded on wood; a knock plus three very short wooden resonances computed from the paw itself (330, 480, 1050 Hz) make it hollow','The hollow part is calculated, not recorded',-28,PK[v])

# ---------- cloth and breath material ----------
CN=cut(src(481075),8.7,9.8)
def cotton(t0,t1,r=1.0):
    a=eq(denoise(cut(src(481075),t0-.05,t1+.05),CN,-14),[(150,-50),(300,-6),(500,2),(1500,2),(3500,-3),(7000,-11),(11000,-24),(16000,-40)])[int(.05*SR):]
    return speed(a[:int((t1-t0)*SR)],r)
def breath_cloth_woman(t0,t1,r):
    n=np.concatenate([cut(src(554735),2.0,2.6),cut(src(554735),4.95,5.3)])
    a=denoise(cut(src(554735),t0-.1,t1+.1),n,-20,2.0)
    a=eq(a,[(180,-60),(320,-10),(600,0),(2150,0),(2300,-14),(2550,-14),(2700,-2),(4000,-2),(7000,-14),(11000,-34)])
    return speed(a[int(.1*SR):int((.1+t1-t0)*SR)],r)
EX=cut(src(336532),3.1,4.0)
def exhale(t0,t1,r=1.0):
    a=denoise(cut(src(336532),t0-.1,t1+.1),EX,-18,1.8)
    return speed(eq(a,[(200,-60),(400,-6),(700,0),(3000,-2),(6000,-12),(12000,-30)])[int(.1*SR):int((.1+t1-t0)*SR)],r)
for v,(t0,ex) in enumerate([(3.36,6.38),(7.28,2.0),(2.12,None)]):
    c=to_peak(soft(shape(cotton(t0,t0+.27,1.1),[(0,-14),(.05,-3),(.10,0),(.15,-6),(.25,-40)]),1.8),0)
    parts=[(c,0,0)]
    if ex: parts.append((to_peak(shape(exhale(ex,ex+.3,1.5),[(0,-20),(.05,0),(.09,-3),(.2,-40)]),0),.06,-7))
    out(f'jump-{v+1}',f'jump.{v+1:02d}',onset(mix(*parts),32,fo=.03),[481075]+([336532] if ex else []),'feet leave the ground'+('' if ex else ' (repeated jumps)'),'Short pull of cotton'+(' and a tiny breath out, faster, 7 dB under it' if ex else ', no breath'),'Quiet recording, raised a lot; room hiss measured and lowered',-24,-3)
for v,(t,k,r) in enumerate([(5.94,6,1.25),(4.71,1,1.3),(3.73,4,1.2)]):
    a=cut(src(593948),t-.02,t+.42); a=eq(speed(a,r),[(50,-40),(80,-14),(140,-3),(250,2),(700,5),(1500,3),(3000,-4),(8000,-24)])
    a=to_peak(soft(onset(a,24),1.8),0); a=mix((a,0,0),(to_peak(cotton(3.38,3.6),0),.012,-17),(eq(paw(k,1.5),[(1500,0),(5000,-12)]),0,-13))
    a=a[:int(.32*SR)]
    out(f'land-{v+1}',f'land.{v+1:02d}',shape(fade(a,.0015,.05),[(0,0),(.02,1),(.05,9),(.12,8),(.32,-20)]),[593948,702399,481075],'belly touches the ground, volume by fall height','Lightest cushion hits, slightly faster, deep part cut, middle lifted for laptop speakers; paw and cotton far below','',-21,-3)

# ---------- ears ----------
um=eq(cut(src(676091),2.105,2.252),[(110,-50),(220,-6),(400,0),(2500,0),(6000,-8),(12000,-26)])
um=to_peak(fade(um,.006,.012),0)
fl=eq(cut(src(701647),9.955,10.125),[(110,-50),(220,-4),(400,0),(2500,0),(6000,-8),(12000,-26)])
fl=to_peak(shape(fade(fl,.004,.05),[(0,0),(.17,-12)]),0)
ta=to_peak(shape(cotton(3.36,3.62),[(0,-6),(.05,0),(.25,-30)]),0)
a=mix((um,0,-3),(speed(fl,1.12),.085,0),(ta,.13,-11))
out('ears_open','ears.open',onset(soft(a,1.4),30,fo=.05,length=.36),[676091,701647,481075],'glide starts, once per opening','Umbrella cloth spreading (cut 8 ms before the loud latch), then a cloth flap as second snap, tail of cotton','The flap was added because the umbrella alone has only 0.15 s of clean cloth',-22,-3)

# ---------- air ----------
def swell(a,d,c=1,ph=0): return (a*10**(d*np.sin(2*np.pi*c*np.arange(len(a))/len(a)+ph)/20)).astype(np.float32)
w=eq(cut(src(528944,0),1.8,9.35),[(120,-70),(220,-14),(330,-2),(600,0),(1000,-3),(2200,-5),(4000,-3),(7000,-13),(10000,-26),(15000,-50)])
w=w[int(.05*SR):]; g=loop(w,len(w)/SR-6.0)
# mono rule (ERRATA 4): heard level = file + gain + 3. Glide is heard at -33, warm air at -35.
out('glide','glide',swell(swell(g,1.0),.6,2,1.3),[528944],'while gliding; volume and pitch follow speed','One channel only (the two cancel each other), handling bumps under 220 Hz cut, middle lowered for the warnings, top rounded, long crossfade, slow swell of 1 dB','Recording is very quiet; part of the top is hiss of the recorder',-36,isloop=True)
def smear(a,sec,n=16384,seed=3):
    """Keeps the colour of a sound and dissolves its events (random phases, long windows)."""
    r=np.random.default_rng(seed); h=n//4; w=np.hanning(n); k=int(sec*SR/h)+5; o=np.zeros(k*h+n)
    for i in range(k):
        s=int((len(a)-n)*((i*.31)%1)); P=np.abs(np.fft.rfft(a[s:s+n]*w)); o[i*h:i*h+n]+=np.fft.irfft(P*np.exp(2j*np.pi*r.random(len(P))),n)*w
    return o[n:n+int(sec*SR)].astype(np.float32)
e=np.concatenate([cut(src(336532),t,t+.8) for t in (2.0,6.45,11.45,20.75)])
e=eq(speed(e,.62),[(90,-60),(150,-12),(230,0),(500,0),(900,-8),(1800,-22),(4000,-45)])
b=loop(smear(e,5.0),1.0); g2=eq(np.tile(g,2)[:len(b)+SR],[(300,-20),(600,0),(1200,-6),(4000,-24)]); g2=loop(g2,1.0)
b=mix((gain(b,-20-rms(b)),0,0),(gain(g2,-20-rms(g2)),0,-11))
out('warm_air','warm_air',swell(b,1.3),[336532,528944],'inside a column of warm air, under the glide','Four breaths out, lower, rounded and dissolved until nothing human is left; a little of the glide wind; one slow swell','',-38,isloop=True)

# ---------- breaths ----------
for v,(t0,t1,r,kind) in enumerate([(2.62,3.30,1.12,'in'),(6.42,7.45,1.2,'out'),(5.36,6.04,1.16,'in'),(8.78,9.85,1.16,'out'),(13.33,14.12,1.2,'in')]):
    a=breath_cloth_woman(t0,t1,r); n=len(a)/SR
    a=onset(soft(fade(a,.09 if kind=='in' else .05,.2 if kind=='in' else .4),1.3),34,fo=.03)
    out(f'breath-{v+1}',f'breath.{v+1:02d}',a,[554735],f'cave, single breath {kind}; irregular gaps, faster when the follower is near',f'One breath {kind}, room noise measured and lowered, deep rumble cut, a little faster so it is small','Quiet recording: only about 16 dB between breath and room before cleaning',-28,[-3,-4,-3.5,-4.5,-3][v])

# ---------- thrown back ----------
a=eq(cut(src(701647),9.95,10.33),[(100,-50),(200,-3),(400,0),(2500,-1),(6000,-10),(12000,-28)])
a=shape(a,[(0,0),(.12,-3),(.38,-15)])[::-1].copy(); a=to_peak(fade(a,.03,.02),0)
s=cut(src(593948),5.92,6.2); s=to_peak(fade(eq(speed(s,1.2),[(60,-40),(150,-3),(300,0),(900,-6),(3000,-24)]),.004,.1),0)
out('thrown_back','thrown_back',onset(mix((a,0,0),(onset(s,24),.362,-7)),38,fo=.06,length=.52),[701647,593948],'put back after a catch or a fall','One cloth flap backwards, edge faded, ends in a soft cushion stop','Slow start on purpose',-22,-3)

json.dump(MAN,open(D+'/manifest.json','w',encoding='utf8'),indent=1,ensure_ascii=False)
if os.path.exists(D+'/work/_loop.wav'): os.remove(D+'/work/_loop.wav')
for m in MAN: print(m['file'],m['seconds'],m['peak_dbfs'],m['true_peak'],m['lufs_s'],m['rms_active'],m['runtime_gain_db'])
