"""Giant and light. Run: "C:/Program Files/Blender Foundation/Blender 5.3/5.3/python/bin/python.exe" -I build.py
Makes out/*.wav, work/*.png and manifest.json. Every light sound is recording 447778."""
import sys, os, json
sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools')
from dsp import *
HERE='C:/Dev/rei-chapter-zero/builds/audio/audio-production/giant'
OUT=HERE+'/out/'; WORK=HERE+'/work/'
UP=4  # oversampling while the glass is re-pitched

# ---------- the glass ----------
def analytic(a):
    n=len(a); F=np.fft.fft(a); F[1:n//2]*=2; F[n//2+1:]=0; return np.fft.ifft(F)
def smooth(a,s):
    k=max(1,int(s*SR)); c=np.cumsum(np.pad(a,(k//2+1,k-k//2-1),mode='edge')); return ((c[k:]-c[:-k])/k)[:len(a)]
def upsample(a):
    n=len(a); return (np.fft.irfft(np.fft.rfft(a),n*UP)*UP).astype(np.float32)

class Glass:
    """The even part of the bowing (1.4 to 19.2 s), split into its one strong tone (621 Hz) and its quiet upper
    voices. The tone's pulse from the circling finger is levelled out, its slow drift in pitch is taken out."""
    def __init__(s):
        g=cut(load(447778,mono=True),1.4,19.2); n=len(g)//2*2; g=g[:n]; k=np.arange(n)/SR
        tone=eq(g,[(380,-90),(480,0),(780,0),(950,-90)])
        z=analytic(tone); env=np.abs(z); mid=np.median(env)
        s.tone=upsample((tone*(np.maximum(env,mid*.05)/mid)**-.9/mid).astype(np.float32))
        phase=np.unwrap(np.angle(z))/(2*np.pi)               # in cycles
        line=np.polyval(np.polyfit(k,phase,1),k)
        s.phase=np.maximum.accumulate(line+smooth(phase-line,.1)); s.phase-=s.phase[0]
        up=eq(g,[(950,-90),(1150,0),(12000,0),(16000,-60)])
        e=smooth(np.abs(up),.03); m=np.median(e)
        s.upper=upsample((up/np.maximum(e/m,.5)**.7/mid).astype(np.float32))  # rubbing noises pulled down
        s.n=n
    def _read(s,a,cycles):
        t=np.interp(cycles,s.phase,np.arange(s.n))           # source sample at which the glass has turned that often
        assert cycles[-1]<s.phase[-1],'glass too short'
        return np.interp(t*UP,np.arange(len(a)),a).astype(np.float32)
    def play(s,hz,start,upper_db):
        """hz: array of wanted pitch per output sample. start: seconds into the even part."""
        c=np.interp(start*SR,np.arange(s.n),s.phase)+np.cumsum(np.asarray(hz,np.float64))/SR
        return s._read(s.tone,c), gain(s._read(s.upper,c),upper_db)

def ring(a,sec):
    """Loop of exactly sec seconds. The pitch fits a whole number of times, so a straight crossfade keeps the level."""
    n=int(sec*SR); x=len(a)-n; w=np.linspace(0,1,x); o=a[:n].copy(); o[:x]=a[:x]*w+a[n:n+x]*(1-w); return o
def ring_noise(a,sec):
    n=int(sec*SR); x=len(a)-n; w=np.linspace(0,np.pi/2,x); o=a[:n].copy(); o[:x]=a[:x]*np.sin(w)+a[n:n+x]*np.cos(w); return o
def held(G,hz,sec,start,upper_db):
    c=np.full(int((sec+.4)*SR),hz); t=G.play(c,start,-60)[0]; u=G.play(c,calmest(G,hz,sec,1,1)[0],upper_db)[1]; return ring(t,sec)+ring_noise(u,sec)
def calmest(G,hz,sec,n,voice=0):
    """The n starting points whose tone (voice 0) or upper voices (1) waver least (the finger sometimes nearly lets go, the pitch slips there)."""
    r=[]; need=(sec+.4)*hz/621
    for st in np.arange(0,G.n/SR-need-.3,.2):
        f=frames(ring(G.play(np.full(int((sec+.4)*SR),hz),st,0)[voice],sec),20 if voice==0 else 60); r.append((float(f.max()-f.min()),round(float(st),1)))
    r.sort(); pick=[]
    for w,st in r:
        if all(abs(st-q)>.8 for _,q in pick): pick.append((w,st))
        if len(pick)==n: break
    print('calmest at',hz,pick); return [q for _,q in pick]
def tile_eq(a,p):  # EQ of a loop without edges
    return eq(np.tile(a,3),p)[len(a):2*len(a)]

def to_lufs(name,a,target):
    save(WORK+name+'_tmp.wav',np.tile(a,3)*.3,24); l=loud(WORK+name+'_tmp.wav')['S']+10.458
    os.remove(WORK+name+'_tmp.wav'); return gain(a,target-l)

D4,A4=293.6,440.0  # D minor like the music
def light(G):
    # two low tones, 0.6 Hz apart: they rub three times in five seconds
    p=calmest(G,D4,5,2); s=held(G,D4,5,p[0],16)+gain(held(G,D4+.6,5,p[1],16),-14)
    s=tile_eq(s,[(120,-60),(200,0),(1500,0),(3000,-8),(5000,-30),(8000,-60)])
    yield 'light_search',to_lufs('light_search',s,-20)
    # one octave up, one tone, with its own octave in it for the wet, tight edge
    p=calmest(G,2*D4,2.5,1); o=calmest(G,4*D4,2.5,1); s=held(G,2*D4,2.5,p[0],24)+gain(held(G,4*D4,2.5,o[0],0),-15)
    s=tile_eq(s,[(300,-60),(450,0),(2500,0),(3000,-6),(3600,-40),(5000,-80)])
    yield 'light_seen',to_lufs('light_seen',s,-20)
    # two swells, D minor's A and C
    def swell(hz,start,up,down,dur):
        n=int(dur*SR); k=np.arange(n)/SR; t,u=G.play(np.full(n,hz),start,20)
        e=np.where(k<up,np.sin(np.pi/2*np.minimum(k/up,1))**2,np.exp(-np.maximum(k-up,0)/down))
        return fade(((t+u)*e).astype(np.float32),.001,.06)
    s=mix((swell(A4,2,.10,.075,.35),0,-1.5),(swell(A4*2**(3/12),11,.12,.085,.40),.42,0))
    yield 'light_suspicious',to_peak(eq(s,[(200,-60),(330,0),(3000,0),(6000,-30)]),-3)
    # from the pitch of light_seen down and out, the tone turns into breath
    n=int(.72*SR); k=np.arange(n)/SR; x=np.clip((k-.05)/.6,0,1)
    hz=2*D4*2**(-(10/12)*x**1.3)
    t,u=G.play(hz,4.0,22); o,_=G.play(2*hz,9.0,0)
    body=(t+u+gain(o,-15))*np.cos(np.pi/2*np.clip(k/.62,0,1))**1.6
    air=np.zeros(n,np.float32)
    for i,r in enumerate((.42,.5,.57,.66,.74,.85,.93)):      # many copies of the rubbing: no pitch is left
        air+=G.play(hz*r,1+i*1.3,0)[1]*(-1)**i
    air=eq(air,[(500,-60),(900,0),(1700,0),(3500,-22),(6000,-60)]); air*=(np.sin(np.pi*np.clip(k/.72,0,1)**.8)**2)
    air=gain(air,-23-rms(air))
    s=eq(body/np.abs(body).max(),[(2500,0),(4000,-20),(6000,-70)])+air
    yield 'light_lost',to_peak(fade(s,.003,.08),-3)

# ---------- the giant ----------
def dull_room(a,seconds,level):
    """A few early echoes and a short dark tail: somewhere big and wooden, high above. Made here, no recording."""
    r=np.random.default_rng(7); n=int(seconds*SR); k=np.arange(n)/SR
    h=r.standard_normal(n)*np.exp(-k*6.9/seconds)*np.clip(k/.03,0,1); h=eq(h.astype(np.float32),[(60,-40),(120,0),(500,0),(1500,-14),(4000,-50)])
    h/=np.sqrt((h**2).sum())
    for t,g in((.031,.5),(.053,-.4),(.083,.3)): h[int(t*SR)]+=g*.5
    m=len(a)+n; w=np.fft.irfft(np.fft.rfft(a,m)*np.fft.rfft(h,m),m).astype(np.float32)
    return mix((a,0,0),(w,0,level))
def even(a,strength,ms=.12):
    e=np.sqrt(smooth(np.asarray(a,np.float64)**2,ms)); m=np.percentile(e,75); return (a*np.maximum(e/m,.25)**-strength).astype(np.float32)
def shape(n,up,down):
    k=np.arange(n)/SR; L=n/SR
    return (np.sin(np.pi/2*np.clip(k/up,0,1))**2*np.sin(np.pi/2*np.clip((L-k)/down,0,1))**2).astype(np.float32)
def giant():
    door=load(842232,mono=True); rock=load(354094,mono=True)
    door=eq(door,[(45,-60),(80,0),(7000,0),(12000,-40)]); rock=eq(rock,[(45,-60),(90,0),(5000,0),(10000,-30)])
    def move(d0,d1,rate,s0,srate,up,down,stone_db,lift=5,whistle=None):
        w=speed(cut(door,d0,d1),rate); w=even(w,.7); n=len(w)
        s=speed(cut(rock,s0,s0+n/SR*srate+.05),srate)[:n]; s=even(s,.75,.2)
        e=shape(n,up,down); w=w*e; s=s*shape(n,up*.7,down*.8)
        w=gain(w,-20-rms(w)); s=gain(s,-20-rms(s)+stone_db)
        # laptop speakers: weight from below 200 Hz a little back, creak and strain between 300 and 2000 Hz forward
        a=eq(w+s,[(38,-60),(60,-2),(170,-2),(320,2),(480,lift-1.5),(620,lift-1.5),(800,lift),(1500,lift),(2000,lift-3),(3600,-16),(7000,-50)])
        if whistle: a=eq(a,[(whistle*.85,0),(whistle*.95,-8),(whistle*1.05,-8),(whistle*1.15,0)])  # a hinge whistle too near light_seen
        a=to_peak(dull_room(a,.7,-9),-3); return trim(a)
    # each from another stretch of the hinge; the latch at 2.6 s is never used
    yield 'giant_turn-1',move(.38,1.52,.55,9.7,.5,.35,.8,-7,whistle=615)
    yield 'giant_turn-2',move(1.12,2.5,.62,13.6,.5,.45,.9,-7)
    yield 'giant_turn-3',move(.02,1.08,.62,4.0,.55,.40,.6,-8)
    yield 'giant_sits',move(.50,1.62,.38,10.4,.38,.75,1.5,-4,lift=5)

# ---------- measuring ----------
def read(p):
    """The samples as they are. (dsp.load turns a mono file 3 dB down, because ffmpeg spreads it over two channels.)"""
    w=wave.open(p); a=np.frombuffer(w.readframes(w.getnframes()),'<i2'); assert w.getnchannels()==1 and w.getframerate()==SR; w.close(); return a.astype(np.float32)/32768
def trim(a,floor=-66):
    f=frames(a,10); k=np.nonzero(f>floor)[0]; return fade(a[k[0]*441:(k[-1]+1)*441],.003,.06)
def fundamental(a):
    n=max(len(a),SR)*4; p=np.abs(np.fft.rfft(a*np.hanning(len(a)),n)); f=np.fft.rfftfreq(n,1/SR); p[f<40]=0; return float(f[p.argmax()])
def above(a,hz):
    p=np.abs(np.fft.rfft(a))**2; f=np.fft.rfftfreq(len(a),1/SR); return round(float(10*np.log10(p[f>=hz].sum()/p.sum()+1e-12)),1)
def centroid(a):
    p=np.abs(np.fft.rfft(a))**2; f=np.fft.rfftfreq(len(a),1/SR); return round(float((p*f).sum()/p.sum()))

CUE={'light_search':'giant.light.search','light_seen':'giant.light.seen','light_suspicious':'giant.light.suspicious','light_lost':'giant.light.lost',
'giant_turn-1':'giant.turn.01','giant_turn-2':'giant.turn.02','giant_turn-3':'giant.turn.03','giant_sits':'giant.sits'}
CONCERN={'light_search':'nearly a pure tone: may read as electric; the 0.6 Hz rub moves the level by about 5 dB',
'light_seen':'-23 LUFS-S at the listener (mono on two speakers counts +3 dB); nearly a pure tone: check that it is not a siren at pitch 1.7; tiny ticks near 1.5 s about 40 dB below the tone',
'light_suspicious':'must not read as a phone or an alarm','light_lost':'needs its own source without the random pitch of Sounds.Play',
'giant_sits':'SPEC gives no level target, -16 dBFS peak is proposed so that it is heard over road and gorge on a laptop; is the swell truly without a hit'}
for i in(1,2,3): CONCERN['giant_turn-%d'%i]='SPEC gives no level target, -17 dBFS peak is proposed so that it is heard over road and gorge on a laptop; must not become a squeaky door; max distance is for the engine to set'
INFO={
'light_search':dict(trigger='always while the light is on, volume follows the distance to the light',spatial='3d',max_distance_m=45,target=-30,
  treatment='even part of the bowing, finger pulse levelled, slow drift removed, tape speed 0.47, second layer 0.6 Hz higher at -14 dB, dark'),
'light_seen':dict(trigger='while it sees you; engine raises pitch 1.0 to 1.7',spatial='player',max_distance_m=None,target=-26,
  treatment='same glass one octave above light_search, constant pitch, own octave added at -15 dB, nothing above 3.6 kHz'),
'light_suspicious':dict(trigger='LightState.Suspicious',spatial='player',max_distance_m=None,target=-20,
  treatment='two swells of the glass, A then C (+3 semitones), a gap between'),
'light_lost':dict(trigger='LightState.Lost; start pitch = current pitch of light_seen; stop at once if seen again',spatial='player',max_distance_m=None,target=-20,
  treatment='starts on the pitch of light_seen, bends down 10 semitones and fades into the rubbing noise of the same glass')}
for i in(1,2,3): INFO['giant_turn-%d'%i]=dict(trigger='the head turns far; choose a random take',spatial='3d',max_distance_m=None,target=-17,
  treatment='hinge 842232 slowed to 0.55-0.62, slow stone 354094 under it, latch cut away, 300 to 2000 Hz brought forward for small speakers, short dark synthetic room in the file')
INFO['giant_sits']=dict(trigger='the giant is in a new place',spatial='3d',max_distance_m=None,target=-16,
  treatment='lowest hinge strain at 0.38 speed with stone at 0.38, swells and dies away, no hit, 300 to 2000 Hz brought forward for small speakers, short dark synthetic room in the file')

if __name__=='__main__':
    os.makedirs(OUT,exist_ok=True); os.makedirs(WORK,exist_ok=True); man=[]
    from itertools import chain
    for name,a in chain(light(Glass()),giant()):
        p=OUT+name+'.wav'; save(p,a); b=read(p); i=INFO[name]; lp=name in('light_search','light_seen')
        if lp: save(WORK+name+'_x4.wav',np.tile(b,int(np.ceil(10/(len(b)/SR)))),24)
        L=loud(WORK+name+'_x4.wav' if lp else p); lev=L['S'] if lp else peak(b)
        f=frames(b,20); m=dict(cue=CUE[name],file=name+'.wav',sources=[447778] if 'light' in name else [842232,354094],kind='loop' if lp else 'oneshot',
          channels=1,seconds=round(len(b)/SR,3),peak_dbfs=round(float(peak(b)),1),lufs_s=L['S'] if lp else None,true_peak=L['TP'],
          rms_active=round(float(10*np.log10(np.mean(10**(f[f>f.max()-25]/10)))),1),runtime_gain_db=round(float(i['target']-lev),1),loop=lp,
          spatial=i['spatial'],max_distance_m=i['max_distance_m'],trigger=i['trigger'],treatment=i['treatment'],
          fundamental_hz=round(fundamental(b if lp else b[:int(.1*SR)] if name=='light_lost' else b),1),centroid_hz=centroid(b),concerns=CONCERN[name])
        man.append(m)
        e=frames(b,50); seam=''
        if lp:
            t=np.tile(b,2); q=frames(t[len(b)-SR//2:len(b)+SR//2],20); seam='seam step %.2f dB, sample jump %.4f vs max %.4f'%(np.abs(np.diff(q)).max(),abs(b[0]-b[-1]),np.abs(np.diff(b)).max())
        print(name,{k:m[k] for k in('seconds','peak_dbfs','lufs_s','true_peak','rms_active','runtime_gain_db','fundamental_hz','centroid_hz')},'>5k',above(b,5000),'>5k at 1.7',above(b,2941) if name=='light_seen' else '','>2.94k',above(b,2941),seam)
        print('   env',' '.join('%.0f'%v for v in e)); print('   ',spectrum(b))
        subprocess.run([FF,'-y','-v','error','-i',WORK+name+'_x4.wav' if lp else p,'-lavfi','aresample=16000,showspectrumpic=s=640x360:legend=1:scale=log:fscale=log:drange=80',WORK+name+'.png'])
    json.dump(man,open(HERE+'/manifest.json','w',encoding='utf8'),indent=1,ensure_ascii=False)
    subprocess.run([FF,'-y','-v','error']+[x for m in man for x in('-i',WORK+m['file'][:-4]+'.png')]+['-filter_complex',''.join('[%d]scale=800:420[v%d];'%(i,i) for i in range(8))+''.join('[v%d]'%i for i in range(8))+'xstack=inputs=8:layout=0_0|w0_0|0_h0|w0_h0|0_h0+h1|w0_h0+h1|0_h0+h1+h2|w0_h0+h1+h2',WORK+'all.png'])
