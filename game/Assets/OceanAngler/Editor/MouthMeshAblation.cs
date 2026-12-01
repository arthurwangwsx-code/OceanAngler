using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace OceanAngler.Editor
{
    // Diagnostic clones only. Geometric connectivity reunites imported UV
    // splits without joining the distinct lip and cheek surfaces.
    public static class MouthMeshAblation
    {
        [Serializable] public sealed class Component
        {public int triangles;public Vector3 center,size;public bool lip;}
        public static Mesh WithoutLips(SkinnedMeshRenderer renderer,Transform root,out Component[] description)
        {
            var mesh=renderer.sharedMesh;int slot=Array.FindIndex(renderer.sharedMaterials,m=>m.name=="Bluefin_Skin");
            if(slot<0)throw new InvalidOperationException("Actual skin submesh required");
            var triangles=mesh.GetTriangles(slot);var vertices=mesh.vertices;var matrix=root.worldToLocalMatrix*renderer.localToWorldMatrix;
            var points=vertices.Select(matrix.MultiplyPoint3x4).ToArray();var parent=Enumerable.Range(0,vertices.Length).ToArray();var lookup=new Dictionary<Vector3Int,int>();
            int Find(int a){while(parent[a]!=a){parent[a]=parent[parent[a]];a=parent[a];}return a;}
            void Join(int a,int b){parent[Find(a)]=Find(b);}
            foreach(int index in triangles.Distinct())
            {
                var p=points[index];var key=new Vector3Int(Mathf.RoundToInt(p.x*1000000),Mathf.RoundToInt(p.y*1000000),Mathf.RoundToInt(p.z*1000000));
                if(lookup.TryGetValue(key,out int other))Join(index,other);else lookup.Add(key,index);
            }
            for(int i=0;i<triangles.Length;i+=3){Join(triangles[i],triangles[i+1]);Join(triangles[i],triangles[i+2]);}
            var groups=new Dictionary<int,List<int>>();
            for(int i=0;i<triangles.Length;i+=3){int key=Find(triangles[i]);if(!groups.TryGetValue(key,out var group))groups.Add(key,group=new List<int>());group.AddRange(new[]{triangles[i],triangles[i+1],triangles[i+2]});}
            var keep=new List<int>();var descriptors=new List<Component>();
            foreach(var group in groups.Values)
            {
                var bounds=new Bounds(points[group[0]],Vector3.zero);foreach(int index in group)bounds.Encapsulate(points[index]);
                bool lip=bounds.min.x<-1.035f&&bounds.max.x<-.84f&&bounds.size.x>.12f&&bounds.size.x<.23f;
                descriptors.Add(new Component{triangles=group.Count/3,center=bounds.center,size=bounds.size,lip=lip});if(!lip)keep.AddRange(group);
            }
            if(descriptors.Count(d=>d.lip)!=2)throw new InvalidOperationException("Expected two separate actual upper/lower lip components; inspect coordinates before any change");
            var result=UnityEngine.Object.Instantiate(mesh);result.name=mesh.name+"-private-no-lips";result.SetTriangles(keep,slot,false);description=descriptors.ToArray();return result;
        }
    }
}
