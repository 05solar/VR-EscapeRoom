"""Convert our static glTF subset to Unity coordinates. Keep original texture bytes."""
from pathlib import Path
import json,struct,numpy as np
from collect import src,art,models,phmodels,textures
def unpack(n):
 root=src/n
 if n in models:
  raw=(root/(n+'.glb')).read_bytes()
  end=20+struct.unpack_from('<I',raw,12)[0]
  d=json.loads(raw[20:end]);buf=raw[end+8:]
 else:
  d=json.loads((root/(n+'.gltf')).read_bytes());buf=(root/d['buffers'][0]['uri']).read_bytes()
 def view(i):
  v=d['bufferViews'][i];a=v.get('byteOffset',0)
  return buf[a:a+v['byteLength']]
 def read(i):
  a=d['accessors'][i]
  stride=d['bufferViews'][a['bufferView']].get('byteStride')
  if stride:
   columns={'VEC3':3,'VEC2':2}[a['type']]
   return np.ndarray((a['count'],columns),dtype='<f4',buffer=view(a['bufferView']),offset=a.get('byteOffset',0),strides=(stride,4))
  size={'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']]
  return np.frombuffer(view(a['bufferView']),count=a['count']*size,dtype={5126:'<f4',5123:'<u2',5125:'<u4'}[a['componentType']],offset=a.get('byteOffset',0)).reshape(a['count'],-1)
 m=d['materials'][0]
 pbr=m['pbrMetallicRoughness']
 for kind,tex in [('Diffuse',pbr['baseColorTexture']),('nor_gl',m['normalTexture']),('arm',pbr['metallicRoughnessTexture'])]:
  info=d['textures'][tex['index']]
  im=d['images'][info['source'] if 'source' in info else info['extensions']['EXT_texture_webp']['source']]
  data=(root/im['uri']).read_bytes() if 'uri' in im else view(im['bufferView'])
  if im.get('mimeType')=='image/webp':
   from PIL import Image
   import io
   Image.open(io.BytesIO(data)).save(art/f'{n}_{kind}.png')
   continue
  ext='jpg' if data[:2]==b'\xff\xd8' else 'png'
  (art/f'{n}_{kind}.{ext}').write_bytes(data)
 pts=[];faces=[];count=0
 def coord(i):
  node=d['nodes'][i]
  x,y,z,w=node.get('rotation',(0,0,0,1))
  mat=np.eye(4)
  mat[:3,:3]=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],
    [2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],
    [2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])*node.get('scale',(1,1,1))
  mat[:3,3]=node.get('translation',(0,0,0))
  for j,parent in enumerate(d['nodes']):
   if i in parent.get('children',[]):return coord(j)@mat
  return mat
 workshop=n in phmodels[phmodels.index('steel_frame_shelves_01'):] or n in models[:models.index('factory-worker-character')]
 for i,node in enumerate(d['nodes']):
  if n=='postcard_set_01' and i!=0:continue
  if n=='industrial_caged_sconce' and i>0:continue
  if 'mesh' not in node or (n=='dining_table' and 'cloth' in node['name']):continue
  if not workshop and any(k in node for k in ('translation','scale','matrix','rotation')):print(node)
  for p in d['meshes'][node['mesh']]['primitives']:
   if p.get('material',0)!=0:continue
   att=p['attributes']
   arr=np.hstack([read(att[k]) for k in ['POSITION','NORMAL','TEXCOORD_0']])
   if workshop:
    transform=coord(i)
    arr[:,:3]=arr[:,:3]@transform[:3,:3].T+transform[:3,3]
    arr[:,3:6]=arr[:,3:6]@np.linalg.inv(transform[:3,:3])
   arr[:,[0,3]]*=-1
   arr[:,7]=1-arr[:,7]
   pts.append(arr)
   faces.append(read(p['indices']).astype('<i4').reshape(-1,3)[:,[0,2,1]]+count)
   count+=len(arr)
 if n in ['vintage_wooden_drawer_01','painted_wooden_nightstand','modern_wooden_cabinet','drawer_cabinet']:
  off=0
  for i,(v,face) in enumerate(zip(pts,faces)):
   k=face-off;off+=len(v)
   (art/f'{n}@{i}.roommesh').write_bytes(struct.pack('<ii',len(v),k.size)+v.astype('<f4').tobytes()+k.astype('<i4').tobytes())
 a=np.vstack(pts);idx=np.vstack(faces)
 high=a[:,:3].max(0);low=a[:,:3].min(0);size=high-low
 a[:,:3]-=(low+high)/2
 a[:,1]+=size[1]/2
 if n=='metal_office_desk':
  base=0
  for i,(vertices,indices) in enumerate(zip(pts,faces)):
   piece=a[base:base+len(vertices)]
   (art/f'{n}@{i}.roommesh').write_bytes(struct.pack('<ii',len(piece),indices.size)+piece.astype('<f4').tobytes()+(indices-base).astype('<i4').tobytes())
   base+=len(piece)
 if n=='white-top-freezer-refrigerator':
  def cut(tris,axis,plane,sign):
   for tri in tris:
    out=[];prev=tri[-1]
    for u in tri:
     back=(prev[axis]-plane)*sign>=0
     front=(u[axis]-plane)*sign>=0
     if front!=back:out.append(prev+(u-prev)*((plane-prev[axis])/(u[axis]-prev[axis])))
     if front:out.append(u)
     prev=u
    for j in range(2,len(out)):yield [out[0],out[j-1],out[j]]
  for i,sign in enumerate([-1,1]):
   v=np.array(list(cut(cut(a[idx],2,size[2]*.303,1),1,size[1]*.66,sign))).reshape(-1,8)
   (art/f'{n}@{i}.roommesh').write_bytes(struct.pack('<ii',len(v),len(v))+v.astype('<f4').tobytes()+np.arange(len(v),dtype='<i4').tobytes())
 print(n,'size',size.round(2),'top center',a[a[:,1]>size[1]*.74,:3].mean(0).round(2))
 (art/(n+'.roommesh')).write_bytes(struct.pack('<ii',len(a),idx.size)+a.astype('<f4').tobytes()+idx.astype('<i4').tobytes())
