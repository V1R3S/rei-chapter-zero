"""Gorge, cave and road sounds. Rebuilds out/*.wav and manifest.json from the raw recordings."""
import sys; sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools'); from dsp import *
HERE=ROOT+'/audio-production/gorge-cave-road'; MAN=[]
R=lambda s:np.random.default_rng(s)
def smooth(x,sec):
    """Running mean with mirrored ends."""
    n=max(1,int(sec*SR)); p=np.pad(x,n,mode='reflect'); c=np.cumsum(np.insert(p.astype(np.float64),0,0)); y=(c[n:]-c[:-n])/n
    o=n-n//2; return y[o:o+len(x)]
def level(a,sec,amount,floor=-90):
    """Slow leveller: evens the envelope out. amount 1 = flat."""
    e=np.sqrt(np.maximum(smooth(np.square(a) if a.ndim==1 else np.square(a).mean(1),sec),10**(floor/10))); g=(e/np.exp(np.mean(np.log(e))))**-amount
    return (a*(g if a.ndim==1 else g[:,None])).astype(np.float32)
def width(a,d,mono_below=0):
    m=a.mean(1); s=gain((a[:,0]-a[:,1])/2,d)
    if mono_below: s=eq(s,[(mono_below*.5,-24),(mono_below,0)])
    return np.stack([m+s,m-s],1)
def detone(a,amount=1.0,span=0.12,top=20000):
    """Removes hum and tones: a spectral peak above its neighbourhood (median) is pulled down to it."""
    if a.ndim==2: return np.stack([detone(a[:,c],amount,span,top) for c in range(2)],1)
    F=np.fft.rfft(a); f=np.fft.rfftfreq(len(a),1/SR); lf=np.log(np.maximum(f,10)); g=np.linspace(np.log(20),np.log(SR/2),1800)
    P=np.abs(F)**2; c=np.insert(np.cumsum(P),0,0); i=np.searchsorted(lf,g); i=np.maximum.accumulate(i); w=np.maximum(np.diff(i),1); b=(c[np.minimum(i[:-1]+w,len(P))]-c[i[:-1]])/w+1e-20
    d=10*np.log10(b); k=int(span/(g[1]-g[0])); pd=np.pad(d,k,mode='edge'); med=np.median(np.lib.stride_tricks.sliding_window_view(pd,2*k+1),1)
    cutdb=-np.maximum(d-med-1,0)*amount; cutdb[np.exp(g[:-1])>top]=0
    return np.fft.irfft(F*10**(np.interp(lf,g[:-1],cutdb)/20),len(a)).astype(np.float32)
def limit(a,ceil,ms=4):
    """Soft peak limiter that looks ahead (ceil in dBFS)."""
    c=10**(ceil/20); m=np.abs(a) if a.ndim==1 else np.abs(a).max(1); n=int(ms*SR/1000)
    p=np.pad(m,n,mode='edge'); h=p.copy()
    s=1
    while s<2*n+1:
        q=min(s,2*n+1-s); h=np.maximum(h,np.concatenate([h[q:],np.zeros(q)])); s+=q
    g=np.minimum(1,c/np.maximum(h[:len(m)],1e-9)); g=smooth(g,ms/1000)
    return (a*(g if a.ndim==1 else g[:,None])).astype(np.float32)
def grains(segs,seconds,chunk,fade_s,seed):
    """An endless even texture on a ring: overlapping chunks from several stretches of the recording, equal power. Already seamless."""
    r=R(seed); N=int(seconds*SR); k=int(round(seconds/(chunk-fade_s))); hop=N/k; L=int(hop+fade_s*SR); n=int(fade_s*SR); o=np.zeros(N,np.float32); w=np.ones(L); w[:n]=np.sin(np.linspace(0,np.pi/2,n)); w[-n:]=np.cos(np.linspace(0,np.pi/2,n)); last=-1
    for j in range(k):
        c=[i for i in range(len(segs)) if i!=last and len(segs[i])>=L]; last=c[int(r.integers(len(c)))]; s=segs[last]; q=int(r.integers(0,len(s)-L+1)); s=s[q:q+L]
        i=(int(j*hop)+np.arange(L))%N; np.add.at(o,i,(s*10**((-30-rms(s))/20)*w).astype(np.float32))
    return o
def tiled(a): 
    p=HERE+'/work/tile.wav'; k=max(3,int(np.ceil(12/(len(a)/SR)))); save(p,gain(np.concatenate([a]*k),0),24); return loud(p)
