"""The score of Don't Look Away. Makes everything in out/ and manifest.json. Original phrase, 60 bpm, 3/4, D minor, 48 s."""
import sys; sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools'); from dsp import *
HERE=ROOT+'/audio-production/music'; OUT=HERE+'/out/'; L=48.0; N=int(L*SR); man=[]
SEMI={'C':0,'C#':1,'D':2,'E':4,'F':5,'G':7,'A':9,'Bb':10}
def hz(n): return 440*2**((SEMI[n[:-1]]+12*(int(n[-1])+1)-69)/12)
# ---------- the instrument
# The pack is in D MAJOR: the files called F and C are F sharp and C sharp. So real pitch is measured, never taken from the name.
def pitch(a,lo,hi):
    n=1<<19; w=min(len(a),int(1.2*SR)); s=np.abs(np.fft.rfft(a[:w]*np.hanning(w),n)); f=np.fft.rfftfreq(n,1/SR)
    s=np.where((f>lo)&(f<hi),s,0); i=int(s.argmax()); y=np.log(s[i-1:i+2]+1e-12)
    return (i+.5*(y[0]-y[2])/(y[0]-2*y[1]+y[2]))*SR/n
NAMES='F5 G5 A5 A6 B5 B6 C6 C7 D5 D6 D7 E5 E6 E7 F6 G6'.split()  # as the files say
REAL={'C':1,'D':2,'E':4,'F':6,'G':7,'A':9,'B':11}
raw={}; f0={}
for k,n in enumerate(NAMES):
    a=load(70173+k,True); g=440*2**((REAL[n[0]]+12*(int(n[1])+1)-69)/12)
    raw[70173+k]=a; f0[70173+k]=pitch(a[600:600+int(.5*SR)],g*.94,g*1.06)
# note -> (sample, how many cents it is wrong, always the same). Upper notes at about half tape speed: longer, darker, older.
BOX={'D5':(70182,-3),'E5':(70185,5),'F5':(70187,-6),'G5':(70188,4),'A5':(70176,3),'Bb5':(70178,-7),
     'C#4':(70181,-8),'D4':(70181,-6),'F4':(70181,5),'A4':(70184,-5),'Bb4':(70184,4),'C5':(70184,-4)}
def box(n):
    i,c=BOX[n]; a=speed(raw[i],hz(n)*2**(c/1200)/f0[i]); a=eq(a,[(120,-60),(hz(n)*.75,0),(20000,0)])
    # the click of the tine may stand out a little, not more: otherwise it decides the level and not the tone
    k=int(.003*SR); e=np.abs(a); e=np.array([e[max(0,i-k):i+k].max() for i in range(0,len(a),32)]); e=np.repeat(e,32)[:len(a)]
    w=np.hanning(2*k); e=np.convolve(e,w/w.sum(),'same'); th=1.25*np.abs(a[int(.06*SR):int(.2*SR)]).max(); a=a*np.minimum(1,th/np.maximum(e,1e-9))**.85
    a=a/np.sqrt(np.mean(a[int(.03*SR):int(.6*SR)]**2))*.1
    # each recording has a tick of the mechanism about 0.5 s in. Slowed down it is a dull tap, and dull taps belong to the
    # follower. So after 0.3 s only the ringing of the tine itself goes on.
    f=np.fft.rfftfreq(2*len(a),1/SR); h=hz(n); H=sum(np.exp(-.5*((f-h*q)/14)**2) for q in (1,2)); ring=np.fft.irfft(np.fft.rfft(a,2*len(a))*H)[:len(a)]
    x=np.clip((np.arange(len(a))/SR-.25)/.2,0,1); a=(a*(1-x)+ring*x).astype(np.float32)
    return fade(a[:int(4.6*SR)],.001,.8)
