"""Extract a first-person forearm from the clothed side of each character."""
import numpy as np,struct
from collect import art
for key,side,lo,hi,x0,x1,z0,z1 in [
 ('schoolgirl-in-uniform',1,.496,.674,.155,.125,.025,0),
 ('baseball-player-character',-1,.552,.707,-.159,-.149,.035,-.042),
 ('man-in-varsity-jacket',1,.51,.685,.157,.13,.002,-.038),
 ('man-in-flannel-shirt',1,.583,.753,.13,.114,.001,-.039)]:
 with (art/(key+'.roommesh')).open('rb') as f:
  n,m=struct.unpack('<ii',f.read(8))
  a=np.fromfile(f,'f',8*n).reshape(-1,8);idx=np.fromfile(f,'i',m).reshape(-1,3)
 a[:,:3]/=a[:,1].max()
 t=(a[:,1]-lo)/(hi-lo)
 a[:,0]-=x0+(x1-x0)*t
 a[:,2]-=z0+(z1-z0)*t
 q=a[idx,:3].mean(1)
 keep=(q[:,1]>=lo)&(q[:,1]<hi)&(abs(q[:,0])<.033)&(abs(q[:,2])<.051)
 indices,inv=np.unique(idx[keep],return_inverse=True);v=a[indices].copy()
 v[:,1]=np.clip(t[indices],0,1)*.32
 v[:,[0,2]]*=1.77
 radius=np.linalg.norm(v[:,[0,2]],axis=1)
 v[:,[0,2]]*=np.minimum(1,(.034+v[:,1]*.13)/np.maximum(.001,radius))[:,None]
 (art/(key+'@arm.roommesh')).write_bytes(struct.pack('<ii',len(v),inv.size)+v.astype('<f4').tobytes()+inv.astype('<i4').tobytes())
