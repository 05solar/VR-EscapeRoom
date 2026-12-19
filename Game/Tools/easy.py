"""Build the Easy tailoring pattern in metres, facing +Z. Input files are read-only."""
import json, struct, re
from pathlib import Path
from math import sin,cos,pi
import numpy as np
from scipy.spatial import cKDTree
from scipy.spatial.transform import Rotation as R
root=Path(__file__).resolve().parents[1]
out=root/'Characters'/'Easy'
out.mkdir(parents=True,exist_ok=True)
src=root/'ArtSources'/'b8de3373addd4decac40400ee96c62e0.glb'
def load(path):
 data=path.read_bytes()
 size=struct.unpack_from('<I',data,12)[0]
 d=json.loads(data[20:20+size])
 def access(i):
  a=d['accessors'][i];v=d['bufferViews'][a['bufferView']]
  w=dict(SCALAR=1,VEC2=2,VEC3=3,VEC4=4,MAT4=16)[a['type']]
  ty=np.dtype({5126:'f',5125:'I',5123:'H',5121:'B'}[a['componentType']])
  return np.ndarray((a['count'],w),ty,buffer=data,offset=28+size+v.get('byteOffset',0)+a.get('byteOffset',0),strides=(v.get('byteStride',w*ty.itemsize),ty.itemsize)).copy()
 return d,access
