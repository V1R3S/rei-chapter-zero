"""Shared read-only audio toolbox. Mono = 1-D array, stereo = (n,2) array, float32, SR = 44100.
Run: "C:/Program Files/Blender Foundation/Blender 5.3/5.3/python/bin/python.exe" your_script.py  (sys.path.insert(0,'C:/Dev/rei-chapter-zero/builds/audio/tools'))"""
import subprocess, re, os, json, wave
import numpy as np
SR=44100
FF=os.environ.get('FFMPEG','ffmpeg')
ROOT='C:/Dev/rei-chapter-zero/builds/audio'
SRC='C:/Dev/rei-chapter-zero/putintheirlocation'
def source(id):
    f=[x for x in os.listdir(SRC) if x.startswith(str(id)+'__')]
    assert len(f)==1,(id,f); return SRC+'/'+f[0]
def load(path_or_id, mono=False):
    """A Freesound id or a path. Returns 44.1 kHz float32."""
    p=source(path_or_id) if str(path_or_id).isdigit() else path_or_id
    r=subprocess.run([FF,'-v','error','-threads','2','-i',p,'-f','f32le','-ac','2','-ar',str(SR),'-'],capture_output=True,check=True).stdout
    a=np.frombuffer(r,np.float32).reshape(-1,2).copy()
    return a.mean(1) if mono else a
def to_mono(a): return a if a.ndim==1 else a.mean(1)
def cut(a,t0,t1): return a[int(t0*SR):int(t1*SR)].copy()
def db(x): return 20*np.log10(max(float(x),1e-9))
def gain(a,d): return a*10**(d/20)
def peak(a): return db(np.abs(a).max()) if len(a) else -180
def rms(a): return db(np.sqrt(np.mean(np.square(a,dtype=np.float64))))
def to_peak(a,d): return gain(a,d-peak(a))
def fade(a,i=0.002,o=0.01):
    a=a.copy(); n=min(int(i*SR),len(a)); m=min(int(o*SR),len(a))
    w=np.ones(len(a),np.float32)
    if n: w[:n]*=np.sin(np.linspace(0,np.pi/2,n))**2
    if m: w[-m:]*=np.cos(np.linspace(0,np.pi/2,m))**2
    return a*(w if a.ndim==1 else w[:,None])
def eq(a,points):
    """Zero-phase EQ. points: [(hz, db), ...], interpolated over log frequency. Low cut: (40,-60),(90,0)."""
    f=np.fft.rfftfreq(len(a)+SR//2,1/SR); hz=[max(p[0],1) for p in points]
    g=10**(np.interp(np.log10(np.maximum(f,1)),np.log10(hz),[p[1] for p in points])/20)
    n=len(a)+SR//2
    if a.ndim==1: return np.fft.irfft(np.fft.rfft(a,n)*g,n)[:len(a)].astype(np.float32)
    return np.stack([eq(a[:,c],points) for c in range(2)],1)
def speed(a,r):
    """Tape speed: r=2 is an octave higher and half as long."""
    n=int(len(a)/r); x=np.arange(n)*r
    if r>1: a=eq(a,[(20,0),(SR/2/r*0.92,0),(SR/2/r,-80)])
    f=lambda c:np.interp(x,np.arange(len(a)),c).astype(np.float32)
    return f(a) if a.ndim==1 else np.stack([f(a[:,0]),f(a[:,1])],1)
def glide_speed(a,curve):
    """Tape speed that changes: curve = array of rates per output sample."""
    x=np.cumsum(curve); x=x[x<len(a)-1]; f=lambda c:np.interp(x,np.arange(len(a)),c).astype(np.float32)
    return f(a) if a.ndim==1 else np.stack([f(a[:,0]),f(a[:,1])],1)
def filt(a,af):
    """Any ffmpeg audio filter chain, e.g. 'rubberband=pitch=0.8:tempo=0.5' or 'afftdn=nr=10'."""
    ch=1 if a.ndim==1 else 2
    r=subprocess.run([FF,'-v','error','-threads','2','-f','f32le','-ar',str(SR),'-ac',str(ch),'-i','-','-af',af,'-f','f32le','-ac',str(ch),'-ar',str(SR),'-'],input=np.asarray(a,np.float32).tobytes(),capture_output=True,check=True).stdout
    o=np.frombuffer(r,np.float32).copy(); return o if ch==1 else o.reshape(-1,2)
def mix(*parts):
    """mix((array, start_seconds, gain_db), ...)"""
    st=any(p[0].ndim==2 for p in parts); n=max(int(p[1]*SR)+len(p[0]) for p in parts)
    o=np.zeros((n,2) if st else n,np.float32)
    for a,t,g in parts:
        if st and a.ndim==1: a=np.stack([a,a],1)
        s=int(t*SR); o[s:s+len(a)]+=gain(a,g)
    return o
def loop(a,x=1.0):
    """Seamless loop: the last x seconds are crossfaded (equal power) into the start. The result is x seconds shorter."""
    n=int(x*SR); w=np.sin(np.linspace(0,np.pi/2,n)); v=np.cos(np.linspace(0,np.pi/2,n))
    if a.ndim==2: w=w[:,None]; v=v[:,None]
    o=a[:-n].copy(); o[:n]=a[:n]*w+a[-n:]*v; return o.astype(np.float32)
def frames(a,ms=50):
    n=int(SR*ms/1000); m=to_mono(a); k=len(m)//n
    return 10*np.log10(np.mean(np.square(m[:k*n].reshape(k,n),dtype=np.float64),1)+1e-12)
def spectrum(a,bands=(31,63,125,250,500,1000,2000,4000,8000,16000)):
    m=to_mono(a); p=np.abs(np.fft.rfft(m))**2; f=np.fft.rfftfreq(len(m),1/SR)
    return {b:round(float(10*np.log10(p[(f>=b/1.414)&(f<b*1.414)].sum()/(len(m)**2/2)+1e-15)),1) for b in bands}
def save(path,a,bits=16):
    """bits 16 = delivery (dithered), 24 = intermediate."""
    os.makedirs(os.path.dirname(path),exist_ok=True); a=np.asarray(a,np.float64); a=a-a.mean(0)*(1 if len(a)>SR else 0)
    assert np.abs(a).max()<0.999,('clips',path); ch=1 if a.ndim==1 else 2; w=wave.open(path,'wb'); w.setnchannels(ch); w.setsampwidth(bits//8); w.setframerate(SR)
    if bits==16:
        r=np.random.default_rng(1); q=np.round(a*32767+r.random(a.shape)-r.random(a.shape)).astype('<i2').tobytes()
    else:
        q=(np.round(a*8388607).astype('<i4').reshape(-1,1).view('u1').reshape(-1,4)[:,:3]).tobytes()
    w.writeframes(q); w.close()
def loud(path):
    """Integrated, max short-term, max momentary LUFS, true peak of a file (ffmpeg ebur128)."""
    t=subprocess.run([FF,'-hide_banner','-nostats','-threads','2','-i',path,'-af','ebur128=peak=true','-f','null','-'],capture_output=True,text=True,errors='replace').stderr
    g=lambda k:[float(x) for x in re.findall(k+r':\s*(-?[\d.]+|-inf|nan)',t) if x not in('nan',)]
    S=[s for s in g(' S') if s>-120]; M=[s for s in g(' M') if s>-120]; I=g(' I'); P=re.findall(r'Peak:\s*(-?[\d.]+)',t)
    return dict(I=I[-1] if I else None,S=max(S) if S else None,M=max(M) if M else None,TP=float(P[-1]) if P else None)
