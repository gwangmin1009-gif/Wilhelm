using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.IO;

public static class NightwireChecks {
    static void Require(bool ok,string note){if(!ok)throw new InvalidOperationException("Nightwire: "+note);}
    [MenuItem("Nightwire/Validate project")]
    public static void Validate(){
        Require(Application.unityVersion.StartsWith("6000.7.1f1"),"Use 6000.7.1f1 for the team check.");
        Require(LayerMask.NameToLayer("Solid")==8,"Solid layer");
        var paths=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        Require(paths.Length==4,"Expected 4 scenes");
        Require(UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline!=null,"URP is missing");
        foreach(var path in paths){
            var scene=SceneManager.GetSceneByPath(path);
            bool keep=scene.isLoaded;
            if(!keep)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try{
                var host=scene.GetRootGameObjects().Select(o=>o.GetComponent<Nightwire.Launcher>()).First(o=>o!=null);
                Require(host.balance!=null&&host.flat!=null&&!ShaderUtil.ShaderHasError(host.flat),path+" balance / shader");
                foreach(var actor in new[]{host.archer,host.guard,host.ranged})
                    Require(actor&&actor.GetComponent<Rigidbody2D>()&&actor.GetComponent<BoxCollider2D>(),path+" actor");
                Require(host.arrow&&host.wall&&host.deck&&host.wall.layer==8&&host.deck.layer==9,path+" terrain");
            }finally{if(!keep)EditorSceneManager.CloseScene(scene,true);}
        }
        Debug.Log("Nightwire: asset validation passed.");
    }
    [MenuItem("Nightwire/Build Windows x64")]
    public static void Build(){
        Validate();
        Directory.CreateDirectory("Builds/Windows");
        var options=new BuildPlayerOptions{
            scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
            target=BuildTarget.StandaloneWindows64,locationPathName="Builds/Windows/Nightwire.exe"
        };
        var report=BuildPipeline.BuildPlayer(options);
        Require(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded,"Build failed");
    }
}