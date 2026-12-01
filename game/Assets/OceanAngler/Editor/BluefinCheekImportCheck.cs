using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace OceanAngler.Editor
{
    // Brute-force closest triangle check on Unity's actual imported attributes,
    // independent of the Blender BVH/normal-transfer implementation.
    public static class BluefinCheekImportCheck
    {
        [Serializable] sealed class Surface
        {
            public Vector3[] points,normals;public float[] head,jaw;public int[] triangles;
        }
        struct Triangle {public Vector3 a,b,c,na,nb,nc;}
        [Serializable] sealed class Lod
        {
            public int lod,samples;public float maximumDistance,maximumNormalAngle;
            public Vector3 worstDistancePoint,worstNormalPoint;public float worstDistanceJawWeight,worstNormalJawWeight;
            public float alternativeDistanceAtWorstDistance,alternativeNormalAtWorstDistance,alternativeDistanceAtWorstNormal,alternativeNormalAtWorstNormal;
        }
        struct Nearest {public float distance,angle;}
        [Serializable] sealed class Receipt
        {public string status="FAIL",normalImport,scope="Actual imported rest cheek geometry/normals versus original high LOD; not Player/art/science acceptance";public List<Lod> lods=new List<Lod>();}
        public static void Verify()
        {
            string folder=Environment.GetEnvironmentVariable("OCEAN_CHEEK_IMPORT_OUTPUT");if(string.IsNullOrEmpty(folder))throw new InvalidOperationException("Fresh output required");
            var receipt=new Receipt();GameObject root=null;
            try
            {
                var importer=(ModelImporter)AssetImporter.GetAtPath("Assets/OceanAngler/Art/Bluefin/Bluefin.fbx");receipt.normalImport=importer.importNormals.ToString();
                if(importer.importNormals!=ModelImporterNormals.Import)throw new InvalidOperationException("Authored normal import required");
                root=UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Models/Bluefin"));root.GetComponentInChildren<Animator>().enabled=false;
                var renderers=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);var reference=Read(renderers.Single(r=>r.name.EndsWith("_LOD0")),root.transform);var triangles=new List<Triangle>();var jawTriangles=new List<Triangle>();
                File.WriteAllText(Path.Combine(folder,"surface-0.json"),JsonUtility.ToJson(reference));
                for(int i=0;i<reference.triangles.Length;i+=3)
                {
                    int a=reference.triangles[i],b=reference.triangles[i+1],c=reference.triangles[i+2];
                    var triangle=new Triangle{a=reference.points[a],b=reference.points[b],c=reference.points[c],na=reference.normals[a],nb=reference.normals[b],nc=reference.normals[c]};
                    if(reference.head[a]>=.99999f&&reference.head[b]>=.99999f&&reference.head[c]>=.99999f)triangles.Add(triangle);
                    if(reference.jaw[a]>.00001f||reference.jaw[b]>.00001f||reference.jaw[c]>.00001f)jawTriangles.Add(triangle);
                }
                foreach(int level in new[]{1,2})
                {
                    var actual=Read(renderers.Single(r=>r.name.EndsWith("_LOD"+level)),root.transform);var lod=new Lod{lod=level};receipt.lods.Add(lod);
                    File.WriteAllText(Path.Combine(folder,"surface-"+level+".json"),JsonUtility.ToJson(actual));
                    foreach(int index in actual.triangles.Distinct())
                    {
                        var point=actual.points[index];if(point.x<-1.04f||point.x>-.75f||point.y>=.015f||actual.head[index]+actual.jaw[index]<.99999f)continue;
                        bool moving=actual.jaw[index]>.00001f;var nearest=FindNearest(point,actual.normals[index],moving?jawTriangles:triangles);lod.samples++;
                        if(nearest.distance>lod.maximumDistance)
                        {
                            var alternate=FindNearest(point,actual.normals[index],moving?triangles:jawTriangles);lod.maximumDistance=nearest.distance;lod.worstDistancePoint=point;lod.worstDistanceJawWeight=actual.jaw[index];lod.alternativeDistanceAtWorstDistance=alternate.distance;lod.alternativeNormalAtWorstDistance=alternate.angle;
                        }
                        if(nearest.angle>lod.maximumNormalAngle)
                        {
                            var alternate=FindNearest(point,actual.normals[index],moving?triangles:jawTriangles);lod.maximumNormalAngle=nearest.angle;lod.worstNormalPoint=point;lod.worstNormalJawWeight=actual.jaw[index];lod.alternativeDistanceAtWorstNormal=alternate.distance;lod.alternativeNormalAtWorstNormal=alternate.angle;
                        }
                    }
                }
                if(receipt.lods.Any(l=>l.samples<=10||l.maximumDistance>=.00001f||l.maximumNormalAngle>=1))throw new InvalidOperationException("Imported cheek no longer matches the authored reference; keep both LOD diagnostics");
                receipt.status="PASS";
            }
            finally
            {
                File.WriteAllText(Path.Combine(folder,"receipt.json"),JsonUtility.ToJson(receipt,true));if(root!=null){root.GetComponent<AuthoredFishVisual>().ReleasePresentation();UnityEngine.Object.DestroyImmediate(root);}
            }
        }
        static Nearest FindNearest(Vector3 point,Vector3 actualNormal,List<Triangle> triangles)
        {
            float best=float.PositiveInfinity;Vector3 normal=Vector3.zero;
            foreach(var triangle in triangles)
            {
                var bary=ClosestBarycentric(point,triangle.a,triangle.b,triangle.c);var closest=triangle.a*bary.x+triangle.b*bary.y+triangle.c*bary.z;float distance=(closest-point).sqrMagnitude;
                if(distance>=best)continue;best=distance;normal=(triangle.na*bary.x+triangle.nb*bary.y+triangle.nc*bary.z).normalized;
            }
            return new Nearest{distance=Mathf.Sqrt(best),angle=Vector3.Angle(normal,actualNormal)};
        }
        static Surface Read(SkinnedMeshRenderer renderer,Transform root)
        {
            var original=renderer.sharedMesh;var mesh=MouthMeshAblation.WithoutLips(renderer,root,out var ignored);
            try
            {
                int slot=Array.FindIndex(renderer.sharedMaterials,m=>m.name=="Bluefin_Skin"),head=Array.FindIndex(renderer.bones,b=>b.name=="head"),jaw=Array.FindIndex(renderer.bones,b=>b.name=="jaw");if(head<0||jaw<0)throw new InvalidOperationException("Original head/jaw bindings required");
                var matrix=root.worldToLocalMatrix*renderer.localToWorldMatrix;var normalMatrix=matrix.inverse.transpose;
                float Weight(BoneWeight w,int bone)=>(w.boneIndex0==bone?w.weight0:0)+(w.boneIndex1==bone?w.weight1:0)+(w.boneIndex2==bone?w.weight2:0)+(w.boneIndex3==bone?w.weight3:0);
                return new Surface{points=original.vertices.Select(matrix.MultiplyPoint3x4).ToArray(),normals=original.normals.Select(n=>normalMatrix.MultiplyVector(n).normalized).ToArray(),head=original.boneWeights.Select(w=>Weight(w,head)).ToArray(),jaw=original.boneWeights.Select(w=>Weight(w,jaw)).ToArray(),triangles=mesh.GetTriangles(slot)};
            }
            finally{UnityEngine.Object.DestroyImmediate(mesh);}
        }
        static Vector3 ClosestBarycentric(Vector3 p,Vector3 a,Vector3 b,Vector3 c)
        {
            var ab=b-a;var ac=c-a;var ap=p-a;float aa=Vector3.Dot(ab,ab),bb=Vector3.Dot(ac,ac),cross=Vector3.Dot(ab,ac),det=aa*bb-cross*cross;
            if(det>1e-20f)
            {
                float v=(bb*Vector3.Dot(ap,ab)-cross*Vector3.Dot(ap,ac))/det,w=(aa*Vector3.Dot(ap,ac)-cross*Vector3.Dot(ap,ab))/det;
                if(v>=0&&w>=0&&v+w<=1)return new Vector3(1-v-w,v,w);
            }
            Vector3 best=Vector3.zero;float distance=float.PositiveInfinity;
            void Edge(Vector3 x,Vector3 y,Vector3 bx,Vector3 by)
            {var d=y-x;float t=d.sqrMagnitude>1e-20f?Mathf.Clamp01(Vector3.Dot(p-x,d)/d.sqrMagnitude):0;float gap=(p-(x+d*t)).sqrMagnitude;if(gap<distance){distance=gap;best=Vector3.Lerp(bx,by,t);}}
            Edge(a,b,Vector3.right,Vector3.up);Edge(b,c,Vector3.up,Vector3.forward);Edge(c,a,Vector3.forward,Vector3.right);return best;
        }
    }
}
