"""Threats and events. Builds out/*.wav, manifest.json and pictures in work/ from the raw recordings."""
import sys
sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools')
from dsp import *
HERE=ROOT+'/audio-production/threats'; MAN=[]

def curve(n,pts,exp=True):
    """Envelope from (seconds, dB) points."""
    return (10**(np.interp(np.arange(n)/SR,[p[0] for p in pts],[p[1] for p in pts])/20)).astype(np.float32)
def shape(a,pts): return a*curve(len(a),pts)
def start(a,below=26,pre=0.002):
    """Cut everything before the first moment that is louder than peak - below."""
    i=int(np.argmax(np.abs(a)>np.abs(a).max()*10**(-below/20))); return a[max(0,i-int(pre*SR)):]
def soft(a,ceil):
    """Rounds single spikes above ceil (dBFS) with tanh."""
    c=10**(ceil/20); return (np.tanh(a/c)*c).astype(np.float32)
def pad(a,s): n=int(s*SR); return a[:n] if len(a)>=n else np.concatenate([a,np.zeros(n-len(a),np.float32)])

def rd(f):
    """Our own mono file, exact. (load() returns mono files 3 dB too quiet: ffmpeg spreads mono to stereo at -3 dB.)"""
    w=wave.open(f,'rb'); return (np.frombuffer(w.readframes(w.getnframes()),'<i2')/32768).astype(np.float32)

def loudest(a,lo=300,hi=20000):
    """dB of the loudest 0.1 s inside a band: what a laptop speaker gets."""
    n=int(.1*SR); b=np.pad(eq(a,[(lo*.93,-80),(lo,0),(hi,0)]),(n,n)).astype(np.float64); w=np.hanning(n)**2/.375
    return 10*np.log10(max(np.mean(np.square(b[i:i+n])*w) for i in range(0,len(b)-n,110))+1e-12)
def solve(f,lo,hi):
    """x with f(x)=0 for a rising f."""
    for _ in range(18):
        m=(lo+hi)/2
        if f(m)<0: lo=m
        else: hi=m
    return (lo+hi)/2

def put(name,cue,a,src,target,trigger,treat,concern='',spatial='3d',dist=None,pk=-3.0):
    a=to_peak(np.asarray(a,np.float32),pk); f=f'{HERE}/out/{name}.wav'; save(f,a); L=loud(f); b=rd(f)
    fr=frames(b,10); act=b[:len(fr)*441].reshape(-1,441)[fr>fr.max()-30]
    MAN.append(dict(cue=cue,file=name+'.wav',sources=src,kind='oneshot',channels=1,seconds=round(len(b)/SR,3),peak_dbfs=round(peak(b),2),
      lufs_s=None,true_peak=L['TP'],rms_active=round(rms(act),1),runtime_gain_db=round(target-(-3.0),1),loop=False,spatial=spatial,max_distance_m=dist,
      trigger=trigger,treatment=treat,concerns=concern))

# 1 follower step: three real impacts of the same foot, the board and room behind them closed away
raw=load(202106,True)
STEP=[(30,-60),(70,-30),(110,-8),(160,3),(260,7),(500,6),(800,0),(1500,-8),(3000,-22),(6000,-45)]
steps=[]
for t0,t1 in ((0.440,0.86),(1.112,1.52),(1.755,2.17)):
    a=start(eq(cut(raw,t0,t1),STEP),22)
    steps.append(pad(fade(shape(a,[(0,0),(0.05,0),(0.10,-10),(0.16,-24),(0.24,-40),(0.33,-70)]),0.002,0.04),0.35))
