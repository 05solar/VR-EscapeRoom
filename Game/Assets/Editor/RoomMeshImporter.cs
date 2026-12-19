using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

// Static art only. Source glTFs and their original PBR maps are in ArtSources.
[ScriptedImporter(1,"roommesh")]
public sealed class RoomMeshImporter:ScriptedImporter {
    public override void OnImportAsset(AssetImportContext context){
        using var br=new BinaryReader(File.OpenRead(context.assetPath));
        int count=br.ReadInt32(),indexCount=br.ReadInt32();
        var verts=new Vector3[count];var normals=new Vector3[count];var uv=new Vector2[count];var indices=new int[indexCount];
        Vector3 Vector()=>new Vector3(br.ReadSingle(),br.ReadSingle(),br.ReadSingle());
        for(int i=0;i<count;i++){
            verts[i]=Vector();normals[i]=Vector();uv[i]=new Vector2(br.ReadSingle(),br.ReadSingle());
        }
        for(int i=0;i<indexCount;i++)indices[i]=br.ReadInt32();
        var mesh=new Mesh{name=Path.GetFileNameWithoutExtension(context.assetPath)};
        if(count>65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices=verts;mesh.normals=normals;mesh.uv=uv;mesh.triangles=indices;
        mesh.RecalculateBounds();mesh.RecalculateTangents();
        context.AddObjectToAsset("Mesh",mesh);context.SetMainObject(mesh);
    }
}
public class RoomMaps:AssetPostprocessor {
    void OnPreprocessTexture(){
        if(!assetPath.StartsWith("Assets/Resources/Art/"))return;
        var t=(TextureImporter)assetImporter;
        t.sRGBTexture=assetPath.Contains("_Diffuse");
        t.textureType=TextureImporterType.Default;
        t.mipmapEnabled=true;t.anisoLevel=6;
        t.maxTextureSize=assetPath.Contains("_arm.")||assetPath.Contains("_Rough.")?512:1024;
        t.textureCompression=TextureImporterCompression.CompressedHQ;
    }
}
