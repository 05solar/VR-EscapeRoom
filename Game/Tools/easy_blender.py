"""Run with Blender 4.5 in background. Pass -- export to publish from an edited file."""
import bpy,sys,json,struct,os,math
from pathlib import Path
import numpy as np
from mathutils import Vector,Matrix
root=Path(__file__).resolve().parents[1]
folder=root/'Characters/Easy'
def convert(p):return Vector((p[0],-p[2],p[1]))
def toGame(p):return (p[0],p[2],-p[1])
def build():
 bpy.ops.wm.read_factory_settings(use_empty=True)
 scene=bpy.context.scene;scene.unit_settings.system='METRIC'
 D=np.load(folder/'Pattern.npz');m=json.loads(str(D['meta']))
 groups={}
 for name in ['01 Rig','02 Body','03 Oxford','04 Vest','05 Skirt','06 Shoes','90 Fitting reference']:
  col=bpy.data.collections.new(name)
  scene.collection.children.link(col);groups[name[:2]]=col
 arm=bpy.data.armatures.new('Filip • mixamorig');rig=bpy.data.objects.new('EasyRig',arm)
 groups['01'].objects.link(rig);bpy.context.view_layer.objects.active=rig;rig.select_set(True)
 rig['original']='Filip • Free Rigged Male Basemesh • CC BY 4.0 • b8de3373addd4decac40400ee96c62e0'
 arm.display_type='STICK'
 bpy.ops.object.mode_set(mode='EDIT')
 bones=[];names=m['names']
 for i,n in enumerate(names):
  b=arm.edit_bones.new(n);bones.append(b);b.head=convert(m['joints'][i])
  children=[j for j,p in enumerate(m['parent']) if p==i]
  if m['parent'][i]>=0:b.parent=bones[m['parent'][i]]
  if n.startswith('Pleat'):b.tail=b.head+Vector((0,-.04 if n=='PleatFront' else .04 if n=='PleatBack' else 0,-.469))
  elif n=='Head':b.tail=b.head+Vector((0,0,.208))
  elif 'Hand' in n and n.endswith('Hand'):b.tail=convert(m['joints'][names.index(n+'Middle1')])
  elif children:b.tail=convert(m['joints'][children[0]])
  else:b.tail=b.head+(b.head-b.parent.head).normalized()*.026
 bpy.ops.object.mode_set(mode='OBJECT')
 for name,h in m['palette'].items():
  mat=bpy.data.materials.new(name);mat['rgb']=h;mat.use_nodes=True
  rgba=[(int(h[i:i+2],16)/255)**2.2 for i in [0,2,4]]+[1]
  mat.diffuse_color=rgba;bs=mat.node_tree.nodes.get('Principled BSDF');bs.inputs['Base Color'].default_value=rgba;bs.inputs['Roughness'].default_value=.69
  if name in ['Hair','Sneaker']:
   tex='schoolgirl-in-uniform' if name=='Hair' else 'man-in-varsity-jacket'
   node=mat.node_tree.nodes.new('ShaderNodeTexImage')
   node.image=bpy.data.images.load(str(root/'Assets/Resources/Art'/(tex+'_Diffuse.jpg')))
   node.image.pack();node.location=(-440,200);mat.node_tree.links.new(node.outputs[0],bs.inputs['Base Color'])
 for n,material in m['parts'].items():
  p,tri,ii,ww,uv=[D[n+'_'+k] for k in ['v','t','idx','w','uv']]
  mesh=bpy.data.meshes.new(n);mesh.from_pydata([convert(a) for a in p],[],tri.tolist());mesh.update()
  ob=bpy.data.objects.new(n,mesh)
  category='90' if n=='Body_SourceFit' else '05' if n.startswith(('Knife','Waistband','UniformSkirt')) else '06' if n.endswith(('Trainer','Socks','SockBand')) else '04' if material in ['Rib','Knit','Piping','Stripe'] else '03' if material in ['Shirt','Fold','Button','Seam'] else '02'
  groups[category].objects.link(ob);ob.parent=rig
  mesh.materials.append(bpy.data.materials[material])
  layer=mesh.uv_layers.new(name='UVMap');layer.data.foreach_set('uv',uv[tri.ravel()].astype('f').ravel())
  mesh.polygons.foreach_set('use_smooth',np.ones(len(tri),dtype=bool))
  vg=[ob.vertex_groups.new(name=key) for key in names]
  for j in range(len(p)):
   for k,a in zip(ii[j],ww[j]):
    if a>.00001:vg[k].add([j],float(a),'REPLACE')
  if n.startswith(('KnifePleats','UniformSkirt')):
   ob.shape_key_add(name='Basis')
   key=ob.shape_key_add(name='Seated')
   for i,(x,h,z) in enumerate(p):
    def fade(lo,hi,t):
     u=max(0,min(1,(t-lo)/(hi-lo)));return u*u*(3-2*u)
    u=(1.036-h)/.474
    k=fade(.02,.39,u);bend=fade(.77,1.015,u)
    front=fade(-.15,.123,z)
    advance=(.465+.126*front-.073*(1-front))*u+.035*front*fade(.64,.88,u)*(1-bend)
    vertical=z*(.50+.27*front)-.010-bend*(.18*front-.012)
    key.data[i].co=convert((x*(1-.126*k),h+k*(1.036-advance-h),z+k*(vertical-z)))
  mod=ob.modifiers.new('Skin','ARMATURE');mod.object=rig
 groups['90'].hide_viewport=True;groups['90'].hide_render=True
 rig.select_set(False);rig.hide_set(True)
 for screen in bpy.data.screens:
  for area in screen.areas:
   if area.type=='VIEW_3D':
    sp=area.spaces.active;sp.overlay.show_overlays=False;sp.shading.color_type='MATERIAL';sp.shading.show_cavity=True
    sp.region_3d.view_distance=3.15;sp.region_3d.view_location=(0,0,.98);sp.region_3d.view_rotation=(.7071,.7071,0,0);sp.region_3d.view_perspective='ORTHO'
 bpy.context.preferences.filepaths.save_version=0
 bpy.ops.wm.save_as_mainfile(filepath=str(folder/'Easy.blend'))