def body(a,x): return soft(to_peak(eq(a,[(230,0),(330,x),(900,x),(1300,0)]),0),-4)
MID=-2.0                            # the part over 300 Hz lies this far under the whole step, in all three
steps=[body(a,solve(lambda x:loudest(body(a,x))-loudest(body(a,x),30)-MID,-6,18)) for a in steps]
steps=[fade(a,0.002,0.04) for a in steps]
weight=[loudest(to_peak(a,0)) for a in steps]; low=min(weight)
for i,a in enumerate(steps):
    put(f'follower_step-{i+1}',f'threats.follower.step.{i+1:02}',a,[202106],-15,'every 1.1 m of real follower movement, never the same version twice in a row',
        pk=-3+max(-2,low-weight[i]),treat='one impact of three different ones in the recording; rumble under 110 Hz out, 160 to 900 Hz lifted, the part from 330 to 900 Hz set per take so that all three hold the same share over 300 Hz; room closed by an envelope, silent at 0.35 s; same strength over 300 Hz, so peaks may differ',concern='',dist=25)

# 2 follower stands: a board flex that breaks off on its last crack
raw=load(248258,True)
STAND=[(60,-50),(120,-8),(200,0),(450,5),(900,7),(1800,6),(3000,1),(5000,-14),(9000,-40)]
BODY=-12.0                          # loudest 0.1 s over 300 Hz at 0 dB peak, the same for all three
for i,(t0,t1) in enumerate(((0.335,0.468),(0.800,0.967),(1.850,2.028))):
    a=start(eq(speed(cut(raw,t0,t1+.03),0.85),STAND),24)
    a=to_peak(a,0); over=max(0,min(2,loudest(a)-BODY)); print('stands',i+1,'before rounding',round(loudest(a),1)); a=to_peak(eq(soft(a,-solve(lambda x:loudest(to_peak(soft(a,-x),0))-BODY,0,30)),[(50,-60),(110,0)]),0)     # rounds the cracks until the wood between them is heard
    a=pad(fade(a,0.002,0.022),len(a)/SR+0.02)
    put(f'follower_stands-{i+1}',f'threats.follower.stands.{i+1:02}',a,[248258],-19,'the player looks at the follower and it stops; stop every other follower sound',
        'one creak, 15 percent slower and lower, cut right after its last crack (22 ms fade), then silence; 450 to 2000 Hz lifted, cracks rounded until all three takes are equally strong over 300 Hz','',dist=25,pk=-3-over)

# 3 follower very near: dry cloth, once
a=eq(cut(load(850705,True),1.42,4.50),[(90,-60),(180,-12),(350,0),(3000,0),(6000,-5),(10000,-14),(16000,-30)])
a=soft(to_peak(a,0),-6)
put('follower_near','threats.follower.near',fade(a[:3*SR],0.25,0.7),[850705],-27,'once when the follower comes closer than about 4 m; again only after it was farther than 8 m',
    'loudest stretch of the recording, handling rumble out, top softened, slow fade in and out','slow attack on purpose; no target in the specification, -27 dBFS peak chosen (nearly silent)',dist=6)

# 4 caught: soft thump, then the shutter closes
th=eq(load(841274,True),[(35,-60),(60,-16),(95,-3),(160,3),(400,3),(800,-2),(1600,-14),(4000,-34),(8000,-60)])
th=shape(fade(start(th,30),0.006,0.05),[(0,0),(0.07,0),(0.16,-10),(0.28,-34),(0.34,-60)])
sh=eq(cut(load(444793,True),11.93,12.50),[(60,-50),(110,-6),(200,0),(500,4),(1200,3),(2500,-4),(5000,-16),(9000,-40)])
sh=shape(fade(sh,0.05,0.12),[(0,0),(0.18,0),(0.26,-3),(0.40,-22),(0.5,-60)])
k=0.185-0.02            # the clunk sits at 0.18 s in the cut
put('caught','threats.caught',pad(mix((to_peak(th,-3),0,0),(soft(to_peak(sh,-3),-5),0.02,0)),0.7),[841274,444793],-13,'the light or the follower has you; stop light_seen and all follower sounds at once',
    'thump without sub bass (no boom), 0.2 s later the shutter slides shut and clunks; clunk rounded, all gone at 0.6 s','two events must read as one gesture',spatial='player')