B={n:box(n) for n in BOX}
def tone(a,p): return eq(np.concatenate([a,np.zeros(SR//4,np.float32)]),p)
ROOM=[(150,-30),(300,-3),(700,0),(1500,-3),(2600,-11),(5000,-26),(12000,-50)]   # behind a door
NEAR=[(150,-30),(300,0),(1500,0),(3000,-5),(6000,-14),(12000,-34)]
# ---------- rooms, computed
def ir(rt,sec,seed,pre=.01,dark=3000):
    n=int(sec*SR); r=np.random.default_rng(seed).standard_normal(n); t=np.arange(n)/SR; o=np.zeros(n)
    for lo,hi,k in ((150,500,1.),(500,1200,.9),(1200,2500,.65),(2500,6000,.35)):
        g=min(1,(dark/hi)**1.0); o+=eq(r,[(lo*.7,-60),(lo,0),(hi,0),(hi*1.4,-60)])*g*np.exp(-6.9*t/(rt*k))
    o*=np.minimum(1,t/.012); o=np.concatenate([np.zeros(int(pre*SR)),o]); return o/np.sqrt((o**2).sum())
def conv(a,h,n=None):
    """n given: circular, so every decay wraps around the loop."""
    m=n or len(a)+len(h); return np.fft.irfft(np.fft.rfft(a,m)*np.fft.rfft(h,m),m).astype(np.float32)
def put(buf,a,t,g):
    i=(int(round(t*SR))+np.arange(len(a)))%len(buf); np.add.at(buf,i,gain(a,g))
def ceq(a,p):
    f=np.fft.rfftfreq(len(a),1/SR); g=10**(np.interp(np.log10(np.maximum(f,1)),np.log10([x[0] for x in p]),[x[1] for x in p])/20)
    return np.fft.irfft(np.fft.rfft(a)*g,len(a)).astype(np.float32)
def st(l,r): return np.stack([l,r],1)
# ---------- the phrase: beat, note, push/pull in ms, level
PH=[(0,'A5',6,0),(2,'D5',14,-2),(3,'Bb5',-9,1),(5,'A5',11,-3),(6,'F5',-6,-1),(7,'G5',13,-2),(8,'E5',4,-1.5),(9,'D5',22,0)]
LOW=[(17,'A4',12,-4),(41,'D4',9,-3)]
ev=lambda b0,idx:[(b0+PH[i][0]+PH[i][2]/1000,PH[i][1],PH[i][3]) for i in idx]
low=[(b+o/1000,n,g) for b,n,o,g in LOW]
P1,P2=0,24                                  # the phrase stands twice in 48 s
village=ev(P1,[0,7])+ev(P2,[2,6])+low       # each layer keeps the notes of the one before, at the same instant
grass=ev(P1,[0,1,2,3,7])+ev(P2,[2,4,5,6])+low
road=ev(P1,range(8))+ev(P2,range(8))+low
def play(events,p,mixdown=None):
    """mixdown = the way of one dry note into the room: every note is then set to the same level AFTER the room,
    because a small room makes some pitches 7 dB louder than others."""
    b=np.zeros(N,np.float32); q={}
    for t,n,g in events:
        x=tone(B[n],p)
        if mixdown:
            if n not in q:
                y=np.zeros(8*SR,np.float32); y[:len(x)]=x; q[n]=-20-rms(mixdown(y,len(y))[:int(.6*SR)])
            g+=q[n]
        put(b,x,t,g)
    return b
# ---------- saving
def rd(path):
    """Reads a finished file with wave: load() returns mono files 3 dB too quiet (ERRATA 1)."""
    w=wave.open(path); a=np.frombuffer(w.readframes(w.getnframes()),"<i2").astype(np.float32)/32768; return a if w.getnchannels()==1 else a.reshape(-1,2)
LEAD=1.0  # every loop begins one second BEFORE the first beat: there all layers are silent or nearly, so AAC leaves no tick at the seam
def quiet_seam(a,before,after,floor):
    x=np.ones(len(a)); i,j=int(before*SR),int(after*SR); x[-i:]=np.cos(np.linspace(0,np.pi/2,i))**2; x[:j]=np.sin(np.linspace(0,np.pi/2,j))**2
    x=floor+(1-floor)*x
    return a*(x if a.ndim==1 else x[:,None])
SEAM={'drone':(3.5,3.5,.04),'box_gorge':(1.2,.3,0)}   # the only two that sound there: the drone takes a slow breath, the last echo ends
def out(name,a,kind,target,ceil,cue,src,treat,concerns,trig,ch_note='2d',extra=None,lufs=-20.):
    p=OUT+name+'.wav'
    if kind=='loop':
        a=quiet_seam(np.roll(a,int(LEAD*SR),0),*SEAM.get(name,(.05,.05,0))); extra=dict(extra,first_beat_at_s=LEAD)
        if 'events' in extra: extra['events']=[[round(t+LEAD,3),n] for t,n in extra['events']]
    if kind=='loop' or name=='drive_out':
        a=a/np.abs(a).max()*.5; save(p,a); d=loud(p); a=gain(a,min(lufs-d['S'],ceil-d['TP']-.15))
    else: a=to_peak(a,ceil)
    save(p,a); d=loud(p); b=rd(p); fr=frames(b); act=fr[fr>fr.max()-30]
    m=dict(cue=cue,file=name+'.wav',sources=src,kind=kind,channels=a.ndim,seconds=round(len(a)/SR,3),peak_dbfs=round(peak(b),1),
      lufs_s=d['S'] if a.shape[0]>3*SR else None,true_peak=d['TP'],rms_active=round(float(10*np.log10(np.mean(10**(act/10)))),1),
      runtime_gain_db=round(min(0,target-(d['S'] if (kind=='loop' or name=='drive_out') else (-3 if 'light' in name else peak(b)))),1),loop=kind=='loop',spatial=ch_note,max_distance_m=None,
      trigger=trig,treatment=treat,concerns=concerns)
    if kind=='loop' or name in('drive_out','box_wrong'):   # erratum 4: 2D mono plays on both speakers, +3 dB
        if a.ndim==1: m['runtime_gain_db']=round(target-3-d['S'],1)
        m['lufs_s_at_listener']=round(d['S']+m['runtime_gain_db']+(3 if a.ndim==1 else 0),1)
    m.update(extra or {}); man.append(m); print(name,m['seconds'],m['peak_dbfs'],m['lufs_s'],m['true_peak'],m['runtime_gain_db'],flush=True)
FOLK=lambda ns:sorted({BOX[n][0] for n in ns}); GRID=dict(bpm=60,meter='3/4',bars=16,loop_samples=N)
notes=lambda e:dict(GRID,events=[[round(t,3),n] for t,n,g in sorted(e)])
NOHEAR='No person has heard it.'
def small_room():
    """Of 40 computed rooms the one that colours our notes least (no note late, none swallowed)."""
    best=None
    for k in range(40):
        h=ir(.8,1.2,300+k,.008,1500); t=np.arange(len(h))/SR; q=max(abs((h*np.exp(-2j*np.pi*hz(n)*t)).sum()) for n in BOX)
        if best is None or q<best[0]: best=(q,h)
    return best[1]
def boxes():
    h=small_room(); mx=lambda x,n:x*.8+conv(x,h,n)*.42; v=mx(play(village,ROOM,mx),N)
    out('box_village',v,'loop',-30,-3,'music.box.village',FOLK(n for _,n,_ in village),'six single notes, dulled as through a door, small room, circular decay',NOHEAR,'start of the night; village',extra=notes(village))
    mx=lambda x,n:x*.85+conv(x,h,n)*.38; v=mx(play(grass,ROOM,mx),N)
    out('box_grass',v,'loop',-30,-3,'music.box.grass',FOLK(n for _,n,_ in grass),'first half and second half of the phrase, never together; same room, a little nearer',NOHEAR,'high grass',extra=notes(grass))
    # gorge: an answer from the far wall every 1.5 s, changing sides, each darker, plus a wide long tail
    d=play(grass,NEAR,lambda x,n:x); l=d*.8; r=d*.8; e=d
    for k in range(1,6):
        e=ceq(e,[(20,-12),(300,-1),(1200,0),(2500,-4),(6000,-14),(20000,-40)]); x=np.roll(e,int(1.5*SR*k)); g=.62**k
        l+=x*g*(1 if k%2 else .25); r+=x*g*(.25 if k%2 else 1)
    v=st(l+conv(l*.7+r*.3,ir(4.5,6,11,.05),N)*.55,r+conv(r*.7+l*.3,ir(4.5,6,12,.06),N)*.55)
    out('box_gorge',v,'loop',-30,-3,'music.box.gorge',FOLK(n for _,n,_ in grass),'the same notes as box_grass, echo every 1.5 s left and right, 4.5 s tail, all circular',NOHEAR+' Echoes fall on half beats: check that they read as valley, not as extra notes.','gorge',extra=notes(grass))
    # the second time an octave below joins, very soft
    under=[(t+.018,n,g-9) for t,n,g in [(P2+6,'F4',0),(P2+9,'D4',0)]]
    h1,h2=ir(1.4,2,21,.012,2500),ir(1.4,2,22,.015,2500); mx=lambda x,n:st(x*.8+conv(x,h1,n)*.32,x*.8+conv(x,h2,n)*.32)
    v=mx(play(road,NEAR,mx)+play(under,ROOM,mx),N)
    out('box_road',v,'loop',-32,-3,'music.box.road',FOLK([n for _,n,_ in road+under]),'the whole phrase twice, the second time with a soft lower octave; near, small room',NOHEAR,'road',extra=notes(road))
# ---------- the deep tone: the partials of the recording are followed, freed of their wandering, and moved onto D
def track(a,lo,hi):
    n=len(a); F=np.fft.fft(a); f=np.fft.fftfreq(n,1/SR); H=np.where((f>lo)&(f<hi),2.,0)
    z=np.fft.ifft(F*H); A=np.abs(z); fi=np.gradient(np.unwrap(np.angle(z)))*SR/2/np.pi
    k=int(2*SR); w=np.hanning(k)/np.hanning(k).sum(); s=lambda x:conv(np.concatenate([x[-k:],x,x[:k]]),w)[k+k//2:k+k//2+n]
    return s(A),s(fi*A)/s(A)
def drone():
    a=cut(load(719853,True),40,40+L+8); T=np.arange(N)/SR; o=np.zeros(N); rest=np.zeros(N)
    for lo,hi,target,g in ((34,46,'D2',0),(57,71,'A2',-7),(34,46,'D3',-5),(57,71,'A3',-19),(34,46,'F3',-21)):
        # F3 is a trace, so that the tone is minor
        A,f=track(a,lo,hi); A=loop(A[2*SR:2*SR+N+4*SR],4.); f=loop(f[2*SR:2*SR+N+4*SR],4.)
        A=(A/A.mean())**.2; c=1200*np.log2(f.astype(np.float64)/np.median(f)); c=np.clip(c*.05,-4,4); c-=c.mean()
        cyc=round(hz(target)*L)/L; ph=np.cumsum(cyc*2**(c/1200))/SR; ph+=(round(cyc*L)-ph[-1])*T/L   # whole cycles: no seam
        y=A*np.cos(2*np.pi*ph)*10**(g/20)
        if target[0]=='D': o+=y
        else: rest+=y
    o=np.tanh(o*.6)+rest*.6   # only the D is saturated: together with the A it would give F sharp, which is major
    tex=loop(speed(a,hz('D2')/40.2)[:N//2+2*SR],2.); tex=np.tile(tex,2)[:N]  # a trace of the real recording
    tex=ceq(tex.astype(np.float32),[(20,-60),(55,-20),(80,0),(400,0),(900,-40),(20000,-80)])
    o=o+tex/np.sqrt(np.mean(tex**2))*np.sqrt(np.mean(o**2))*10**(-24/20)
    out('drone',ceq(o.astype(np.float32),[(20,-40),(60,-4),(90,0),(1000,-10),(20000,-70)]),'loop',-40,-3,'music.drone',[719853],
      'the 40 and 64 Hz partials followed, wandering removed, moved to D2 A2 D3 (traces of F3 A3), soft saturation, whole cycles in 48 s',
      NOHEAR+' The recording itself wanders by almost a semitone and has nearly nothing above 100 Hz, so this is mostly rebuilt from it.','high grass, gorge (softer), road',extra=GRID)
# ---------- cello and voice
cel=cut(load(48024,True),.3,1.75); cf=pitch(cel,210,230)
def cello(n,sec,seed,c=0):
    """Only the smooth body of the bow: 0.5 s grains on whole periods, so there is no attack at all."""
    r=hz(n)*2**(c/1200)/cf; m=int((sec*r+1)*SR); G=SR//2; w=np.hanning(G); o=np.zeros(m+G); T=SR/cf; rg=np.random.default_rng(seed)
    for i in range(0,m,G//2):
        s=rg.uniform(0,len(cel)-G-T-1); s+=(i-s)%T; s=int(round(s)); o[i:i+G]+=cel[s:s+G]*w
    a=speed(o[G:].astype(np.float32),r)[:int(sec*SR)]; a=eq(a,[(50,-30),(75,0),(450,0),(900,-7),(1600,-20),(3000,-38),(9000,-70)])
    return a/np.sqrt(np.mean(a**2))*.1
def swell(ns,sec,seed):
    a=sum(cello(n,sec,seed+7*i+j,c)*(1 if i==0 else .75) for i,n in enumerate(ns) for j,c in enumerate((-1,1)))
    a=a/np.sqrt(np.mean(a[len(a)//3:2*len(a)//3]**2))*.17; x=np.linspace(0,1,len(a)); return (a*np.sin(np.pi*x**1.1)**2).astype(np.float32)
def strings():
    b=np.zeros(N,np.float32)
    # never under the humming and only softly under the phrase: (start, seconds, notes, level)
    for k,(t,sec,ns,g) in enumerate([(17.9,6.4,['A2','E3'],0),(25.5,7.0,['D3'],-7),(39.6,6.2,['G2','D3'],0)]): put(b,swell(ns,sec,100*k),t,g)
    v=b*.6+conv(b,ir(1.8,2.4,31,.02,1500),N)*.7
    out('strings',v,'loop',-36,-3,'music.strings',[48024],'only the steady 1.4 s of the bow, spread over whole periods, three swells of 6 to 7 s, in the gaps of the others, dulled, room',NOHEAR+' All chords come from one A3 and only 1.4 s of it: check that it does not sound like an organ.','road',extra=GRID)
hum0=load(727698,True); hum0=fade(cut(hum0,1.05,2.95),.12,.3); hum0=eq(hum0,[(90,-60),(180,0),(20000,0)])
def hum(n,sec,c):
    r=hz(n)*2**(c/1200)/pitch(hum0[int(.2*SR):],255,300); a=speed(hum0,r); a=filt(a,f'rubberband=tempo={len(a)/SR/sec:.4f}:transients=smooth:window=long')[:int(sec*SR)]
    return fade(a/np.sqrt(np.mean(a**2))*.1,.35,.6)
FAR=[(100,-30),(200,-2),(500,0),(1200,-4),(3000,-16),(9000,-45)]
def humming():
    b=np.zeros(N,np.float32); H=[(9.6,'D4',3.1,-9,-1),(12.35,'C4',2.9,8,-2),(33.5,'F4',2.9,9,-3),(36.1,'D4',3.2,-8,0)]
    for t,n,s,c,g in H: put(b,tone(hum(n,s,c),FAR),t,g)
    v=b*.35+conv(b,ir(1.9,2.6,41,.03,2500),N)*.8
    out('hum',v,'loop',-35,-3,'music.hum',[727698],'one real hummed note of 1.9 s, moved to three pitches and stretched up to 2x, its own drift kept, 6 to 14 cents off, far room; answers in the gaps after the phrase',
      NOHEAR+' It is a woman, one single hummed note, not a child: listen for a synthetic or flute-like tone.','road',extra=dict(GRID,events=[[t,n] for t,n,*_ in H]))
# ---------- the bus drives out: bar 1 alone, the phrase in bars 2 to 5, then it fades
D0=3.0
def drive():
    n=24*SR; l=np.zeros(n,np.float32); r=l.copy(); d=l.copy()
    C=[(['D3','F3'],-4),(['Bb2','D3','F3'],-1),(['F2','C3','A3'],0),(['G2','C3','E3'],0),(['F2','C3','A3'],0),(['Bb2','F3','D4'],-1),(['F2','C3','A3'],-3)]
    for k,(ns,g) in enumerate(C):
        s=swell(ns,5.2 if k<6 else 5.6,1000+100*k); t0=max(0,3*k-1.1); put(l,s,t0,g+(1.2 if k%2 else -1.2)); put(r,s,t0,g+(-1.2 if k%2 else 1.2))
    for t,m,s,c,g in [(3.0,'D4',3.4,-5,-6),(6.0,'C4',3.3,6,-6),(9.0,'E4',3.2,-6,-7),(12.0,'F4',3.6,5,-5),(15.0,'D4',3.4,-5,-6),(17.9,'C4',4.2,4,-7)]: put(d,tone(hum(m,s,c),FAR),t,g)
    # low, soft, only on beats where no saved light can sound
    for t,m,g in [(1,'F4',-9),(4,'F4',-8),(7,'A4',-8),(13,'C5',-9),(14,'A4',-10),(16,'F4',-8),(17,'Bb4',-10),(19,'A4',-9)]: put(d,tone(B[m],ROOM),t+.01,g-1)
    L_,R_=l+d,r+d; h=lambda x,s:conv(x,ir(1.8,2.6,s,.02,2000))[:n]
    v=st(L_*.6+h(L_,51)*.6,R_*.6+h(R_,52)*.6); v=fade(v,.3,3.0)
    out('drive_out',v,'oneshot',-28,-3,'music.drive_out',[48024,727698,70181,70184],'cello chords Dm Bb F C F Bb F, soft humming, a few low box notes on free beats',NOHEAR+' -28 LUFS is a proposal, the list has no number for it.','the bus leaves',extra=dict(bpm=60,meter='3/4',phrase_starts_at_s=D0))
def lights():
    h=ir(1.1,1.5,61,.01,3000); want=[0,-1,0,-1.5,-.5,-1,-1,0]; made=[]
    for i,(b,n,o,g) in enumerate(PH):
        a=tone(B[n],NEAR)[:int(3.4*SR)]; a=np.concatenate([a,np.zeros(int(.3*SR),np.float32)]); a=(a*.85+conv(a,h)[:len(a)]*.35)
        a=fade(a,.001,1.2); q=np.argmax(np.abs(a)>10**(-30/20)*np.abs(a).max()); a=fade(a[max(0,q-60):],.001,.05)
        made.append(a)
    # peaks may differ by 2 dB: use that to bring the loudness of the eight together
    q=[rms(a[:int(.6*SR)])-peak(a) for a in made]; mid=np.median(q); u=[max(-1.9,min(0,mid-x+w*.5-1)) for x,w in zip(q,want)]
    for i,(b,n,o,g) in enumerate(PH):
        a=made[i]; out(f'light_saved-{i+1}',a,'oneshot',-20,-3+u[i],f'music.light_saved.{i+1:02d}',[BOX[n][0]],f'note {n}, near and warm, small room',NOHEAR,f'drive out, only if house {i+1} still burns; leave a gap if not',
          extra=dict(note=n,play_at_s_after_drive_out_start=round(D0+b+o/1000,3)))
def wrong():
    e=[(0,'F5',-1),(1.05,'G5',-2),(2.25,'E5',-1.5),(4.3,'C#4',2)]; h=small_room(); mx=lambda x,n:x*.85+conv(x,h,n)*.38
    v=mx(play(e,ROOM,mx),N)[:int(9.5*SR)]   # every note equally strong, the wrong one 2 to 3 dB stronger
    out('box_wrong',fade(v,.001,2),'oneshot',-32,-3,'music.box.wrong',FOLK(n for _,n,_ in e),'the end of the phrase, slowing down, alone; instead of D5 the tine gives C#4, more than an octave too low',NOHEAR,'the uninvited passenger sits down: start it so that second 4.3 meets the moment the seat has sunk',extra=dict(events=[[t,n] for t,n,_ in e]))
if __name__=='__main__':
    print('measured',{k:round(v,2) for k,v in f0.items()},'cello',round(cf,2))
    boxes(); drone(); strings(); humming(); drive(); lights(); wrong()
    lev={}
    for m in man[:4]:
        x=rd(OUT+m['file']); lev[m['file']]=np.mean([rms(x[int(t*SR):int((t+.5)*SR)]) for t,n in m['events'] if [t,n] in man[0]['events']])
    for m in man[:4]:
        m['runtime_gain_db']=round(float(man[3]['runtime_gain_db']+lev['box_road.wav']-lev[m['file']])+{'box_village.wav':2,'box_grass.wav':1,'box_gorge.wav':0,'box_road.wav':0}[m['file']],1)
        m['lufs_s_at_listener']=round(m['lufs_s']+m['runtime_gain_db']+(3 if m['channels']==1 else 0),1); print(m['file'],m['runtime_gain_db'],m['lufs_s_at_listener'])
    json.dump(man,open(HERE+'/manifest.json','w'),indent=1,default=float)
    print(round(sum(m['seconds']*m['channels'] for m in man)),'channel seconds')