def out(cue,name,a,src,kind,target,trigger,treat,concern='',spatial='3d',dist=None,file_db=None):
    p='%s/out/%s.wav'%(HERE,name)
    if kind=='loop':
        want=-20 if file_db is None else file_db
        a=gain(a,want-tiled(a)['S'])
        for _ in range(3):
            if peak(a)>-4.2:
                z=np.concatenate([a,a,a]); z=limit(z,-4.6); a=z[len(a):2*len(a)]
                a=gain(a,want-tiled(a)['S'])
        if peak(a)>-3.6: a=to_peak(a,-3.8)
    else: a=to_peak(a,-3 if file_db is None else file_db)
    save(p,a); L=tiled(a) if kind=='loop' else loud(p); q=a.astype(np.float64)
    e=frames(a,10); act=e[e>e.max()-30]; fl=round(L['S'],1) if kind=='loop' else round(peak(a),1)
    MAN.append(dict(cue=cue,file=name+'.wav',sources=src,kind=kind,channels=a.ndim,seconds=round(len(a)/SR,3),peak_dbfs=round(peak(a),1),lufs_s=round(L['S'],1) if kind=='loop' else None,true_peak=L['TP'],rms_active=round(float(10*np.log10(np.mean(10**(act/10)))),1),runtime_gain_db=round(min(0,target-fl),1),loop=kind=='loop',spatial=spatial,max_distance_m=dist,trigger=trigger,treatment=treat,concerns=concern))
    print(name,round(len(a)/SR,2),'pk',round(peak(a),1),'TP',L['TP'],'S',L['S'])

W=load(688899)
def wind(t0,t1): return level(cut(W,t0,t1),2.5,.85)
# ---- gorge: wide and airy. The strong gust at 31-35 s is not used.
def gorge_raw(t0,t1,w0):
    a=eq(wind(t0,t1),[(45,-60),(85,-14),(140,-4),(250,0),(900,0),(2000,3),(4500,3),(7000,-5),(11000,-24),(20000,-40)])
    n=len(a); fall=load(348824); fall=level(cut(fall,2.8,33),2.5,.85); fall=np.concatenate([loop(fall,2.0),loop(fall,2.0)])[:n]
    fall=eq(fall,[(60,-60),(150,-8),(300,0),(5000,1),(9000,-20)])
    return width(mix((to_rms(a,-30),0,0),(to_rms(fall,-30),0,-7)),4,220)
def to_rms(a,d): return gain(a,d-rms(a))
g=gorge_raw(3.0,31.0,0); 
gl=loop(g[:int(28*SR)],3.0)
out('gorge.air','gorge_air',gl,[688899,348824],'loop',-32,'Bed of the gorge; crossfade over about 2 s between places.','Wind 3-31 s without the gust at 32 s, slow level changes evened out, rumble under 85 Hz off, hiss over 7 kHz off, wider above 220 Hz, distant waterfall 7 dB below as a steady body.','Has light natural movement; check that no swell is recognised after several rounds.','2d')
# ---- cloud: the same wind under a blanket
c=gorge_raw(12.0,19.5,0); c=eq(c,[(50,-60),(100,-4),(180,0),(300,0),(500,-9),(900,-24),(1600,-42),(3000,-70)])
out('gorge.cloud','cloud_air',loop(level(width(c,-7),1.0,.8),1.5),[688899,348824],'loop',-33,'Inside a cloud: crossfade gorge_air to this in about 0.25 s and back in 0.5 s.','Gorge mix filtered dark (-9 dB at 500 Hz, -24 at 900 Hz) and narrowed: a head under a blanket.','Little energy above 500 Hz by design: on laptop speakers it reads mainly as the gorge air going away.','2d')
# ---- flags: slowed to half speed, so the cloth is long and heavy
F=load(467125,True); F=eq(F,[(40,-60),(90,-3),(160,0),(1500,0),(2600,-8),(5000,-40),(9000,-70)])
def cloth(t0,t1,r):
    a=speed(cut(F,t0,t1),r); a=limit(a,rms(a)+9,12); return level(a,.28,.55,floor=-76)
