"""Original high-LOD body with the production FBX triangulation and normals."""
import bpy,bmesh
import math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.geometry import barycentric_transform
def body_vertices(obj):
    graph={}
    for face in obj.data.polygons:
        if obj.data.materials[face.material_index].name!='Bluefin_Skin':continue
        for i in face.vertices:graph.setdefault(i,set()).update(face.vertices)
    components=[]
    while graph:
        todo=[next(iter(graph))];found=set()
        while todo:
            i=todo.pop()
            if i in found:continue
            found.add(i);todo.extend(graph.pop(i,set())-found)
        components.append(found)
    return max(components,key=len)
def head_weight(obj,index):
    return sum(g.weight for g in obj.data.vertices[index].groups if obj.vertex_groups[g.group].name=='head')
def jaw_weight(obj,index):
    return sum(g.weight for g in obj.data.vertices[index].groups if obj.vertex_groups[g.group].name=='jaw')
def core(p):
    return -1.04<=p.x<=-.75 and p.z<.015
def weight(p):
    def smooth(a,b,v):
        t=max(0,min(1,(v-a)/(b-a)));return t*t*(3-2*t)
    return smooth(-1.06,-1.04,p.x)*(1-smooth(-.75,-.72,p.x))*(1-smooth(.015,.04,p.z)) if p.z>-.29 else 0
class Reference:
    def __init__(self,obj):
        # Production export_fbx_bin.py triangulates its temporary mesh through
        # bmesh.ops.triangulate, not Mesh.calc_loop_triangles. Nonplanar quads
        # and the resulting automatic corner normals can differ. Match that
        # exact path on a disposable copy; retain the authored high LOD.
        mesh=obj.data.copy();bm=bmesh.new()
        try:
            bm.from_mesh(mesh);bmesh.ops.triangulate(bm,faces=bm.faces);bm.to_mesh(mesh);mesh.update();mesh.calc_loop_triangles()
            assert len(mesh.vertices)==len(obj.data.vertices) and all(a.co==b.co for a,b in zip(mesh.vertices,obj.data.vertices))
            body=body_vertices(obj);self.points=[v.co.copy() for v in mesh.vertices];self.triangles={}
            for moving in [False,True]:
                self.triangles[moving]=[(tuple(t.vertices),tuple(mesh.corner_normals[i].vector.copy() for i in t.loops)) for t in mesh.loop_triangles if all(i in body for i in t.vertices) and (any(jaw_weight(obj,i)>.00001 for i in t.vertices) if moving else all(head_weight(obj,i)>.99999 for i in t.vertices))]
        finally:
            bm.free();bpy.data.meshes.remove(mesh)
        self.trees={moving:BVHTree.FromPolygons(self.points,[t[0] for t in triangles],all_triangles=True) for moving,triangles in self.triangles.items()}
    def nearest(self,point,moving=False):
        location,_,index,distance=self.trees[moving].find_nearest(point)
        ids,normals=self.triangles[moving][index];a,b,c=(self.points[i] for i in ids)
        normal=barycentric_transform(location,a,b,c,*normals).normalized()
        return location,normal,distance
