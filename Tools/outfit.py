"""Clothed character adaptations. Keep UVs and winding of the original meshes."""
import numpy as np,struct
from collect import art
def mesh(key):
 with (art/(key+'.roommesh')).open('rb') as f:
  n,m=struct.unpack('<ii',f.read(8))
  v=np.fromfile(f,'f',8*n).reshape(-1,8);idx=np.fromfile(f,'i',m).reshape(-1,3)
  v[:,:3]/=np.ptp(v[:,1])
 return v,idx
def save(key,v,idx):
 ids,rev=np.unique(idx,return_inverse=True)
 (art/(key+'.roommesh')).write_bytes(struct.pack('<ii',len(ids),rev.size)+v[ids].astype('<f4').tobytes()+rev.astype('<i4').tobytes())
key='baseball-player-character'
v,idx=mesh(key);c=v[idx,:3].mean(1)
keep=(c[:,1]>.856)&(abs(c[:,0])<.061)&(c[:,2]>-.081)
v[:,:3]-=[0,.867,-.018]
save(key+'@head',v,idx[keep])
key='female-bodybuilder-character'
v,idx=mesh(key);c=v[idx,:3].mean(1)
keep=(c[:,0]>.145)&(c[:,1]>.807)&(c[:,1]<.927)
# Fit the posed forearm along a neutral axis, wrist at zero.
u=np.clip((.925-v[:,1])/.117,0,1)
v[:,0]-=.166+.085*u-.009*u*u
v[:,2]-=.026-.043*u
v[:,1]=u*.258
rad=np.linalg.norm(v[:,[0,2]],axis=1)
v[:,[0,2]]*=np.minimum(2,(.035+.028*u)/np.maximum(rad,.001))[:,None]
v[:,4]*=-1
save(key+'@forearm',v,idx[keep][:,[0,2,1]])
for key in ['schoolgirl-in-uniform','man-in-varsity-jacket','man-in-flannel-shirt']:
 v,idx=mesh(key);c=v[idx,:3].mean(1);x=abs(c[:,0]);y=c[:,1]
 if key.startswith('school'):keep=(x>.122+(np.maximum(.59-y,0)*.092))&(y<.625)&(y>.404)
 elif key.startswith('man-in-v'):keep=(x>.12)&(y<.514)&(y>.38)
 else:keep=(x>.106)&(y<.632)&(y>.518)
 save(key+'@body',v,idx[~keep])