f=mix((to_rms(cloth(16.4,20.8,.5),-30),0,0),(to_rms(cloth(7.0,11.0,.45),-30),0,-3))[:int(8.7*SR)]
f=level(eq(f,[(60,-60),(110,0),(900,0),(1800,-6),(3500,-30)]),1.6,.7,floor=-60)
out('gorge.flags','gorge_flags',loop(f,1.2),[467125],'loop',-36,'At each flag; start each one at a different point of the loop and at pitch 0.92 to 1.08.','Two different stretches at half speed on top of each other, cracks limited and dulled above 1.8 kHz, flaps evened out so no single one stands out.','Very quiet recording (-68 dBFS RMS): noise lies mostly above 8 kHz and is filtered off, the rest hides in the wind. Slow waves must stay soft.','3d',18)
# ---- cave: nearly nothing
K=load(637808); k=detone(cut(K,20,43)); k=eq(k,[(45,-60),(80,-10),(130,-3),(200,0),(400,0),(700,-7),(1300,-20),(2500,-40),(5000,-70)])
k=detone(level(width(k,-9),.8,.8))
out('cave.air','cave_air',loop(k,3.0),[637808],'loop',-43,'Bed of the cave; the wind of the gorge fades out completely first.','Room tone, all spectral peaks pulled to their neighbourhood (hum and machinery), only a soft body from 130 to 700 Hz, nearly mono.','The file is a recorded noise floor lifted a lot on purpose to the loop standard; it must stay at -23 dB in the engine.','2d')
# ---- drops: one recording, five drops
D=eq(load(842164,True),[(200,-60),(330,0)]); main=fade(cut(D,.418,.655),.003,.05); small=fade(cut(D,.19,.30),.003,.03); tick=fade(cut(D,.295,.345),.002,.015)
def cave_ir(seed,sec,first,size):
    """The computed dark echo: a few soft reflections, then a tail whose highs die first."""
    r=R(seed); n=int(sec*SR); t=np.arange(n)/SR; o=np.zeros(n)
    for hz0,hz1,t60 in ((150,420,sec*.95),(420,900,sec*.78),(900,1700,sec*.5),(1700,3000,sec*.28)):
        b=eq(r.standard_normal(n).astype(np.float32),[(hz0*.7,-50),(hz0,0),(hz1,0),(hz1*1.4,-50)]); o+=b*10**(-3*t/t60)*(1-np.exp(-np.maximum(t-first,0)/.05))
    o/=np.sqrt(np.sum(o**2)); e=np.zeros(n)
    for i in range(5):
        j=int((first+size*(i+r.random()*.6))*SR); e[j]+=(.62**i)*(1 if r.random()>.5 else -1)
    e=eq(e.astype(np.float32),[(150,-20),(400,0),(1100,0),(2200,-12),(4000,-40)]); e/=np.sqrt(np.sum(e**2)); return (o+.9*e).astype(np.float32)
def conv(a,h):
    n=len(a)+len(h)-1; return np.fft.irfft(np.fft.rfft(a,n)*np.fft.rfft(h,n),n).astype(np.float32)
DR=[(1.00,-3.0,-11,1,.065,.050,2.1,[]),(.74,-3.0,-9,2,.090,.075,2.3,[]),(1.22,-4.5,-12,3,.050,.040,1.8,[(small,0.13,-4)]),(.60,-3.5,-8,4,.110,.090,2.35,[(tick,.17,-2)]),(.87,-5.0,-6,5,.140,.110,2.35,[(small,.11,-2),(tick,.30,-3)])]
for i,(rate,pk,wet,seed,first,size,sec,extra) in enumerate(DR,1):
    d=speed(main,rate); top=[5000,3000,6000,2200,1500][i-1]; d=to_peak(eq(d,[(top,0),(top*2,-18),(top*4,-50)]),0)
    d=mix((d,0,0),*[(to_peak(speed(x,rate),0),t,q-10) for x,t,q in extra]); w=conv(d,cave_ir(seed,sec,first,size)); w=to_rms(w,rms(np.pad(d,(0,len(w)-len(d)))))
    a=mix((d,0,0),(w,0,wet+5))[:int(2.45*SR)]; a=fade(a*10**(-1*np.maximum(np.arange(len(a))/SR-1.2,0)),.001,.5)
    j=int(np.argmax(np.abs(a)>np.abs(a).max()*.08)); a=a[max(0,j-60):]; e=np.nonzero(np.abs(a)>10**(-84/20))[0][-1]; a=fade(a[:e],.001,.25)
    out('cave.drop.%02d'%i,'cave_drop-%d'%i,a,[842164],'oneshot',-27,'Random in the cave, several seconds apart, from changing places; do not repeat the last one.','One drop at tape speed %.2f, brightness up to %d Hz, computed dark echo (first reflection %d ms, wet %d dB)%s.'%(rate,top,first*1000,wet,', plus a small second splash' if extra else ''),'All five come from one recording.','3d',25,pk)