def export():
 rig=bpy.data.objects['EasyRig'];bones=list(rig.data.bones)
 ids={b.name:i for i,b in enumerate(bones)}
 meshes=[ob for ob in rig.children if ob.type=='MESH' and not ob.hide_render and not ob.users_collection[0].hide_render]
 with (folder/'Easy.skin').open('wb') as fp:
  def pack(fmt,*args):fp.write(struct.pack('<'+fmt,*args))
  def text(s):
   a=s.encode('utf8');pack('i',len(a));fp.write(a)
  pack('ii',len(bones),len(meshes))
  for b in bones:
   text(b.name);pack('i3f',ids[b.parent.name] if b.parent else -1,*toGame(b.head_local))
  for ob in meshes:
   me=ob.data;mat=me.materials[0];me.calc_loop_triangles()
   text(ob.name);text(mat.name);text(mat['rgb'])
   pack('ii',len(me.vertices),len(me.loop_triangles))
   uv=np.zeros((len(me.vertices),2))
   if me.uv_layers.active:
    for loop in me.loops:uv[loop.vertex_index]=me.uv_layers.active.data[loop.index].uv
   for v in me.vertices:
    wt=sorted([(g.weight,ids[ob.vertex_groups[g.group].name]) for g in v.groups if ob.vertex_groups[g.group].name in ids],reverse=True)[:4]
    total=sum(a for a,b in wt);wt.extend([(0,0)]*(4-len(wt)))
    pack('5f4i4f',*toGame(ob.matrix_local@v.co),*uv[v.index],*[j for w,j in wt],*[w/total for w,j in wt])
   for t in me.loop_triangles:pack('3i',*t.vertices)
   key=me.shape_keys.key_blocks.get('Seated') if me.shape_keys else None
   pack('i',1 if key else 0)
   if key:
    for v in me.vertices:pack('3f',*toGame(ob.matrix_local.to_3x3()@(key.data[v.index].co-v.co)))
 print('Easy export',len(bones),len(meshes))
if 'export' not in sys.argv:build()
export()

