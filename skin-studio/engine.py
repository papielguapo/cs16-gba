"""Build-time only. Package the ARM code delta and linker addresses, never user models."""
import re, struct, hashlib, gzip, pathlib, sys
P=pathlib.Path
old=P(sys.argv[1]).read_bytes()
d=P(sys.argv[2])
new=(d/'cs16.gba').read_bytes()
assert len(old)==len(new)==33554432
assert hashlib.sha256(old).hexdigest()=='dc20d61934476b99237678f3330c5e3f8fded4e7dac221bb1a139d6d6b1ebb37'
m=(d/'cs16.map').read_text()
buf=bytearray(b'CSM1')
def put(v):buf.extend(struct.pack('<I',v))
for symbol in ('offsets','bounds','fallmeta','fallframes','clips','animblocks'):
    loc=re.search(r'^\s*([0-9a-f]+)\s+[0-9a-f]+\s+([0-9a-f]+)\s+\d+\s+'+symbol+r'$',m,re.M)
    off,size=int(loc[1],16)-0x8000000,int(loc[2],16)
    print(symbol,hex(off),size)
    assert 0<off<len(new)
    put(off)
    if symbol=='offsets':assert new[off:off+6912]==old[0x17884:0x17884+6912]
    if symbol=='clips':assert new[off:off+744]==old[0x1759c:0x1759c+744]
for a,z in [(0,0x30000),(0x1e50000,0x1e7cc30),(0x1ff9a00,len(new))]:
    put(a); put(z-a)
    buf.extend(x^y for x,y in zip(old[a:z],new[a:z]))
assert new[0x30000:0x1e50000]==old[0x30000:0x1e50000]
assert new[0x1e7cc30:0x1ff9a00]==old[0x1e7cc30:0x1ff9a00]
buf.extend(hashlib.sha256(new).digest())
P('Link4.engine').write_bytes(gzip.compress(buf,mtime=0))