if __name__=='__main__':
 for n in models+phmodels:
  if n not in ['modern-drawer-cabinet','mantel-clock','terracotta-potted-plant']:unpack(n)
 lines=['# 외부 3D 모델 및 재질','', '2026년 12월에 내려받은 파일입니다. 아래 표에 있는 Mint, Poly Haven 자료에는 [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) 조건이 적용됩니다. 원본 메시의 좌표계와 UV 방향을 Unity용으로 변환했고 게임 안에서 크기, 배치 및 조명과 색감을 조정했습니다. 일부는 비교용 후보입니다.','', '원본 | 제작자 또는 배포처 | 라이선스','---|---|---']
 for n in models+phmodels+textures:lines.append((src/n/'source.txt').read_text(encoding='utf8'))
 lines.extend(['','## 야구선수와 나무 방망이','','[Baseball Player](https://vinish.dev/free-3d-models/athletes#baseball-player) by [vinish.dev](https://vinish.dev/), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). [원본 GLB](https://vinish-models.pages.dev/athletes/baseball-player.glb).','원본의 메시, 뼈대, 가중치 및 대기·걷기·달리기 데이터를 변환했습니다. 방망이는 독립된 소품으로 분리하고 옷의 줄무늬와 손목 밴드를 추가했습니다. 얼굴과 모자는 Mint의 Baseball Player Character에서 분리한 부분으로 교체했고 손과 팔을 조정했습니다.','',"## Easy 전신 모델\n\n[Free Rigged Male Basemesh](https://sketchfab.com/3d-models/free-rigged-male-basemesh-b8de3373addd4decac40400ee96c62e0) by [Filip](https://sketchfab.com/filip.hans.nyberg), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). [Objaverse 1.0](https://huggingface.co/datasets/allenai/objaverse)에 보관된 동일한 Sketchfab ID의 [GLB](https://huggingface.co/datasets/allenai/objaverse/resolve/main/glbs/000-084/b8de3373addd4decac40400ee96c62e0.glb)를 사용했습니다.\n\n원본 신체와 관절 계층을 미터 단위의 기립 자세로 변환하고 근육량, 손 크기, 관절 축과 피부 표현을 조정했습니다. 눈과 눈썹, 의상, 치마 보조 뼈와 착석 변형을 추가했습니다. 옷 안의 몸은 Blender 피팅용으로 보존하고 게임에서 가립니다. Mint의 Schoolgirl in Uniform에서 머리카락을, Man in Varsity Jacket에서 운동화를 분리해 맞췄습니다. 흰 셔츠와 니트 조끼, 회색 주름치마는 이 프로젝트에서 제작했습니다.",'','## 캐릭터와 가구 편집','','Mint의 Schoolgirl in Uniform, Female Bodybuilder Character, Man in Varsity Jacket, Man in Flannel Shirt, Black Hooded Cloak, Man in Trench Coat, Woman in Winter Coat, Man in Winter Coat에 관절, 비율 및 의상 편집을 적용했습니다. Easy 외의 플레이어 손에는 Human Hand Model과 Hand Gripping Pose를 조합했습니다. Poly Haven 가구는 원본의 서랍과 문을 나눠 제어합니다. 냉장고 문은 Mint 메시에서 절단했습니다.'])
 lines.extend(["","## 방송과 메모","","숲의 세 인물과 TV에 혼자 등장하는 진행자는 같은 전신 리그를 사용합니다. 원본 모델에서 머리 부분을 제외하고 얼굴 전체를 가리는 가면과 후드, 어깨 망토와 긴 로브를 제작했습니다. 의상에는 Mint의 Black Hooded Cloak 원단 텍스처를 사용했습니다.","","쪽지의 종이 질감은 [Old Paper texture.jpg](https://commons.wikimedia.org/wiki/File:Old_Paper_texture.jpg)를 사용했습니다. Arka09185가 올린 Leonardo AI 이미지이며 [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)으로 공개되었습니다.\n\n게임 화면과 3D 표기에 [감다살체](https://cdn.jsdelivr.net/gh/Project-Noonnu/2611101345@font-412/font-412/감다살체.woff2)를 사용했습니다. NAVER의 나눔고딕을 Gamdasal이 수정한 글꼴이며 WOFF2를 TTF로 변환했습니다. 저작권 고지와 SIL Open Font License 1.1 전문은 GamdasalLicense.txt에 있습니다.\n\n기존 리소스에 포함된 NHN Corporation의 [나눔손글씨 펜](https://github.com/google/fonts/tree/main/ofl/nanumpenscript)의 SIL Open Font License 1.1 전문은 배포 폴더의 NoteLicense.txt에 있습니다."])
 Path('ASSETS.md').write_text('\n'.join(lines)+'\n',encoding='utf-8-sig')
