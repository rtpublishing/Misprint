using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
public static class PrintEdition {
    [MenuItem("MISPRINT/Build Windows edition")]
    public static void Build() {
        SyncCredits();
        string path = "Assets/Midnight.unity";
        if(!File.Exists(path)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Night desk").AddComponent<Misprint>();
            EditorSceneManager.SaveScene(scene,path);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        PlayerSettings.companyName="M2";
        PlayerSettings.productName="MISPRINT";
        var icons=new Texture2D[]{AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Newsstand.png")};
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,icons,IconKind.Application);
        PlayerSettings.defaultScreenWidth=1600;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.colorSpace=ColorSpace.Gamma;
        var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Print pipeline.asset");
        if(pipeline==null){
            var data=ScriptableObject.CreateInstance<UniversalRendererData>();
            data.renderingMode=RenderingMode.Forward;
            AssetDatabase.CreateAsset(data,"Assets/Ink renderer.asset");
            pipeline=UniversalRenderPipelineAsset.Create(data);
            pipeline.supportsHDR=false;pipeline.msaaSampleCount=1;
            pipeline.supportsCameraDepthTexture=false;pipeline.supportsCameraOpaqueTexture=false;
            AssetDatabase.CreateAsset(pipeline,"Assets/Print pipeline.asset");
        }
        GraphicsSettings.defaultRenderPipeline=pipeline;
        int previous=QualitySettings.GetQualityLevel();
        for(int i=0;i<QualitySettings.names.Length;i++){
            QualitySettings.SetQualityLevel(i,false);QualitySettings.renderPipeline=pipeline;
        }
        QualitySettings.SetQualityLevel(previous,false);
        foreach(var name in new[]{"Ink","Cast"}){
        var tex=AssetImporter.GetAtPath("Assets/Resources/"+name+".png") as TextureImporter;
        tex.maxTextureSize=4096; tex.mipmapEnabled=false;tex.textureCompression=TextureImporterCompression.Uncompressed;
        tex.alphaIsTransparency=true;tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
        if(AssetDatabase.WriteImportSettingsIfDirty(tex.assetPath))AssetDatabase.ImportAsset(tex.assetPath);
        }
        foreach(var img in Directory.GetFiles("Assets/Resources/Streets","*.jpg")){
            var wall=AssetImporter.GetAtPath(img.Replace('\\','/')) as TextureImporter;
            if(wall==null)continue;
            wall.maxTextureSize=4096;wall.mipmapEnabled=true;wall.npotScale=TextureImporterNPOTScale.None;
            wall.filterMode=FilterMode.Trilinear;wall.wrapMode=TextureWrapMode.Clamp;
            AssetDatabase.WriteImportSettingsIfDirty(wall.assetPath);
        }
        var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var input=settings.FindProperty("activeInputHandler");
        if(input!=null){input.intValue=1;settings.ApplyModifiedPropertiesWithoutUndo();}
        AssetDatabase.SaveAssets();
        var staging=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-staging")>=0;
        var target=Path.GetFullPath(staging?"../Workshop/Trial/Play/MISPRINT.exe":"../Play/MISPRINT.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(target));
        var result=BuildPipeline.BuildPlayer(new[]{path},target,BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception(result.summary.result.ToString());
        Debug.Log("EDITION READY "+target);
    }
    // Keep attribution in one file for both editions. Also runs for Build Profiles.
    [InitializeOnLoadMethod]
    static void PrepareCredits() => EditorApplication.delayCall+=SyncCredits;
    static void SyncCredits(){
        const string destination="Assets/Resources/Credits.txt";
        string source=File.ReadAllText("../CREDITS.md");
        if(File.Exists(destination)&&File.ReadAllText(destination)==source)return;
        File.WriteAllText(destination,source);
        AssetDatabase.ImportAsset(destination,ImportAssetOptions.ForceSynchronousImport);
    }
}
