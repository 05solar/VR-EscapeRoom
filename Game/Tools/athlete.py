import numpy as np,struct,json,pathlib
raw=pathlib.Path("ArtSources/baseball-player.glb").read_bytes();end=20+struct.unpack_from('<I',raw,12)[0];d=json.loads(raw[20:end]);buf=raw[end+8:]
def read(i):
 a=d['accessors'][i];v=d['bufferViews'][a['bufferView']];dt=np.dtype({5121:'u1',5126:'<f4',5123:'<u2',5125:'<u4'}[a['componentType']]);nc={'VEC2':2,'VEC3':3,'VEC4':4,'SCALAR':1}[a['type']]
 return np.ndarray((a['count'],nc),dt,buf,offset=a.get('byteOffset',0)+v.get('byteOffset',0),strides=(v.get('byteStride',nc*dt.itemsize),dt.itemsize))

from collect import art
f=(art/'athlete.bytes').open('wb')
def put(v):f.write(np.array(v,'<f4').tobytes())
def num(i):f.write(struct.pack('<i',i))
for n in d['nodes'][:17]:put(np.array(n['translation'])*[-1,1,1])
for clip in d['animations']:
 num(len(read(clip['samplers'][0]['input'])))
 tracks={}
 for c in clip['channels']:
  key=c['target']['node'] if c['target']['path']=='rotation' else 17
  tracks[key]=read(clip['samplers'][c['sampler']]['output'])
 for j in range(len(tracks[0])):
  for i in range(17):
   put(tracks[i][j]*[1,-1,-1,1] if i in tracks else [0,0,0,1])
  put(tracks[17][j]*[-1,1,1])
def write(name,v,idx):
 (art/(name+'.roommesh')).write_bytes(struct.pack('<ii',len(v),idx.size)+v.astype('<f4').tobytes()+idx.astype('<i4').tobytes())
for i,p in enumerate(d['meshes'][0]['primitives']):
 att=p['attributes'];m=d['materials'][p['material']]['pbrMetallicRoughness']
 idx=read(p['indices']).astype(int).reshape(-1,3)[:,[0,2,1]]
 v=read(att['POSITION'])*[-1,1,1];n=read(att['NORMAL'])*[-1,1,1]
 uv=read(att['TEXCOORD_0'])*[1,-1]+[0,1] if 'TEXCOORD_0' in att else np.zeros((len(v),2))
 key='athlete'+str(i)
 if 'baseColorTexture' in m:
  img=d['images'][m['baseColorTexture']['index']];bv=d['bufferViews'][img['bufferView']];a=bv.get('byteOffset',0)
  (art/(key+'_Diffuse.'+('jpg' if img['mimeType']=='image/jpeg' else 'png'))).write_bytes(buf[a:a+bv['byteLength']])
 if i==11:
  axis=np.array([.64,-.768,0]);right=np.array([.768,.64,0]);M=np.stack([right,[0,0,1],axis]).T
  v=v@M;n=n@M;v-=(v.min(0)+v.max(0))*.5
  print('bat',np.ptp(v,0),np.ptp(v[v[:,2]>.34],0),np.ptp(v[v[:,2]<-.34],0))
 else:
  num(len(v));put(read(att['JOINTS_0']));put(read(att['WEIGHTS_0']))
 put(np.power(m.get('baseColorFactor',[1,1,1,1])[:3],.4545))
 write(key,np.hstack([v,n,uv]),idx)
 if i in [0,5]:
  wrist=np.array([.565,1.024,-.032]);a=np.array([-.642,.767,0]);b=np.array([.767,.642,0])
  M=np.stack([b,a,[0,0,1]]).T
  local=(v-wrist)@M;centers=local[idx].mean(1)
  cut=idx[(np.abs(centers[:,0])<.088)&(centers[:,1]>-.014)&(centers[:,1]<.315)]
  ids,rev=np.unique(cut,return_inverse=True)
  write(key+'@arm',np.hstack([local,n@M,uv])[ids],rev)
f.close()
