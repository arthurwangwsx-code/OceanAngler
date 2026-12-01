"""Conform the simplified cheek to the original body, preserving all topology."""
import bpy,json,sys,hashlib,argparse
from pathlib import Path
from mathutils import Vector
ROOT=Path(__file__).resolve().parents[1];sys.path.insert(0,str(ROOT/'tools'))
from bluefin_cheek_reference import Reference,body_vertices,head_weight,jaw_weight,weight
from art_bluefin_mouth_surface import face_records,digest
RECIPE='export-surface-muzzle-conform-v3'
def update_existing(input_source=None):
    source=ROOT/'art/source/bluefin/Bluefin.blend';bpy.ops.wm.open_mainfile(filepath=str(input_source or source));bpy.context.preferences.filepaths.save_version=0
    if bpy.context.scene.get('bluefinCheekRecipe')==RECIPE:raise RuntimeError('Already authored; preserve existing export')
    # A copied baseline still contains paths relative to the canonical source
    # folder. Bind only this asset's nine known maps before export; do not
    # resolve them against the evidence-copy directory.
    texture_folder=ROOT/'game/Assets/OceanAngler/Art/Bluefin';images=[]
    for image in list(bpy.data.images):
        if image.source!='FILE' or not image.filepath:continue
        name=Path(image.filepath).name;path=texture_folder/name
        if not name.startswith('Bluefin_') or path.suffix!='.png' or not path.is_file():raise RuntimeError('Unexpected external image dependency: '+name)
        old_name=image.name;space=image.colorspace_settings.name;alpha=image.alpha_mode;fake=image.use_fake_user
        loaded=bpy.data.images.load(str(path),check_existing=False);loaded.colorspace_settings.name=space;loaded.alpha_mode=alpha;loaded.use_fake_user=fake
        pixel_count=len(loaded.pixels[:])
        if pixel_count==0 or not loaded.has_data:raise RuntimeError('Actual image pixels required: '+name+' at '+str(path))
        image.user_remap(loaded);bpy.data.images.remove(image);loaded.name=old_name;images.append((loaded,path))
    if len(images)!=9:raise RuntimeError('Exactly nine original map bindings required')
    lods=[bpy.data.objects['Bluefin_LOD'+str(i)] for i in range(3)];high_digest=digest(face_records(lods[0]));reference=Reference(lods[0]);report={}
    for obj in lods[1:]:
        mesh=obj.data;before=face_records(obj);uv=[tuple(tuple(p.uv) for p in layer.data) for layer in mesh.uv_layers]
        weights=[tuple((g.group,g.weight) for g in v.groups) for v in mesh.vertices];topology=[tuple(f.vertices) for f in mesh.polygons];positions=[v.co.copy() for v in mesh.vertices]
        body=body_vertices(obj);selected={i:weight(mesh.vertices[i].co) for i in body if head_weight(obj,i)+jaw_weight(obj,i)>.99999 and weight(mesh.vertices[i].co)>0};changed=set();maximum=0
        for index,mix in selected.items():
            vertex=mesh.vertices[index];location,_,_=reference.nearest(vertex.co,jaw_weight(obj,index)>.00001);new=vertex.co.lerp(location,mix);maximum=max(maximum,(new-vertex.co).length);vertex.co=new;changed.add(index)
        mesh.update()
        normals=[Vector() for _ in mesh.loops];loops=0
        for face in mesh.polygons:
            if mesh.materials[face.material_index].name!='Bluefin_Skin':continue
            for li in face.loop_indices:
                index=mesh.loops[li].vertex_index
                if index not in selected:continue
                _,normal,_=reference.nearest(mesh.vertices[index].co,jaw_weight(obj,index)>.00001);auto=mesh.corner_normals[li].vector.copy()
                normals[li]=auto.lerp(normal,selected[index]).normalized();loops+=1
        mesh.normals_split_custom_set(normals);mesh.update();mesh.calc_loop_triangles()
        assert topology==[tuple(f.vertices) for f in mesh.polygons] and weights==[tuple((g.group,g.weight) for g in v.groups) for v in mesh.vertices]
        assert uv==[tuple(tuple(p.uv) for p in layer.data) for layer in mesh.uv_layers]
        assert all(v.co==positions[v.index] for v in mesh.vertices if v.index not in changed)
        after=face_records(obj);protected=[i for i,face in enumerate(mesh.polygons) if not any(v in changed for v in face.vertices)]
        assert all(before[i]==after[i] for i in protected)
        report[obj.name]=dict(selectedVertices=len(selected),customNormalLoops=loops,maximumPositionChange=maximum,triangles=len(mesh.loop_triangles),vertices=len(mesh.vertices),protectedFaces=len(protected),protectedFaceDigest=digest([after[i] for i in protected]),allUvWeightsAndTopologyExact=True,allOtherPositionsExact=True,scope='Main skin muzzle, with separate original head/jaw reference pools. Existing lips and true oral lining excluded; shared skin/dark front boundary follows skin positions. UVs, weights, topology, skeleton and actions retained; authored high LOD, not measured anatomy')
    assert digest(face_records(lods[0]))==high_digest
    rig=bpy.data.objects['BluefinRig'];bpy.context.scene['bluefinCheekRecipe']=RECIPE;bpy.ops.object.select_all(action='DESELECT');rig.select_set(True)
    for obj in lods:obj.hide_set(False);obj.select_set(True)
    bpy.context.view_layer.objects.active=rig
    bpy.ops.export_scene.fbx(filepath=str(ROOT/'game/Assets/OceanAngler/Art/Bluefin/Bluefin.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,use_triangles=True,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,path_mode='RELATIVE')
    for i,obj in enumerate(lods):obj.hide_set(i!=0);obj.hide_render=i!=0
    for image,path in images:image.filepath=bpy.path.relpath(str(path),start=str(source.parent))
    bpy.ops.wm.save_as_mainfile(filepath=str(source),relative_remap=False);path=ROOT/'art/source/bluefin/build-report.json';data=json.loads(path.read_text());data['cheekSurface']=dict(recipe=RECIPE,highLodFaceDigestUnchanged=high_digest,lods=report,imageBindings={image.name:dict(path=image.filepath,sha256=hashlib.sha256(path.read_bytes()).hexdigest()) for image,path in images},finalArt='NOT_ACCEPTED');path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n');print(json.dumps(report))
if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('--source-blend',type=Path);args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []);update_existing(args.source_blend)
