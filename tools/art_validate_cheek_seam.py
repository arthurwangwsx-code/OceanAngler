"""Inspect actual saved lower-LOD cheek geometry and corner normals."""
import bpy,json,math,os,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1];sys.path.insert(0,str(ROOT/'tools'))
from bluefin_cheek_reference import Reference,body_vertices,head_weight,jaw_weight,core
def inspect():
    reference=Reference(bpy.data.objects['Bluefin_LOD0']);result=[]
    for lod in [1,2]:
        obj=bpy.data.objects['Bluefin_LOD'+str(lod)];mesh=obj.data;body=body_vertices(obj);samples=[]
        for face in mesh.polygons:
            if mesh.materials[face.material_index].name!='Bluefin_Skin':continue
            for li in face.loop_indices:
                index=mesh.loops[li].vertex_index;v=mesh.vertices[index]
                if index not in body or head_weight(obj,index)+jaw_weight(obj,index)<.99999 or not core(v.co):continue
                moving=jaw_weight(obj,index)>.00001;location,normal,distance=reference.nearest(v.co,moving);actual=mesh.corner_normals[li].vector
                samples.append(dict(vertex=index,point=list(v.co),movingJaw=moving,distance=distance,angle=math.degrees(normal.angle(actual))))
        mesh.calc_loop_triangles();areas=[];backwards=0
        for triangle in mesh.loop_triangles:
            if not all(i in body for i in triangle.vertices) or not any(core(mesh.vertices[i].co) for i in triangle.vertices):continue
            a,b,c=[mesh.vertices[i].co for i in triangle.vertices];cross=(b-a).cross(c-a);areas.append(cross.length*.5);_,normal,_=reference.nearest((a+b+c)/3,any(jaw_weight(obj,i)>.00001 for i in triangle.vertices))
            if cross.dot(normal)<=0:backwards+=1
        result.append(dict(lod=lod,samples=len(samples),maximumDistance=max((s['distance'] for s in samples),default=1),maximumNormalAngle=max((s['angle'] for s in samples),default=180),minimumTriangleArea=min(areas,default=0),backwardsTriangles=backwards,worst=sorted(samples,key=lambda s:s['angle'],reverse=True)[:10]))
    return dict(status='PASS' if all(r['samples']>20 and r['maximumDistance']<.00001 and r['maximumNormalAngle']<1 and r['minimumTriangleArea']>1e-12 and r['backwardsTriangles']==0 for r in result) else 'FAIL',scope='Lower-LOD core cheek conformity to original high-LOD artwork; 1e-5 authoring units and one degree are engineering consistency thresholds, not biological/final art acceptance',lods=result)
if __name__=='__main__':
    report=inspect();out=Path(os.environ['OCEAN_CHEEK_VALIDATION']);assert not out.exists();out.write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report))
    if report['status']!='PASS':raise RuntimeError('Low cheek surface/normal discontinuity; retain the real result')
