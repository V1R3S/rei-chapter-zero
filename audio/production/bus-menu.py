"""Bus, ending and menu sounds. Makes out/*.wav and manifest.json from the CC0 sources. See REPORT.md."""
import sys; sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools')
from dsp import *
HERE=ROOT+'/audio-production/bus-menu/'; OUT=HERE+'out/'
IDLE_HZ,DRIVE_HZ=35.0,62.0      # firing frequency: both are values the recording itself has (0-2.6 s, 11-15.8 s)

# ---------- engine tools ----------
def wav(p):
    """True samples of a finished 16 bit file (load() reads mono files 3 dB low, see ERRATA.md)."""
    w=wave.open(p,'rb'); assert (w.getframerate(),w.getsampwidth())==(SR,2); c=w.getnchannels()
    a=np.frombuffer(w.readframes(w.getnframes()),'<i2').astype(np.float32)/32768; w.close(); return a if c==1 else a.reshape(-1,2)
def ceq(a,pts):
    """EQ on a circle: a seamless loop stays seamless."""
    if a.ndim==2: return np.stack([ceq(a[:,c],pts) for c in range(2)],1)
    f=np.maximum(np.fft.rfftfreq(len(a),1/SR),1); g=10**(np.interp(np.log10(f),np.log10([max(p[0],1) for p in pts]),[p[1] for p in pts])/20)
    return np.fft.irfft(np.fft.rfft(a)*g,len(a)).astype(np.float32)
def firing(a,lo,hi,mult=2):
    """Strongest repeat rate between lo and hi Hz, measured over `mult` strokes (more exact)."""
    b=eq(a,[(18,-60),(28,0),(700,0),(1000,-60)]); n=len(b); r=np.fft.irfft(np.abs(np.fft.rfft(b*np.hanning(n),2*n))**2)[:n]
    r=r/r[0]; ks=np.arange(int(SR/hi),int(SR/lo)); s=sum(r[np.minimum(ks*m,n-1)] for m in range(1,mult+1))/mult
    i=int(np.argmax(s)); return SR/ks[i],float(s[i])
def track(a,lo,hi,win=.45,hop=.1):
    t=np.arange(win/2,len(a)/SR-win/2+1e-6,hop); f=np.array([firing(cut(a,x-win/2,x+win/2),lo,hi)[0] for x in t])
    f=np.array([np.median(f[max(0,i-2):i+3]) for i in range(len(f))]); return t,f
