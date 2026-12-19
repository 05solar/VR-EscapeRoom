"""Record published asset IDs, source URLs and licenses alongside local GLBs and texture maps."""
import requests,hashlib,json,re,concurrent.futures,time
from pathlib import Path
src=Path('ArtSources')
art=Path('Assets/Resources/Art')
models='''woman-in-business-suit countertop-microwave-oven drip-coffee-maker electric-kettle enameled-dutch-oven ceramic-cereal-bowl white-porcelain-dinner-plate hardwood-cutting-board stainless-steel-kitchen-sink red-aluminum-soda-can whole-pepperoni-pizza classic-cheeseburger compact-cargo-van closed-fist-hand aa-battery skeleton-key medieval-iron-key keychain-with-keys steel-gear-wheel brown-leather-belt gate-latch audio-cassette-tape clipboard paper-envelope glass-candle-jar steel-bolt-and-nut metal-coil-spring factory-worker-character man-in-winter-coat woman-in-winter-coat man-in-trench-coat realistic-young-woman-in-hoodie female-bodybuilder-character hand-gripping-pose realistic-male-hand human-hand-model man-in-flannel-shirt realistic-young-man-in-hoodie hacker-in-black-hoodie masked-thief-character baseball-pitcher-character schoolgirl-in-uniform baseball-player-character man-in-varsity-jacket man-wearing-glasses black-hooded-cloak
double-bed-with-headboard bedroom-wardrobe wooden-nightstand white-porcelain-toilet front-load-washing-machine
white-top-freezer-refrigerator wooden-bathroom-vanity kitchen-cabinet glass-door-bookcase tv-stand-cabinet
modern-floor-lamp bedside-table-lamp chesterfield-sofa wooden-park-bench old-wooden-door
sideboard-buffet-cabinet pendant-ceiling-light wooden-shoe-cabinet vintage-crt-television
wooden-bookshelf modern-drawer-cabinet mantel-clock terracotta-potted-plant tall-green-pine-tree birch-tree-cluster sword-fern-plant old-oak-tree'''.split()
textures='''interior_tiles square_tiles_03 wooden_floor_02 worn_plaster_wall plastered_wall_03 brushed_concrete_03 forest_floor leaf_scattered_gravel long_white_tiles blue_floor_tiles_01 floor_tiles_06 painted_plaster_wall grey_plaster_02 rectangular_parquet wood_floor_worn kitchen_wood concrete_floor_02 concrete_wall_004 dark_wood'''.split()
phmodels='baseball_bat painted_wooden_nightstand drawer_cabinet modern_wooden_cabinet wooden_crate_01 Sofa_01 dining_table dining_chair_02 CoffeeTable_01 vintage_wooden_drawer_01 wooden_bookshelf_worn mantel_clock_01 steel_frame_shelves_01 metal_office_desk metal_stool_02 metal_tool_chest metal_toolbox industrial_storage_cart cardboard_box_01 desk_lamp_arm_01 portable_generator power_box_01 industrial_caged_sconce plastic_crate_02 barrel_03 small_oil_can_01 postcard_set_01'.split()
def get(url):
 for i in range(3):
  try:
   r=requests.get(url,headers={'User-Agent':'LastSpring/1.0 (local Unity scene import)'},timeout=35);r.raise_for_status();return r
  except Exception:
   if i==2:raise
   time.sleep(i+1)
def fetch(meta,path):
 path.parent.mkdir(parents=True,exist_ok=True)
 if not path.exists():path.write_bytes(get(meta['url']).content)
 if 'md5' in meta:assert hashlib.md5(path.read_bytes()).hexdigest()==meta['md5'],path
def task(n):
 try:
  root=src/n;root.mkdir(exist_ok=True)
  if n in models:
   page='https://mint.gg/free-3d-models/'+n
   info=get(page).text
   assert 'creativecommons.org/publicdomain/zero/1.0' in info,'license'
   path=root/(n+'.glb');fetch({'url':'https://mint.gg/free-3d-models/download/'+n},path)
   assert path.read_bytes()[:4]==b'glTF'
   credit='Mint'
  else:
   page='https://polyhaven.com/a/'+n
   doc=get('https://api.polyhaven.com/files/'+n).json()
   (root/'files.json').write_text(json.dumps(doc))
   if n in textures:
    for kind in ['Diffuse','nor_gl','Rough']:
     v=doc[kind]['1k']['jpg'];fetch(v,art/(n+'_'+kind+'.jpg'))
   else:
    meta=doc['gltf']['1k']['gltf'];fetch(meta,root/(n+'.gltf'))
    for key,val in meta['include'].items():
     assert root.resolve() in (root/key).resolve().parents
     fetch(val,root/key)
   credit=', '.join(json.loads((src/('models.json' if n in phmodels else 'textures.json')).read_text(encoding='utf8'))[n]['authors'])
  print('OK',n,flush=True)
  (root/'source.txt').write_text(f'[{n}]({page}) | {credit} | CC0 1.0',encoding='utf8')
 except Exception as e:print('FAIL',n,e,flush=True)
if __name__=='__main__':
 with concurrent.futures.ThreadPoolExecutor(5) as pool:list(pool.map(task,models[:5]+textures+phmodels+models[5:]))