# ---- mushroom: one upper partial of the drone, two octaves down = 390 Hz, below the giant's glass (620 Hz)
M=load(858803,True); m=speed(eq(M,[(1460,-80),(1530,-6),(1555,0),(1572,0),(1600,-6),(1680,-80)]),.25)[int(.35*SR):]
m=level(level(level(m,.03,.8),.03,.6),.3,.7);
air=level(eq(cut(K,50,60),[(150,-60),(260,0),(480,0),(800,-30),(1500,-60)]).mean(1),.5,.8)[:len(m)]
m=mix((to_rms(m,-24),0,0),(to_rms(air,-24),0,-7)); m=loop(m[:int(7.8*SR)],1.8)
m=m*(1+.18*np.cos(2*np.pi*np.arange(len(m))/len(m)-2)); m=m.astype(np.float32)
out('cave.mushroom','cave_mushroom',m,[858803,637808],'loop',-36,'Only within arm\'s reach of a big mushroom.','The partial at 1560 Hz alone, two octaves down (390 Hz, one soft tone), with a breath of filtered room air 7 dB below; one swell of +-1.5 dB per 6 s.','A soft steady tone, so it must stay local. If it reads as music, leave it out.','3d',3)
# ---- road: thin cold air and a strand of wires at 1480 Hz (above every pitch of the light: 620 to 1054 Hz)
r=mix((to_rms(wind(35.5,59.5),-30),0,0)); r=to_rms(width(eq(speed(np.concatenate([wind(35.5,61.0),wind(63.0,77.0)[:0]]),.9),[(120,-60),(260,-20),(500,-6),(900,0),(1800,4),(3500,5),(5500,0),(8500,-12),(13000,-35)]),-3,400),-30)
def wire(t0,seed): 
    a=cut(Q,t0,t0+61); a=level(a,.35,.75); n=int(28.3*SR); return to_rms(speed(a,2.1)[:n],-30)
Q=load(217394,True); Q=eq(Q,[(640,-90),(690,-6),(700,0),(708,0),(718,-6),(770,-90)])
wl=mix((wire(60,1),0,0),(wire(195,2),0,-2)); wr=mix((wire(125,3),0,0),(wire(270,4),0,-2)); wl,wr=to_rms(wl,-30),to_rms(wr,-30)
ws=level(np.stack([wl*.8+wr*.45,wr*.8+wl*.45],1),1.2,.7); n=min(len(r),len(ws)); road=mix((r[:n],0,0),(to_rms(ws[:n],-30),0,-13))
out('road.air','road_air',loop(road,3.0)[:],[688899,217394],'loop',-35,'Bed of the road; crossfade over about 2 s.','Another stretch of the wind, thin and cold (body under 500 Hz removed), narrower than the gorge. Over it the wire tone only, filtered out of the recording and played 2.1 times faster (1480 Hz), four stretches on top of each other so it neither pulses nor bends, 13 dB below the wind.','The wire is a steady tone; pitch chosen outside the range of the detection tone.','2d')
# ---- wagon: decides fairness
Z=load(147266); S=[(0.02,1.05),(4.02,5.70),(10.32,11.35),(15.02,15.98),(19.0,20.4),(21.5,22.7),(26.85,28.95),(33.15,34.7),(38.25,39.7)]
ref=None; segs=[[],[]]
bands=np.geomspace(150,6000,14)
def pw(a): 
    P=np.abs(np.fft.rfft(a*np.hanning(len(a))))**2; f=np.fft.rfftfreq(len(a),1/SR); return np.array([10*np.log10(P[(f>=lo)&(f<hi)].mean()/len(a)+1e-15) for lo,hi in zip(bands[:-1],bands[1:])])
mid=np.sqrt(bands[:-1]*bands[1:]); aim=np.interp(np.log(mid),np.log([150,300,700,1500,3000,6000]),[-1,0,0,-3,-10,-24])
for t0,t1 in S:
    for ch in (0,1):
        a=speed(level(cut(Z,t0,t1)[:,ch],.12,.6),.85); a=eq(a,[(90,-60),(170,0)]); p=pw(a); d=np.clip(aim-p-np.mean(aim-p),-18,18); a=eq(a,[(100,-40)]+list(zip(mid,d))+[(7500,-40),(12000,-70)]); segs[ch].append(level(detone(a,.8,.2),.06,.45))