# 5 a house goes dark: a clink that sinks and is cut short
a=load(560298,True); a=start(cut(a,0.535,1.10),24); a=eq(a,[(400,-60),(700,-10),(1000,0),(3500,0),(5000,-9),(9000,-24),(14000,-50)])
r=np.interp(np.arange(SR)/SR,[0,0.05,0.45,0.9],[0.74,0.70,0.44,0.36])
a=glide_speed(a,r); a=pad(shape(a,[(0,0),(0.12,0),(0.40,-10),(0.62,-24),(0.78,-60)]),0.9)
put('house_dies','threats.house_dies',fade(a,0.003,0.1),[560298],-19,'one of the eight lights goes out; at that window, about 0.8 s after caught',
    'clink slowed from 0.74 to about 0.4 of its speed so its pitch sinks about an octave; top dulled; closed at 0.75 s','must not be mistaken for the giant light: listen to both one after the other',dist=80)

# 6 night won: one low bell on D
a=eq(cut(load(554655,True),0.2,8.0),[(50,-60),(100,-6),(140,0),(700,0),(1200,-8),(2200,-26),(4000,-50)])
a=speed(a,146.83/174.4); a=start(a,9,0.02)[:6*SR]          # exactly at the strike, not at the noise before it
a=shape(a,[(0,-18),(0.05,-3),(0.10,0),(1.0,-1),(3.0,-9),(4.6,-24),(5.6,-46),(6,-70)])
put('night_won','threats.night_won',fade(a,0.03,0.3),[554655],-18,'the last light is gone: everything else stops, about 0.4 s of silence, then this',
    'one stroke lowered from F3 to D3 (home note of the music), strike softened over 0.1 s, top dulled, own decay pulled down to silence at 6 s','',spatial='2d')

# 7 gate falls: weight, then dust
g=eq(cut(load(322192,True),4.955,5.75),[(35,-60),(65,-14),(100,0),(160,8),(350,10),(600,5),(1000,-6),(2000,-20),(4000,-40),(8000,-60)])
g=shape(fade(start(g,24),0.003,0.05),[(0,0),(0.08,0),(0.2,-8),(0.4,-26),(0.6,-60)])
d=eq(cut(load(481075,True),2.0,2.75),[(300,-60),(700,-8),(1200,0),(4000,0),(7000,-10),(12000,-30)])
d=shape(fade(d,0.12,0.4),[(0,0),(0.75,-8)])
put('gate_falls','threats.gate_falls',pad(mix((soft(to_peak(g,0),-4),0,0),(to_peak(d,-3),0.13,-21)),0.9),[322192,481075],-17,'the door behind you falls shut, on the frame it touches the ground',
    'the closing weight only; metal latch and everything above 1 kHz taken away, 160 to 600 Hz lifted; cloth grit as settling dust','the latch was recorded together with the wood and is only dulled, not removed',dist=40)

# 8 gate opens: wood over stone, then air
w=eq(speed(cut(load(788015,True),0.25,1.18),0.9),[(70,-50),(130,-3),(350,0),(480,-7),(650,-5),(1000,2),(2500,-3),(5000,-14),(9000,-34)])
w=shape(fade(w,0.02,0.2),[(0,6),(0.12,4),(0.17,-9),(0.21,-21),(0.29,-20),(0.33,-1),(0.42,8),(1.0,8)])
s=eq(cut(load(354094,True),14.55,15.65),[(120,-60),(250,-6),(500,0),(2000,-4),(4000,-16),(8000,-40)])
v=eq(cut(load(528944,True),4.6,5.8),[(90,-60),(180,-6),(300,0),(1500,0),(4000,-14),(8000,-40)])
put('gate_opens','threats.gate_opens',pad(mix((soft(to_peak(w,-3),-12),0,9),(fade(to_peak(s,-3),0.15,0.5)[:int(1.05*SR)],0.03,-15),(fade(to_peak(v,-3),0.6,0.45),0,-17)),1.2),[788015,354094,528944],-17,'the door in front of you starts to go up; bring in the air of the next place over the second half',
    'wooden gate a little slower, its groan at 500 Hz held back; stone scrape 15 dB and wind 17 dB below it, wind rises as the gap opens','no rope in the sources',dist=40)

