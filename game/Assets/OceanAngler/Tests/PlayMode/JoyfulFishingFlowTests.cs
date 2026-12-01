using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace OceanAngler.Tests
{
    public sealed class JoyfulFishingFlowTests
    {
        [Serializable] sealed class Result{public string status;public string[] failures;public int completedRounds;}
        Scene scene;
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(scene.IsValid()&&scene.isLoaded){var empty=SceneManager.CreateScene("AfterJoyfulFishing");SceneManager.SetActiveScene(empty);yield return SceneManager.UnloadSceneAsync(scene);}
        }
        [UnityTest,Timeout(480000)] public IEnumerator TwentyVisibleTapCatchesPreservePauseFailureLedgerAndSceneReload()
        {
            var args=LaunchArguments.Get();int index=Array.IndexOf(args,"--ocean-save-root");Assert.That(index,Is.GreaterThanOrEqualTo(0));string root=Path.GetFullPath(args[index+1]);Assert.That(root,Does.Contain("unity-test-saves"));
            Assert.That(File.Exists(Path.Combine(root,"ocean-progress.json")),Is.False,"Fresh isolated fixture required");
            yield return SceneManager.LoadSceneAsync("Bay",LoadSceneMode.Single);scene=SceneManager.GetSceneByName("Bay");yield return null;yield return null;
            var game=UnityEngine.Object.FindFirstObjectByType<GameController>();string output=Path.Combine(root,"joyful-flow");
            yield return game.GetComponent<RuntimeSmoke>().RunJoyfulReview(output,false);
            var result=JsonUtility.FromJson<Result>(File.ReadAllText(Path.Combine(output,"receipt.json")));
            Assert.That(result.status,Is.EqualTo("PASS"),string.Join("\n",result.failures));Assert.That(result.completedRounds,Is.EqualTo(20));
            int points=game.Progress.Data.totalPoints;byte[] saved=File.ReadAllBytes(Path.Combine(root,"ocean-progress.json"));
            yield return SceneManager.LoadSceneAsync("Bay",LoadSceneMode.Single);scene=SceneManager.GetSceneByName("Bay");yield return null;yield return null;game=UnityEngine.Object.FindFirstObjectByType<GameController>();
            Assert.That(game.Progress.Data.catches.Count,Is.EqualTo(20));Assert.That(game.Progress.Data.totalPoints,Is.EqualTo(points));
            Assert.That(game.Session.Paused,Is.True);Assert.That(game.Reeling||game.Continuing||game.DeveloperMode,Is.False);
            Assert.That(File.ReadAllBytes(Path.Combine(root,"ocean-progress.json")),Is.EqualTo(saved));
        }
    }
}