T=5.0; roll=mix((grains(segs[0],T,.75,.25,11),0,0),(grains(segs[1],T,.62,.22,12),0,0),(grains(segs[0],T,.9,.3,13),0,-2))
ru=eq(speed(load(175410,True)[int(.05*SR):int(1.0*SR)],.62),[(700,-60),(1100,0),(3000,0),(4500,-40)]); ru=level(detone(ru,.7,.25),.05,.8); rust=grains([ru[:len(ru)//2+4000],ru[len(ru)//2-4000:],ru],T,.5,.2,14)
roll=detone(np.concatenate([roll]*3),1,.12)[len(roll):2*len(roll)]
roll=mix((to_rms(roll,-24),0,0),(to_rms(rust,-24),0,-17)); z=np.concatenate([roll]*3); z=level(z,.12,.6); roll=z[len(roll):2*len(roll)]
ph=np.arange(len(roll))/len(roll)*2*np.pi*9; roll=(roll*10**((1.3*np.sin(ph)+.5*np.sin(2*ph+1))/20)).astype(np.float32)
out('road.wagon','wagon_roll',roll,[147266,175410],'loop',-24,'At each moving wagon, 3D and mono, always on while it moves. Pitch 0.7 to 1.3 with wheel speed, fade out within 0.2 s when it stands. Start the wagons at different points.','Nine steady stretches of wheel on ramp at speed 0.85, matched in level and spectrum (even from 300 to 1500 Hz, falling to 3 kHz), laid over each other on a ring. Only one microphone at a time is used, so nothing can cancel in mono. Rust 17 dB below. A turn of the wheel is a soft wave of 1.3 dB, 1.8 per second.','No knock at the rail joints on purpose: it would sound like the steps of the follower.','3d',35)
# ---- lamp
U=load(824571,True); U=eq(U,[(700,-70),(1100,0),(4500,0),(7000,-7),(12000,-30)])
def pick(a,t,l,o=.03): return fade(a[int((t-.002)*SR):int((t+l)*SR)],.001,o)
def tk(t,l=.05,tau=.007):
    a=pick(U,t,l+.03); j=int(np.argmax(np.abs(a))); a=a[max(0,j-50):]; return to_peak(fade(a*np.exp(-np.maximum(np.arange(len(a))-50,0)/SR/tau),.0006,.01).astype(np.float32),0)
LA=[mix((tk(1.168,.06),0,0),(tk(23.096),.21,-5),(tk(1.682),.29,-3)),mix((tk(23.966,.05),0,-2),(tk(22.768),.075,0),(tk(1.682),.47,-6),(tk(23.096),.56,-8)),mix((tk(22.768),0,-4),(tk(23.966,.05),.34,0))]
for i,a in enumerate(LA,1): out('road.lamp.%02d'%i,'lamp_flicker-%d'%i,fade(np.pad(a,(0,900)),.0005,.02),[824571],'oneshot',-27,'Exactly when the street lamp flickers.','Only the small starter contacts, buzz and hum cut off below 1.1 kHz, softened above 5 kHz, new spacing.','If the lamp flickers in its own rhythm, single contacts would fit better.','3d',15,[-3,-4,-3.5][i-1])
# ---- phone
H=load(360528,True); H=eq(H,[(90,-60),(190,-3),(300,0),(1800,0),(3500,-7),(7000,-22),(14000,-50)])
for i,(t,l,pk) in enumerate([(2.268,.26,-3),(5.826,.22,-4),(4.785,.22,-4.5)],1):
    a=H[int(t*SR)-400:int((t+l)*SR)]; j=int(np.argmax(np.abs(a)>np.abs(a).max()*.06)); a=limit(fade(a[max(0,j-60):],.001,l*.75),peak(a)-4,1.5)
    out('road.phone.%02d'%i,'phone_hangs-%d'%i,a,[360528],'oneshot',-27,'At the telephone box, one touch every 4 to 9 s in the wind.','One single touch, hum below 190 Hz off, hard edge above 2 kHz softened.','','3d',10,pk)
json.dump(MAN,open(HERE+'/manifest.json','w'),indent=1)