# 9 feather: D5 F5 A5 D6. The pack has F sharp only, so F is that note one semitone lower
def note(id,rate=1.0): return start(speed(load(id,True),rate) if rate!=1 else load(id,True),26)
F=698.46/740.2; n=[note(70181),note(70173,F),note(70173,880/740.2),note(70182)]     # the A of the pack (70175) is a loud knock with almost no tone: 24 dB apart, so A comes from the clean F sharp too
parts=[]
for i,(a,t,l) in enumerate(zip(n,(0,.27,.54,.83),(0,0,0,0))):
    a=eq(a,[(150,-50),(350,-6),(550,0),(3000,0),(6000,-6),(12000,-16)])
    top=eq(a,[(2400,-60),(3000,0)]); a=a-top+shape(top,[(0,0),(0.06,-3),(0.2,-24),(0.3,-40)])     # ticks of the mechanism later in each recording
    a=pad(a,1.6-t); z=(587.33,698.46,880,1174.66)[i]; tone=eq(a,[(z*.9,-80),(z*.95,0),(z*1.05,0),(z*1.1,-80)]); q=peak(cut(tone,.02,.25)); print('note',i,'tone under its attack',round(peak(a)-q,1))
    a=soft(gain(a,-9-q),-7)          # equal by the tone, not by the knock of the comb
    parts.append((fade(a,0.004,0.45 if i==3 else 0.5),t,l))
put('feather','threats.feather',fade(mix(*parts),0.003,0.35),[70181,70173,70182],-19,'you take the golden feather; duck the music for 1.6 s',
    'D5 F5 A5 D6 from single notes of the folkman music box; both D untouched (within 4 cents), F and A are the F sharp sample one semitone lower and three higher; all four set to the same level by their tone, knock of the comb rounded','',spatial='player')

json.dump(MAN,open(HERE+'/manifest.json','w'),indent=1)

# proof: measured numbers and pictures
os.makedirs(HERE+'/work',exist_ok=True); names=[m['file'][:-4] for m in MAN]
for m in MAN:
    b=rd(f"{HERE}/out/{m['file']}"); f10=np.maximum(frames(b,10),-99); k=np.abs(b)>np.abs(b).max()*10**(-26/20)
    hp=eq(b,[(150,-60),(200,0)])
    print(m['file'],m['seconds'],'s pk',m['peak_dbfs'],'TP',m['true_peak'],'rms',m['rms_active'],'gain',m['runtime_gain_db'],'onset ms',round(np.argmax(k)/SR*1000,1),'end dB',round(rms(b[-441:])),'dc %.5f'%b.mean(),'loss<200Hz %.1f'%(rms(hp)-rms(b)))
    print('   ',spectrum(b)); print('   ',' '.join('%d'%x for x in f10[:: 1 if len(f10)<130 else 10]))
for s,g in enumerate((names[:4],names[4:7],names[7:10],names[10:])):
    a=[]; 
    for x in g: a+=['-i',f'{HERE}/out/{x}.wav']
    fc=''.join(f'[{i}]aresample=12000,showspectrumpic=s=900x220:legend=1:drange=80[p{i}];' for i in range(len(g)))+''.join(f'[p{i}]' for i in range(len(g)))+f'vstack=inputs={len(g)}'
    subprocess.run([FF,'-v','error','-y','-threads','2']+a+['-filter_complex',fc,f'{HERE}/work/sheet{s+1}.png'],check=True)