def flatten(a,lo,hi,target):
    """Remove the slow drift of the revs, end at `target` Hz."""
    m=to_mono(a); t,f=track(m,lo,hi); T=np.arange(len(m))/SR; fs=np.interp(T,t,f)
    k=int(.2*SR)|1; fs=np.convolve(np.pad(fs,k//2,'edge'),np.ones(k)/k,'valid')
    tout=np.cumsum(fs/target); n=int(tout[-1]); x=np.interp(np.arange(n),tout,np.arange(len(m)))
    g=lambda c:np.interp(x,np.arange(len(m)),c).astype(np.float32)
    return g(a) if a.ndim==1 else np.stack([g(a[:,0]),g(a[:,1])],1)
def smooth_env(m,k): return np.sqrt(np.maximum(np.convolve(np.pad(m**2,k//2,'reflect'),np.hanning(k)/np.hanning(k).sum(),'valid') if k<3000 else fftenv(m**2,k),0))+1e-6
def fftenv(p,k):
    q=np.pad(p,k//2,'reflect'); w=np.hanning(k); w/=w.sum(); n=len(q)+k; return np.fft.irfft(np.fft.rfft(q,n)*np.fft.rfft(w,n),n)[k-1:len(q)]
def level(a,ms=250,amount=.8):
    """Even out slow loudness changes."""
    m=to_mono(a); e=smooth_env(m,int(ms/1000*SR)|1); g=((np.sqrt(np.mean(m**2))/e)**amount).astype(np.float32); return a*(g if a.ndim==1 else g[:,None])
def corr(lp,t):
    """Normalised similarity of t with every position of lp."""
    n=len(lp)+len(t); c=np.fft.irfft(np.fft.rfft(lp,n)*np.conj(np.fft.rfft(t,n)),n)[:len(lp)-len(t)+1]
    e=np.concatenate([[0],np.cumsum(lp.astype(np.float64)**2)]); return c/np.sqrt((e[len(t):]-e[:-len(t)])*np.sum(t**2)+1e-9)
def blend(x,y,co=None):
    """Crossfade that keeps the level for similar and for different material."""
    n=len(x); th=np.linspace(0,np.pi/2,n); u,v=np.cos(th),np.sin(th)
    if co is None: a,b=to_mono(x),to_mono(y); co=max(0.,float(np.sum(a*b)/np.sqrt(np.sum(a**2)*np.sum(b**2)+1e-12)))
    k=1/np.sqrt(1+2*co*u*v); u,v=u*k,v*k
    if x.ndim==2: u,v=u[:,None],v[:,None]
    return (x*u+y*v).astype(np.float32)
def weave(s,seconds,seed,piece=(.55,1.0),xf=.12):
    """Endless sound from a short steady one: overlapping parts, every joint placed where the strokes line up. The end runs into its own beginning."""
    rnd=np.random.default_rng(seed); lpf=lambda q:eq(q,[(1,0),(500,0),(900,-50)]); lp=lpf(to_mono(s)); X=int(xf*SR); L=int(seconds*SR); lim=len(lp)-X-1
    p0=int(.25*lim); pos=p0; o=s[:0]; tail=None; used=[p0]; joints=[]; q=[]
    while len(o)<L+int(SR/30)+X:
        n=int(rnd.uniform(*piece)*SR); n=min(n,lim-pos); p=s[pos:pos+n+X].copy()
        if tail is not None: p[:X]=blend(tail,p[:X])
        o=np.concatenate([o,p[:n]]); tail=p[n:]; joints.append(round(len(o)/SR,2))
        c=corr(lp[:lim-int(piece[0]*SR)+X],lpf(to_mono(s[pos+n:pos+n+X])))
        for u in used[-2:]+[pos+n]: c[max(0,u-int(.1*SR)):u+int(.1*SR)]=-1
        order=np.argsort(-c)[:60]; order=order[c[order]>c[order[0]]-.05]; pos=int(rnd.choice(order)); used.append(pos); q.append(float(c[pos]))
    full=lpf(to_mono(o)); a0=full[:X]; c=corr(full[L:L+int(SR/30)+X],a0); j=int(np.argmax(c)); q.append(float(c[j])); E=L+j
    r=o[:E].copy(); r[:X]=blend(o[E:E+X],o[:X]); return r,[x for x in joints if x<seconds],round(min(q),2)
def exact(a,seconds):
    """Loop to an exact number of samples (tiny change of rate), on a circle."""
    n=int(seconds*SR); x=np.arange(n)*len(a)/n; g=lambda c:np.interp(x,np.arange(len(a)+1),np.append(c,c[0])).astype(np.float32)
    return g(a) if a.ndim==1 else np.stack([g(a[:,0]),g(a[:,1])],1)
def warm(a,d=2.0):
    """Round saturation: gives the deep strokes overtones that small speakers can play."""
    r=np.sqrt(np.mean(a**2)); return (np.tanh(a/r/4*d)*r*4/d).astype(np.float32)
# One voice for the whole bus: no rumble, body 120-500, soft clatter
VOICE=[(20,-60),(32,-6),(50,-2),(90,-1),(130,3),(420,3),(700,-3),(1200,-10),(2000,-17),(3500,-24),(7000,-36),(12000,-60)]
def meter(a,looped):
    q=HERE+'work/_m.wav'; z=np.zeros((SR*4,)+a.shape[1:],np.float32); save(q,np.concatenate([a]*3 if looped else [a,z]),24); r=loud(q); os.remove(q); return r
def to_lufs(a,L): return gain(a,L-meter(gain(a,-20-rms(a)),True)['S']+(-20-rms(a)))

info={}
def bus():
    raw=load(831721); fixed=filt(raw,'adeclip'); n=min(len(raw),len(fixed)); raw=raw[:n]; fixed=fixed[:n]
    info['clipped_in_idle_part']=int((np.abs(raw[:int(2.55*SR)])>=.999).sum())
    # idle: only 0.05-2.55 s, standing still
    i,ji,ci=weave(flatten(level(cut(raw,.05,2.55).mean(1)),30,39,IDLE_HZ),4.0,3)
    idle=to_lufs(ceq(warm(exact(i,4.0)),VOICE),-20.0)
    # drive: strokes of the next gear 8.05-10.25 s (about 78 Hz slowed to 62), over the far drive-off 10.9-15.7 s (62 Hz by itself)
    c,jd,cd=weave(flatten(level(cut(fixed,8.05,10.25)),68,86,DRIVE_HZ),8.0,11,piece=(.7,1.25)); core=ceq(warm(exact(c,8.0)),VOICE)
    b,jb,cb=weave(level(cut(raw,10.9,15.7)),8.0,5,piece=(1.2,2.0),xf=.3); bed=ceq(exact(b,8.0),[(20,-60),(90,-20),(160,0),(900,0),(2500,-6),(6000,-20),(12000,-50)])
    core/=np.sqrt(np.mean(core**2)); bed/=np.sqrt(np.mean(bed**2))
    mid=core.mean(1); side=(core[:,0]-core[:,1])/2; k=np.arange(len(mid))/SR
    sway=1+.05*np.sin(2*np.pi*k*3/8)+.04*np.sin(2*np.pi*k*5/8+1)   # whole turns in 8 s: seamless
    drv=(np.stack([mid+.5*side,mid-.5*side],1)*sway[:,None]+bed*.42).astype(np.float32)
    drv=to_lufs(ceq(drv,[(20,-60),(50,-5),(75,-3),(110,1),(400,1),(700,0),(20000,0)]),-20.0)
    # tunnel: the SAME strokes at the same loop position, no outside air, early reflections of a narrow tube
    ir=np.zeros((len(mid),2)); ir[0]=.75
    for t,g in((9.7,.55),(16.3,-.34),(23.9,.40),(33.1,.28),(45.7,.24),(61.3,.17),(83.9,.12),(113.,.08)):
        ir[int(t*SR/1000),0]+=g; ir[int(t*1.06*SR/1000),1]+=g
    F=np.fft.rfft(mid*sway); tun=np.stack([np.fft.irfft(F*np.fft.rfft(ir[:,q]),len(mid)) for q in(0,1)],1).astype(np.float32)
    tun=to_lufs(ceq(tun,[(20,-60),(50,-6),(80,-4),(130,-1),(220,3),(420,5),(650,2),(1100,-5),(2500,-14),(20000,-30)]),-20.0)
    # leave: idle file -> real pull-away 1.95-5.3 -> gear pause and next gear 7.02-9.9 -> drive file
    M=fixed.mean(1); end=drv.mean(1); D=rms(end); S=-5.0; lo=rms(idle)+S      # idle is 5 dB lower here, the manifest gains level it
    T=np.arange(int(4*SR))/SR; a2=eq(warm(cut(M,1.95,5.3)),VOICE)
    a3=eq(warm(glide_speed(cut(M,7.02,10.25),np.interp(T,[0,1.2,3.2,4],[1,1,DRIVE_HZ/80,DRIVE_HZ/80]))),VOICE); a3=eq(a3,[(45,-7),(80,-5),(130,0),(230,4),(500,4),(1200,3),(20000,3)])   # this gear is boomy in the recording
    def led(x,want):
        """Lead the loudness along a calm curve (dB RMS) instead of the loud original; a little of its own life stays."""
        e=smooth_env(x,int(.35*SR)|1); own=e/np.median(e); w=10**(np.interp(np.arange(len(x))/SR,*zip(*want))/20); return (x/e*w*own**.12).astype(np.float32)
    def join(x,y,xf,search=.03):
        n=int(xf*SR); j=int(np.argmax(corr(y[:n+int(search*SR)],x[-n:]))); return np.concatenate([x[:-n],blend(x[-n:],y[j:j+n]),y[j+n:]])
    o=join(gain(idle[:int(2.2*SR)],S),led(a2,[(0,lo),(.6,lo),(1.5,D+1),(2.5,D+3.5),(3.0,D+3),(3.35,D-2)]),.5)
    o=join(o,led(a3,[(0,D-3),(.7,D-3),(1.2,D+1),(2.0,D+1.5),(3.2,D),(4,D)]),.22)
    n=int(1.4*SR); tail=end[-int(2.2*SR):]; J=int(np.argmax(corr(o[-n-int(SR/31):],tail[:n]))); p=len(o)-n-int(SR/31)+J
    o=np.concatenate([o[:p],blend(o[p:p+n],tail[:n]),tail[n:]]).astype(np.float32)   # the next sample would be drive sample 0
    info.update(joints=dict(idle=ji,drive=jd,bed=jb),worst_match=dict(idle=ci,drive=cd,bed=cb))
    for nme,a in(('bus_engine',idle),('bus_drive',drv),('tunnel',tun),('bus_leave',o)): save(OUT+nme+'.wav',a)

# ---------- short sounds ----------
def trim_start(a,ms=2,thr=-34):
    """Start a moment before the sound becomes audible."""
    k=np.argmax(np.abs(a)>np.abs(a).max()*10**(thr/20)); return a[max(0,k-int(ms*SR/1000)):]
def decay(a,start,ms):
    """From `start` s on the sound sinks 60 dB in ms."""
    t=np.arange(len(a))/SR; return (a*10**(-3*np.clip(t-start,0,None)/(ms/1000))).astype(np.float32)
def horn():
    one=cut(load(66586,True),.045,.40)
    # the recording is nearly only its 8th and 9th overtone (2.7 and 3.0 kHz). Bring its own low overtones forward.
    T=[(150,-60),(290,-6),(334,24),(669,16),(1004,13),(1340,9),(1700,6),(2000,0),(2300,-10),(2677,-27),(3011,-28),(3400,-22),(5000,-30),(9000,-60)]
    def honk(p,dur):
        a=speed(eq(one,T),.66*p)[:int(dur*SR)]; b=speed(eq(one,T),.66*p*1.012)[:len(a)]; n=min(len(a),len(b))  # two reeds of one old horn
        return fade(warm(a[:n]+.45*b[:n],1.2),.022,.13)
    return to_peak(mix((honk(1,.36),0,0),(honk(2**(-35/1200),.46),.44,0)),-3)
def door():
    d=filt(load(520753,True),'adeclip')
    air=eq(cut(d,1.93,2.72),[(150,-60),(300,-3),(900,0),(2200,-3),(4500,-12),(9000,-26),(14000,-45)]); t=np.arange(len(air))/SR
    air=air*np.interp(t,[0,.03,.12,.45,.62,.79],[0,.8,1,.55,.15,0]).astype(np.float32)
    shut=eq(cut(d,5.145,5.75),[(45,-60),(80,0),(500,1),(1200,-5),(2500,-14),(5000,-24),(10000,-45)]); shut=decay(fade(shut,.004,.1),.10,520)
    fold=fade(eq(cut(d,3.62,4.0),[(80,-60),(150,0),(1200,-3),(3000,-14),(7000,-40)]),.05,.12)
    return to_peak(fade(mix((to_peak(air,-13),0,0),(to_peak(fold,-15),.22,0),(to_peak(shut,-3),.50,0))[:int(1.1*SR)],0,.05),-3)
def seat():
    s=load(732163,True); H=[(420,-70),(620,0),(2500,-3),(4500,-14),(7500,-60)]
    def soft(x):   # flatten the small ticks inside the leather
        return (x*np.minimum(1,1.15*smooth_env(x,int(.12*SR)|1)/smooth_env(x,int(.012*SR)|1))).astype(np.float32)
    a=speed(soft(eq(cut(s,4.36,5.02),H)),.5); a=a*np.interp(np.arange(len(a))/SR,[0,.25,.75,1.0,1.32],[0,.55,1,.7,0]).astype(np.float32)
    b=fade(speed(soft(eq(cut(s,15.62,15.79),H)),.5),.08,.16)
    return to_peak(fade(mix((to_peak(a,-6),0,0),(to_peak(b,-9),.42,0))[:int(1.3*SR)],.02,.25),-3)
def rattle(t0,t1,hold):
    r=eq(load(371256,True),[(180,-60),(330,0),(3500,0),(6000,-6),(12000,-30)]); r=filt(gain(r,20),'afftdn=nr=14:nf=-35')
    n=int(.012*SR)|1; x=cut(r,t0,t1); e=smooth_env(x,n); g=np.clip((e/e.max()/.045)**1.5,0,1)   # expander: quiet between the taps
    g=np.convolve(g,np.hanning(n)/np.hanning(n).sum(),'same').astype(np.float32); return to_peak(fade(decay(trim_start(x*g,2,-30),hold,260),.002,.08),-3)
def over():
    m=eq(load(567861,True),[(80,-60),(160,-3),(300,0),(1500,0),(4000,-8),(9000,-30)])
    return to_peak(fade(decay(trim_start(cut(m,2.90,3.0),1.5,-24)[:int(.06*SR)],.008,55),.0015,.02),-3)
def press():
    b=eq(load(321083,True),[(150,-50),(300,2),(1500,0),(3500,-3),(7000,-12),(14000,-30)])
    return to_peak(fade(decay(trim_start(cut(b,.018,.047),1,-20),.010,45),.0008,.008),-3)

M=[ # file, cue, sources, spatial, distance, gain, trigger, treatment, concerns
('bus_honk','bus.honk',[66586],'3d',120,-14,'First seconds of the game, far below','One recorded honk played twice, 34 % lower, the second 35 cents lower still. Harsh 2.7/3.0 kHz overtones cut 27 dB, its own low overtones raised, soft 22 ms attack, two slightly detuned reeds','The source holds the same honk twice, so both honks are one take. Tone rebuilt from weak low overtones: a person must decide bus or toy'),
('bus_engine','bus.engine.idle',[831721],'3d',25,-12,'Loop while the bus waits; louder as the hero comes near','Only 0.05-2.55 s (bus standing, no clipped samples). Drifting revs straightened to 35 Hz, woven from overlapping aligned parts, clatter above 700 Hz lowered, body 120-500 Hz raised','2.5 s of source for 4 s of loop. A mono file sounds in both ears (+3 dB), so -12 and not -9 gives -29 LUFS at the listener'),
('bus_leave','bus.leave',[831721],'2d',None,-7,'Doors shut, the bus pulls away; bus_drive follows','bus_engine, then pull-away 1.95-5.3 s, gear pause and next gear 7.02-10.25 s, then bus_drive. The second pull 5.3-7.0 s (most of the clipping) removed, other clipped samples repaired. Loudness led along a calm curve','Idle is 5 dB lower inside this file: with these gains both joins are level. Start bus_drive exactly after the last sample, or crossfade 0.1-0.2 s'),
('bus_drive','bus.drive',[831721],'2d',None,-7,'Loop during the drive out','The source has no natural 8 s. Built from overlapping parts: strokes of 8.05-10.25 s (declipped, about 78 Hz slowed to 62) over a wide bed from the far drive-off 10.9-15.7 s','Constructed loop: listen for a repeating pattern. Window rattles are separate files'),
('tunnel','bus.tunnel',[831721],'2d',None,-7,'Loop under the giant; crossfade from bus_drive','The same strokes at the same loop position as bus_drive, without the outside bed; eight short reflections 10-113 ms, 200-650 Hz raised','Start together with bus_drive and crossfade the volumes. The reflections blur the measurement (65 Hz read here); the strokes are those of bus_drive, 62 Hz'),
('bus_door','bus.door',[520753],'3d',20,-14,'The hero is in the bus','Sinking air 1.93-2.72 s, folding 3.62-4.0 s, dull shut 5.15-5.75 s. 94 clipped samples at 5.24-5.25 s repaired, highs cut so the seal sounds padded. Bell at the end not used','Three moments of one closing, moved together in time'),
('guest_sits','ending.guest',[732163],'2d',None,-19,'Something sits down in the dark','Leather only: 4.36-5.02 s and a small creak 15.62-15.79 s, both at half speed. Hum around 200 Hz and all knocks left out','Slow swell: a person must decide that it reads as a seat, not as a breath'),
('window_rattle-1','bus.window.01',[371256],'2d',None,-24,'At random in the drive, every 3-8 s','Taps from 10.46 s, light denoise, expander','Very quiet source, raised a lot: listen for noise tails'),
('window_rattle-2','bus.window.02',[371256],'2d',None,-24,'At random in the drive, every 3-8 s','Double tap from 39.42 s, light denoise, expander','Very quiet source, raised a lot: listen for noise tails'),
('button_over','ui.over',[567861],'2d',None,-26,'Mouse or keys reach a button','One fingertip tap at 2.91 s without the scraping, closed within 60 ms','Should be nearly silent'),
('button_press','ui.press',[321083],'2d',None,-22,'A button is pressed','Only the first of the two clicks (20-47 ms), highs softened','Should be wood, not plastic')]
ENGINE={'bus_engine':[(0,4,30,40)],'bus_leave':[(0,1.7,30,40),(-1.2,0,54,72)],'bus_drive':[(0,8,54,72)],'tunnel':[(0,8,54,72)]}
def report():
    rows=[]
    for f,cue,src,sp,dist,g,trig,tr,con in M:
        a=wav(OUT+f+'.wav'); m=to_mono(a); lp=f in('bus_engine','bus_drive','tunnel'); l=meter(a,lp); fr=frames(m,5); act=fr[fr>fr.max()-30]
        e={'cue':cue,'file':f+'.wav','sources':src,'kind':'loop' if lp else 'oneshot','channels':a.ndim,'seconds':round(len(a)/SR,3),'peak_dbfs':round(peak(a),1),'lufs_s':l['S'] if lp or f=='bus_leave' else None,'true_peak':l['TP'],'rms_active':round(float(10*np.log10(np.mean(10**(act/10)))),1),'runtime_gain_db':g,'loop':lp,'spatial':sp,'max_distance_m':dist,'trigger':trig,'treatment':tr,'concerns':con}
        if f in ENGINE: e['engine_firing_hz']=[round(firing(m[int(s*SR) if s>=0 else len(m)+int(s*SR):int(t*SR) if t>0 else len(m)],lo,hi)[0],1) for s,t,lo,hi in ENGINE[f]]
        rows.append(e); print(f,{k:e[k] for k in('channels','seconds','peak_dbfs','lufs_s','true_peak','rms_active')},e.get('engine_firing_hz',''))
    json.dump(rows,open(HERE+'manifest.json','w',encoding='utf8'),indent=1,ensure_ascii=False)
if __name__=='__main__':
    os.makedirs(HERE+'work',exist_ok=True); bus()
    for n,a in(('bus_honk',horn()),('bus_door',door()),('guest_sits',seat()),('window_rattle-1',rattle(10.46,11.0,.33)),('window_rattle-2',rattle(39.42,39.9,.28)),('button_over',over()),('button_press',press())): save(OUT+n+'.wav',a)
    print(info); report()