d,A=load(src)
skin=d['skins'][0];idx=skin['joints']
J=np.linalg.inv(A(skin['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1))[:,:3,3]
names=[d['nodes'][i]['name'].split(':')[-1].split('_0')[0] for i in idx]
parent=[next((k for k,j in enumerate(idx) if i in d['nodes'][j].get('children',[])),-1) for i in idx]
def read(i):
 m=d['meshes'][i]['primitives'][0];a=m['attributes']
 v=A(a['POSITION']).astype(float);tri=A(m['indices']).astype(int).reshape(-1,3)
 w=np.zeros((len(v),len(names)))
 np.add.at(w,(np.arange(len(v))[:,None],A(a['JOINTS_0'])),A(a['WEIGHTS_0']))
 return v,tri,w
v,f,w=read(0);eyes,ef,ew=read(1)
if __name__=='__main__' and 'inspect' in __import__('sys').argv:
 print(list(zip(names[:34],np.round(J[:34],3).tolist())),J[-12:].round(3))
 print('body',v.min(0),v.max(0),'eyes',eyes.mean(0),'weights',w.sum(1).min())
 for h in np.arange(0,5.12,.19):
  q=v[np.abs(v[:,1]-h)<.095]
  if len(q): print(round(h,2),q.min(0).round(3),q.max(0).round(3))
 quit()


# Keep the source Mixamo joint hierarchy and skin. Remove unused export end stubs.
valid=np.flatnonzero(np.linalg.norm(J,axis=1)>1e-6)
parent=[list(valid).index(parent[i]) if parent[i] in valid else -1 for i in valid]
names=[names[i] for i in valid];N=names.index
J=J[valid].astype(float);w=w[:,valid];ew=ew[:,valid]
assert np.allclose(w.sum(1),1)
f=f[:,[0,2,1]];ef=ef[:,[0,2,1]]
def smooth(a,b,x):
 t=np.clip((x-a)/(b-a),0.,1.)
 return t*t*(3-2*t)
def normalize(a):
 a=a*[-.363,.363,.363]+[0,.038,.025]
 h=a[:,1];x=abs(a[:,0])
 shoulders=smooth(1.21,1.48,h)*(1-smooth(1.58,1.68,h))
 a[:,0]*=1+.13*(1-smooth(1.59,1.69,h))*(1-smooth(.19,.4,x))+.08*shoulders*(1-smooth(.25,.4,x))
 a[:,0]+=np.sign(a[:,0])*.052*smooth(.19,.40,x)*smooth(1.22,1.33,h)
 a[:,2]*=1+.12*smooth(.55,1.13,h)*(1-smooth(1.59,1.69,h))
 return a
J=normalize(J);v=normalize(v);eyes=normalize(eyes)
# Set neutral arm angle on both sides. Increase muscle volume around the limb centreline.
for s,side in [(-1,'Left'),(1,'Right')]:
 arm,elbow,hand=[N(side+k) for k in ['Arm','ForeArm','Hand']]
 take=np.array([n.startswith(side+'Hand') or n in [side+'ForeArm',side+'Arm'] for n in names])
 pivot=J[arm].copy();mat=R.from_euler('z',-s*68,degrees=True).as_matrix()
 amount=w[:,take].sum(1)
 amount=np.maximum(amount,smooth(.175,.32,s*v[:,0])*smooth(1.32,1.42,v[:,1]))
 for a,m in [(v,amount),(J,take.astype(float))]:
  axis=s*a[:,0]
  gain=(.27-.15*smooth(.51,.74,axis))*smooth(.214,.3,axis)
  center=np.column_stack([a[:,0]]+[np.interp(axis,s*J[[arm,elbow,hand],0],J[[arm,elbow,hand],i]) for i in [1,2]])
  big=a+(a-center)*gain[:,None]
  big+=(big-J[hand])*(.05*smooth(.71,.805,axis))[:,None]
  a+=(((big-pivot)@mat.T+pivot)-a)*m[:,None]
def texmesh(n):
 with (root/'Assets/Resources/Art'/(n+'.roommesh')).open('rb') as fp:
  nv,ni=struct.unpack('<ii',fp.read(8)); pts=np.fromfile(fp,'f',nv*8).reshape(nv,8)
  pts[:,:3]/=np.ptp(pts[:,1])
  return pts[:,:3].astype(float),np.fromfile(fp,'i',ni).reshape(-1,3),pts[:,6:]
if 'fit' in __import__('sys').argv:
 for n,j in zip(names,J):
  if not n.startswith('Left'):print(n,j.round(4))
 print('eyes',eyes.min(0),eyes.max(0))
 for h in np.arange(.54,1.91,.04):
  a=v[np.abs(v[:,1]-h)<.023];a=a[a[:,0]>=0]
  if not len(a):continue
  for p in [a[a[:,0]<.236],a[a[:,0]>=.236]]:
   if len(p):print('%.2f'%h,p.min(0)[[0,2]].round(3),p.max(0)[[0,2]].round(3),end=' ')
  print()
 for n in ['man-in-varsity-jacket','schoolgirl-in-uniform']:
  u,_,_=texmesh(n)
  for p in ([u[u[:,1]<.06]] if n.startswith("man") else [u[u[:,1]>h] for h in [.856,.92,.97]]):print(n,p.min(0).round(3),p.max(0).round(3))
 quit()


# Straighten wrist in bind pose so the palm axis runs through the middle knuckle.
for side in ['Right','Left']:
 k=N(side+'Hand');take=np.array([n.startswith(side+'Hand') for n in names])
 wrist=J[k].copy()
 for a,amt in [(v,w[:,take].sum(1)),(J,take.astype(float))]:
  p=a-wrist
  a+=(R.from_euler('x',24,degrees=True).apply(p)*[.96,.84,.83]-p)*amt[:,None]
# Four drape controls share the hip axis, avoiding a split in the centre panel.
for side in ['Left','Right','Front','Back']:
 names.append('Pleat'+side);parent.append(N('Hips'))
 J=np.vstack([J,[( -.10 if side=='Left' else .10 if side=='Right' else 0),1.036,.007]])
w=np.pad(w,[(0,0),(0,4)]);ew=np.pad(ew,[(0,0),(0,4)])
tree=cKDTree(v)
def transfer(p):
 dist,ids=tree.query(p,5)
 blend=(dist+.002)**-2;blend/=blend.sum(1,keepdims=True)
 return np.einsum('ij,ijk->ik',blend,w[ids])
def fixed(n,num):
 weights=np.zeros((num,len(names)));weights[:,N(n)]=1;return weights
palette=dict(Skin='ba805f',Sclera='e5dcd2',Iris='493328',Pupil='191419',Brows='392625',Lips='935346',Hair='342322',Shirt='f4f3ef',Fold='dbdede',Seam='a2acb7',Button='efe4c8',Knit='1b2d48',Rib='14223a',Piping='c9c1a6',Stripe='8b3947',Flannel='92949a',Wool='555860',Hem='555865',Sneaker='e9e6e1',Sock='f4f2eb')
parts={}
def add(n,mat,p,t,weights=None,uv=None):
 p=np.asarray(p);t=np.asarray(t).reshape(-1,3)
 if not len(t):raise Exception(n)
 ids,tri=np.unique(t,return_inverse=True);p=p[ids]
 wt=transfer(p) if weights is None else fixed(weights,len(p)) if isinstance(weights,str) else weights[ids]
 wt=np.maximum(wt,0)
 keep=np.argsort(-wt,axis=1)[:,:4]; wt=np.take_along_axis(wt,keep,axis=1);wt/=wt.sum(1,keepdims=True)
 assert np.isfinite(wt).all()
 parts[n]=dict(mat=mat,v=p,t=tri.reshape(-1,3),idx=keep,w=wt,uv=uv[ids] if uv is not None else np.zeros((len(p),2)))
def grid(pts,wrap=True):
 h,l,_=np.shape(pts);t=[]
 for j in range(h-1):
  for k in range(l if wrap else l-1):
   a=j*l+k;b=j*l+(k+1)%l;t.extend([[a,b,b+l],[a,b+l,a+l]])
 return np.asarray(pts).reshape(-1,3),np.asarray(t)
def tube(n,mat,rows,weights=None,steps=48,detail=None,exp=1.0):
 pts=[]
 for j,(y,x,z,rx,rz) in enumerate(rows):
  row=[]
  for a in np.arange(steps)*2*pi/steps:
   u,b=sin(a),cos(a)
   c=[x+rx*np.sign(u)*abs(u)**exp,y,z+rz*np.sign(b)*abs(b)**exp]
   row.append(detail(c,a,j) if detail else c)
  pts.append(row)
 p,t=grid(pts);add(n,mat,p,t,weights(p) if callable(weights) else weights)
def oval(n,m,pos,dims,bone,steps=18):
 x,y,z=pos;rx,ry,rz=dims
 tube(n,m,[(y+ry*sin(a),x,z,rx*cos(a),rz*cos(a)) for a in np.linspace(-pi/2,pi/2,11)],bone,steps)
def patch(n,m,p,weights):
 q,t=grid(p,False);add(n,m,q,t,weights)
# Keep an intact weighted body in Blender. Occluded faces stay out of the game.
add('Body_SourceFit','Skin',v,f,w)
c=v[f].mean(1);y=c[:,1];x=abs(c[:,0])
add('Neck_Face','Skin',v,f[(y>1.596)&(x<.125)],w)
for s,side in [(-1,'Left'),(1,'Right')]:
 mask=(s*c[:,0]>.212)&(y>0.77)&(y<1.245)&(w[f,N(side+'ForeArm')].mean(1)+w[f,N(side+'Hand'):N(side+'Hand')+16].sum(-1).mean(1)>.2)
 limb=v.copy()
 mid=J[N(side+'Hand')];ax=J[N(side+'ForeArm')]-mid
 frac=np.clip((v[:,1]-mid[1])/ax[1],0,1)
 limb+=(limb-mid-frac[:,None]*ax)*(.18*smooth(.02,.39,frac)*(1-smooth(.55,.78,frac)))[:,None]
 add(side+'_Arm','Skin',limb,f[mask],w)
 add(side+'_Leg','Skin',v,f[(c[:,0]*s>0)&(y>.118)&(y<.625)&(x<.225)],w)
 # Original eyes and small iris, brow and mouth details.
 oval('Eye'+side,'Sclera',(s*.0335,1.773,.068),(.019,.015,.019),'Head')
 oval('Iris'+side,'Iris',(s*.0335,1.773,.086),(.0078,.0085,.0025),'Head')
 oval('Pupil'+side,'Pupil',(s*.0335,1.773,.088),(.004,.005,.0014),'Head')
 oval('Light'+side,'Shirt',(s*.0335-.002,1.776,.089),(.0016,.0016,.001),'Head',10)
 pts=[]
 for k in range(3):
  row=[]
  for j in range(11):
   u=j/10 if s==1 else 1-j/10
   X=.012+.046*u;Y=1.795+.005*sin(u*pi)-.004*u+(k-1)*(.004-.002*u)
   q=v[(abs(abs(v[:,0])-X)<.006)&(abs(v[:,1]-Y)<.007)]
   row.append([s*X,Y,q[:,2].max()+.0015])
  pts.append(row)
 patch('Brow'+side,'Brows',pts,'Head')
# Refit hair from the existing school uniform texture and retain the varsity sneakers.
a,t,uv=texmesh('schoolgirl-in-uniform')
from PIL import Image
im=np.asarray(Image.open(root/'Assets/Resources/Art/schoolgirl-in-uniform_Diffuse.jpg'))
rgb=im[((1-uv[:,1])*(im.shape[0]-1)).astype(int),(uv[:,0]*(im.shape[1]-1)).astype(int)].astype(float)[t].mean(1)
cc=a[t].mean(1);sel=(cc[:,1]>.842)&((cc[:,1]>.948)|((rgb.mean(1)<97)&(cc[:,2]<.087)&((cc[:,2]<.046)|(abs(cc[:,0])>.047)|(cc[:,1]>.925))))
hair=(a-[0,1,.031])*[1.92,1.92,1.94]+[0,1.929,-.009]
# Preserve the complete fringe silhouette. Its material darkens the source hairline.
hair[:,0]*=.965
hair[:,2]-=.011
hair[:,2]+=smooth(1.78,1.83,hair[:,1])*.014
add('School_Hair','Hair',hair,t[sel],'Head',uv)
# Hairline fitted under the parted fringe, including the temples and nape.
palette['Roots']='392821'
def hairline(c,a,j):
 h=c[1];base=1.683+.130*smooth(-.16,.89,cos(a))
 c[1]=base+(h-1.691)/(1.924-1.691)*(1.924-base)
 top=smooth(1.817,1.93,c[1])
 c[0]=.106*sin(a)*(1-top**1.95)
 c[2]=-.003+.13*cos(a)*(1-top**1.95)
 return c
tube('Hairline','Roots',[(h,0,0,.1,.111) for h in np.linspace(1.691,1.929,16)],'Head',48,hairline)
# Use a subtly darker lip line at the mouth opening.
lip=[]
for dy in [-.0016,.0016]:
 line=[]
 for x in np.linspace(-.027,.027,16):
  y=1.699+dy-.002*(abs(x)/.027)
  q=v[(abs(v[:,0]-x)<.005)&(abs(v[:,1]-y)<.005)]
  if len(q):line.append([x,y,q[:,2].max()+.0006])
  else:line.append([x,y,.109])
 lip.append(line)
patch('Mouth','Lips',lip,'Head')
a,t,uv=texmesh('man-in-varsity-jacket');cc=a[t].mean(1)
for s,side in [(-1,'Left'),(1,'Right')]:
 shoe=(a-[s*.072,0,-.008])*[1.86,2.,1.91]+[s*.108,0,-.009]
 sel=(cc[:,0]*s>0)&(cc[:,1]<.061)
 add(side+'Trainer','Sneaker',shoe,t[sel],side+'Foot',uv)
 for k in range(5):
  z=.016+.019*k
  toe=shoe[(shoe[:,0]*s>0)&(abs(shoe[:,2]-z)<.009)&(shoe[:,1]<.121)&(abs(shoe[:,0]-s*.115)<.038)]
  if len(toe):oval(side+'Laces'+str(k),'Seam',(s*(.116+.003*k),toe[:,1].max()+.001,z),(.036,.004,.004),side+'Foot',12)
 tube(side+'Socks','Sock',[(h,s*.11,z,r,r*1.16) for h,z,r in [(.07,-.021,.043),(.12,-.022,.052),(.18,-.022,.057),(.206,-.022,.058),(.211,-.022,.055)]],side+'Leg')
 tube(side+'SockBand','Knit',[(h,s*.11,-.022,.0585,.068) for h in [.184,.192]],side+'Leg')


# Transfer nearby weights, then hand tune around sleeve folds and underarm.
def trunk(p):
 wt=transfer(p)
 for j,n in enumerate(names):
  if 'Arm' in n or 'Shoulder' in n or 'Hand' in n:
   k=smooth(.166,.29,abs(p[:,0]))*.27 if 'Hand' not in n else 0
   wt[:,N('Spine2')]+=wt[:,j]*(1-k);wt[:,j]*=k
 return wt
for s,side in [(-1,'Left'),(1,'Right')]:
 def sleeve(p):
  wt=transfer(p);y=p[:,1]
  cuff=smooth(1.332,1.237,y)
  arm=fixed(side+'Arm',len(p))
  wt=wt*.35+arm*.65
  mix=smooth(1.46,1.575,y)*smooth(.295,.157,abs(p[:,0]))
  wt=wt*(1-mix[:,None])+fixed('Spine2',len(p))*mix[:,None]
  return (1-cuff[:,None])*wt+cuff[:,None]*fixed(side+'ForeArm',len(p))
 def fold(c,a,j):
  c[1]+=(.004*sin(a*2+j*.73)+.003*cos(a*3))*(1-smooth(1.56,1.617,c[1]))
  c[2]+=.004*cos(6*a+.53*j)*(1-smooth(1.56,1.617,c[1]))
  return c
 rows=[(1.194,.306,-.071,.081,.112),(1.225,.296,-.075,.085,.117),(1.26,.29,-.078,.086,.118),(1.28,.284,-.078,.076,.111),(1.30,.277,-.078,.083,.111),(1.312,.275,-.078,.079,.106),(1.36,.27,-.078,.084,.122),(1.42,.26,-.069,.098,.135),(1.475,.25,-.057,.109,.148),(1.536,.237,-.049,.112,.139),(1.57,.227,-.043,.101,.12),(1.605,.205,-.039,.072,.089),(1.622,.197,-.035,.024,.042),(1.624,.192,-.036,.001,.001)]
 tube(side+'_Sleeve','Shirt',[(y,s*x,z,r,b) for y,x,z,r,b in rows],sleeve,40,fold)
 for n,m in [('Turn','Fold'),('Roll','Shirt')]:
  h=1.183 if n=='Turn' else 1.204
  tube(side+'_'+n,m,[(h+dy,s*(.306-dy*.24),-.069,rx,rx*1.33) for dy,rx in [(0,.069),(.002,.085),(.009,.088),(.032,.088),(.038,.085),(.039,.074)]],sleeve,40,fold)
# V neck and shallow cloth ripples. Ring rows follow the front and back of the rib cage.
chest=[(1.079,0,-.004,.206,.184),(1.102,0,0,.206,.18),(1.15,0,.003,.216,.183),(1.177,0,.012,.211,.17),(1.199,0,.015,.211,.17),(1.216,0,.016,.215,.171),(1.246,0,.015,.214,.173),(1.3,0,.008,.226,.18),(1.35,0,.003,.242,.188),(1.39,0,0,.257,.196),(1.423,0,-.004,.261,.197),(1.467,0,-.015,.254,.192),(1.515,0,-.027,.244,.178),(1.557,0,-.037,.237,.153),(1.602,0,-.042,.225,.119),(1.626,0,-.043,.168,.109),(1.65,0,-.044,.094,.098)]
def ripple(c,a,j):
 x,y,z=c
 c[2]+=.003*cos(7*a+y*42)*sin(j*.86)*cos(a)
 if 1.16<y<1.47:c[2]+=.0032*sin(93*y+4*abs(x))*cos(a)
 if y>=1.515:c[1]-=smooth(1.515,1.65,y)*.032*abs(sin(a))
 return c
tube('Waistcoat','Knit',chest,trunk,72,ripple,.88)
tube('Ribbing','Rib',[(h,0,0,x,z) for h,x,z in [(1.068,.199,.177),(1.074,.209,.187),(1.133,.21,.184),(1.14,.206,.178)]],trunk,72,exp=.88)
for j,h in enumerate([1.117,1.128]):
 tube('Edge'+str(j),'Piping',[(h+b,0,0,.215,.192) for b in [0,.004]],trunk,72,exp=.88)
# Shirt bib, placket, buttons, pointed collar, bound V neckline.
def surface(x,h):
 rows=np.array(chest)
 rx,z,rz=[np.interp(h,rows[:,0],rows[:,u]) for u in (3,2,4)]
 return z+rz*max(0,1-abs(x/rx)**(2/.88))**(.88/2)+.008
def strip(n,mat,rows,offset):
 q,t=grid([[[x,h,surface(x,h)+offset] for x in np.linspace(l,r,21)] for h,l,r in rows],False)
 add(n,mat,q,t,trunk(q))
def vee(h):return .098*(h-1.417)/.211
ys=np.linspace(1.417,1.628,32)
strip('Oxford','Shirt',[(h,-vee(h),vee(h)) for h in ys],0)
strip('Buttonstand','Fold',[(h,-.008,.008) for h in ys[4:]],.003)
for j,h in enumerate([1.475,1.536,1.594]):
 oval('Button'+str(j),'Button',(0,h,surface(0,h)+.005),(.007,.007,.004),'Spine2')
for s in [-1,1]:
 for n,m,dx,width,o in [('Binding','Rib',-.004,.022,.006),('Trim','Piping',.001,.004,.008),('Braid','Stripe',.008,.004,.009)]:
  strip(n+str(s),m,[(h,*sorted([s*(vee(h)+dx),s*(vee(h)+dx+width)])) for h in ys],o)
 strip('Collar'+str(s),'Shirt',[(h,*sorted([s*l,s*r])) for h,l,r in [(1.531,.073,.074),(1.564,.043,.09),(1.6,.006,.101),(1.631,.034,.095),(1.646,.058,.085)]],.017)
tube('CollarBand','Shirt',[(1.589,0,-.031,.126,.128),(1.644,0,-.034,.113,.117),(1.65,0,-.034,.107,.111)],trunk)
# A drafted, continuous knife pleat with separate folded returns, in metres.
def drape(p):
 x,y,z=p.T
 hem=smooth(1.096,.934,y)
 side=.65*smooth(.035,.24,abs(x))
 result=fixed('Hips',len(p))*(1-hem[:,None])
 for n,b in zip(['Left','Right','Front','Back'],[side*(x<0),side*(x>=0),(1-side)*smooth(-.10,.1,z),(1-side)*smooth(.10,-.1,z)]):
  result[:,N('Pleat'+n)]=hem*b
 return result
def skirt():
 rows=[(.562,.313,.237,.018),(.57,.313,.237,.018),(.59,.311,.235,.017),(.67,.296,.226,.015),(.75,.282,.217,.012),(.84,.273,.213,.007),(.924,.258,.207,.002),(.985,.248,.202,0),(1.036,.23,.191,0),(1.082,.213,.183,0),(1.11,.207,.181,0)]
 pts=[]
 for h,rx,rz,z in rows:
  row=[];scale=smooth(1.082,.754,h)
  for i in range(24):
   for u,depth in [(0,0),(.055,.005),(.8,.012),(.84,.009),(.85,-.016),(.88,-.017)]:
    a=(i+u-.5)*2*pi/24
    r=(.38+.62*scale)*depth
    row.append([(rx+r)*sin(a),h+.002*cos(5*a)*scale,z+(rz+r)*cos(a)])
  pts.append(row)
 p,t=grid(pts)
 for i,m in enumerate(['Flannel','Wool']):
  mask=np.arange(len(t))//2%6>=3
  add('KnifePleats'+str(i),m,p,t[mask if i else ~mask],drape(p))
skirt()
tube('JoiningFacing','Rib',[(1.008,0,0,.201,.177),(1.083,0,0,.206,.172),(1.154,0,0,.189,.154)],'Hips',72)
tube('Waistband','Hem',[(1.046,0,0,.237,.2),(1.057,0,0,.237,.201),(1.092,0,0,.225,.204),(1.101,0,0,.225,.204),(1.11,0,0,.197,.169)],'Hips',72)
meta=dict(names=names,parent=parent,joints=J.tolist(),palette=palette,parts={n:p['mat'] for n,p in parts.items()})
np.savez(out/'Pattern.npz',meta=json.dumps(meta),**{n+'_'+k:a for n,p in parts.items() for k,a in p.items() if k!='mat'})
print('Pattern',len(names),len(parts),sum(len(p['t']) for p in parts.values()))

