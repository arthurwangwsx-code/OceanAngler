using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace OceanAngler
{
    public sealed partial class RuntimeSmoke
    {
        [Serializable] sealed class JoyfulResult
        {
            public string status,scope;public string[] failures;
            public int rounds,cacheMaximum,reusedModels,frameSamples;
            public float medianFrameMs,p95FrameMs,maxFrameMs;
            public List<HudSample> hud;
        }
        List<float> joyfulFrames;
        JoyfulResult joyfulResult;
        public IEnumerator RunJoyfulReview(string outputFolder,bool captureFrames,bool quitProcess=false)
        {
            // Player Start coroutines may run before GameUI.Start/Update builds
            // the first page. Observe a laid-out page before issuing UI taps.
            yield return null;yield return null;
            Canvas.ForceUpdateCanvases();
            folder=Path.GetFullPath(outputFolder);if(Directory.Exists(folder))throw new InvalidOperationException("Fresh joyful output required");Directory.CreateDirectory(folder);
            game=GetComponent<GameController>();began=Time.realtimeSinceStartup;finished=false;journeyMode=true;gearReviewMode=false;journeyQuit=false;completeContent=false;hudSamples.Clear();
            receipt=new Receipt{captureEnabled=captureFrames,requestedRounds=20,scope="Default easy fishing via visible EventSystem taps, actual runtime clock and save commits; no OS touch, child, physical performance or final art qualification"};
            joyfulFrames=new List<float>();joyfulResult=new JoyfulResult{scope=captureFrames?"At most 36000 native frame samples including QA/UI/screenshot overhead; no before/after or physical-device performance claim":"Headless UI/logic only: no frame-performance samples or rendered acceptance"};
            var stack=new Stack<IEnumerator>();stack.Push(JoyfulReview());
            while(stack.Count>0&&!finished)
            {
                object next=null;bool moved=false;Exception failure=null;
                try{moved=stack.Peek().MoveNext();if(moved)next=stack.Peek().Current;}catch(Exception e){failure=e;}
                if(failure!=null){receipt.failures.Add("joyful-exception:"+failure.GetType().Name+":"+failure.Message);break;}
                if(!moved){(stack.Pop() as IDisposable)?.Dispose();continue;}if(next is IEnumerator nested)stack.Push(nested);else yield return next;
            }
            while(stack.Count>0)(stack.Pop() as IDisposable)?.Dispose();
            joyfulResult.status=receipt.failures.Count==0?"PASS":"FAIL";joyfulResult.failures=receipt.failures.ToArray();joyfulResult.rounds=receipt.completedRounds;joyfulResult.hud=hudSamples;
            joyfulFrames.Sort();joyfulResult.frameSamples=joyfulFrames.Count;
            if(joyfulFrames.Count>0){joyfulResult.medianFrameMs=joyfulFrames[joyfulFrames.Count/2];joyfulResult.p95FrameMs=joyfulFrames[Mathf.Min(joyfulFrames.Count-1,(int)(joyfulFrames.Count*.95f))];joyfulResult.maxFrameMs=joyfulFrames[joyfulFrames.Count-1];}
            joyfulFrames=null;File.WriteAllText(Path.Combine(folder,"joyful.json"),JsonUtility.ToJson(joyfulResult,true));
            FinishJourney();if(quitProcess)Application.Quit(receipt.failures.Count==0?0:1);
        }
        int FishingHudIdentity()=>FindObjectsByType<HudFootprint>(FindObjectsSortMode.None).Single(h=>h.name=="PauseHUD").transform.parent.GetInstanceID();
        IEnumerator JoyfulReview()
        {
            var args=LaunchArguments.Get();int rootIndex=Array.IndexOf(args,"--ocean-save-root");JourneyRequire(rootIndex>=0&&rootIndex+1<args.Length,"joyful-explicit-qa-root");
            string saveRoot=Path.GetFullPath(args[rootIndex+1]),save=Path.Combine(saveRoot,"ocean-progress.json");
            JourneyRequire(saveRoot.Contains("unity-test-saves")||Path.GetFileName(saveRoot).StartsWith("qa-"),"joyful-synthetic-fixture-only");
            JourneyRequire(!game.DeveloperMode&&game.Progress.Data.catches.Count==0&&game.EasyFishing,"joyful-fresh-default-normal-profile");
            // Establish real save files before exercising a failed atomic write.
            game.Configure(s=>s.assisted=true);
            yield return TapForReview("海域与装备");yield return TapForReview("开始钓鱼");yield return JourneyFrame("joyful-ready");
            var identities=new Dictionary<string,int>();string cacheHabitat=null;var visited=new HashSet<string>();
            for(int round=1;round<=20;round++)
            {
                string desired=game.Progress.IsUnlocked(1800)?"slope":game.Progress.IsUnlocked(900)?"channel":"bay";
                if(desired!=game.Progress.Data.habitatId)
                {
                    yield return TapForReview("暂停",true);yield return TapForReview("海域与装备",true);yield return TapForReview(game.Content.Habitat(desired).name,true);yield return TapForReview("开始钓鱼",true);
                }
                visited.Add(game.Progress.Data.habitatId);if(cacheHabitat!=game.Progress.Data.habitatId){identities.Clear();cacheHabitat=game.Progress.Data.habitatId;}
                int pointsBefore=game.Progress.Data.totalPoints;
                if(!game.Continuing&&game.Session.Phase==FishingPhase.Ready)yield return TapForReview("点一下抛竿",true);
                int hud=FishingHudIdentity();float deadline=Time.realtimeSinceStartup+12;
                while(game.Session.Phase!=FishingPhase.Fighting&&Time.realtimeSinceStartup<deadline)
                {JourneyRequire(FishingHudIdentity()==hud,"joyful-hud-reused-before-hook");yield return null;}
                JourneyRequire(game.Session.Phase==FishingPhase.Fighting&&game.Session.Assisted,"joyful-automatic-hook-"+round);
                // Observe the controller's phase only after the real UI has
                // processed it; coroutine/Update ordering is not fixed.
                yield return null;yield return null;
                JourneyRequire(!game.Reeling&&game.Session.Progress==0,"joyful-retrieve-needs-explicit-tap-"+round);
                CheckImmersiveHud();if(round==1)yield return JourneyFrame("joyful-hooked");
                var world=GetComponent<OceanWorld>();string fishId=game.Session.Catch.fishId;int identity=world.TargetFish.GetInstanceID();
                if(identities.TryGetValue(fishId,out int earlier)){JourneyRequire(earlier==identity,"joyful-real-fish-model-reused-"+round);joyfulResult.reusedModels++;}else identities.Add(fishId,identity);
                joyfulResult.cacheMaximum=Mathf.Max(joyfulResult.cacheMaximum,world.CachedFishCount);JourneyRequire(world.CachedFishCount<=4,"joyful-model-cache-bounded");
                yield return TapForReview("点一下收鱼",true);JourneyRequire(game.Reeling,"joyful-single-tap-latches-retrieve");
                if(round==1||round==4)
                {
                    yield return new WaitForSecondsRealtime(.3f);
                    if(round==4)
                    {
                        var stale=Find("收鱼中 · 点一下停",true);var touch=JoyfulPress(stale,44);game.SendMessage("OnApplicationFocus",false);
                        ExecuteEvents.Execute(stale.gameObject,touch,ExecuteEvents.pointerUpHandler);ExecuteEvents.Execute(stale.gameObject,touch,ExecuteEvents.pointerClickHandler);
                        JourneyRequire(game.Session.Paused&&!game.Reeling,"joyful-focus-late-tap-cannot-resume");yield return null;yield return null;
                    }
                    else yield return TapForReview("暂停",true);
                    float frozen=game.Session.Progress;
                    yield return new WaitForSecondsRealtime(.25f);JourneyRequire(game.Session.Paused&&!game.Reeling&&!game.Continuing&&game.Session.Progress==frozen,"joyful-pause-stops-all-actions");
                    yield return TapForReview("继续探索",true);JourneyRequire(!game.Reeling,"joyful-resume-does-not-replay-tap");yield return TapForReview("点一下收鱼",true);hud=FishingHudIdentity();
                }
                Button deferred=null;PointerEventData deferredTouch=null;
                if(round==3){deferred=Find("收鱼中 · 点一下停",true);deferredTouch=JoyfulPress(deferred,33);}
                deadline=Time.realtimeSinceStartup+12;
                while(game.Session.Phase!=FishingPhase.Landed&&Time.realtimeSinceStartup<deadline)
                {JourneyRequire(FishingHudIdentity()==hud,"joyful-hud-reused-through-retrieve");yield return null;}
                JourneyRequire(game.Session.Phase==FishingPhase.Landed,"joyful-landed-"+round);yield return null;yield return null;
                if(deferred!=null)
                {
                    ExecuteEvents.Execute(deferred.gameObject,deferredTouch,ExecuteEvents.pointerUpHandler);ExecuteEvents.Execute(deferred.gameObject,deferredTouch,ExecuteEvents.pointerClickHandler);
                    JourneyRequire(game.Session.Phase==FishingPhase.Landed&&!game.Continuing&&game.Progress.Data.catches.Count==round-1,"joyful-held-retrieve-cannot-record-next-phase");
                }
                JourneyRequire(!game.Reeling&&game.Session.Elapsed<15,"joyful-short-real-runtime-catch-"+round);CheckImmersiveHud();
                var caught=game.Session.Catch;float seconds=game.Session.Elapsed;
                if(round==1)
                {
                    yield return JourneyFrame("joyful-first-fish");byte[] before=File.ReadAllBytes(save);Directory.CreateDirectory(save+".tmp");
                    try
                    {
                        yield return TapForReview("记录再钓",true);
                        JourneyRequire(game.Session.Phase==FishingPhase.Landed&&!game.Continuing&&game.TripCatches==0&&game.Progress.Data.catches.Count==0&&File.ReadAllBytes(save).SequenceEqual(before),"joyful-failed-save-keeps-fish-and-ledger");
                        yield return JourneyFrame("joyful-save-retry");
                    }
                    finally{Directory.Delete(save+".tmp");}
                }
                yield return TapForReview(round==20?"记录并放流":"记录再钓",true);
                int committed=game.Progress.Data.totalPoints;game.ReleaseAndContinue();
                JourneyRequire(game.Progress.Data.catches.Count==round&&game.Progress.Data.totalPoints==committed&&game.TripCatches==round,"joyful-one-real-record-and-no-duplicate-"+round);
                JourneyRequire(game.Progress.Data.catches.Sum(c=>c.awardedPoints)==committed,"joyful-points-ledger-"+round);
                receipt.rounds.Add(new JourneyRound{number=round,fishId=fishId,habitatId=caught.habitatId,mode=caught.mode,pointsBefore=pointsBefore,pointsAfter=committed,elapsedSeconds=seconds,skillPoints=caught.skillPoints});receipt.completedRounds=round;
                if(round==2)
                {
                    JourneyRequire(game.Continuing,"joyful-continuation-queued-only-after-save");yield return TapForReview("暂停",true);yield return new WaitForSecondsRealtime(2.7f);
                    JourneyRequire(game.Session.Phase==FishingPhase.Ready&&!game.Continuing&&!game.Reeling,"joyful-pause-cancels-next-cast");yield return TapForReview("继续探索",true);
                }
                if(round==10||round==20)yield return JourneyFrame("joyful-after-"+round);
            }
            JourneyRequire(!game.Continuing&&game.Session.Phase==FishingPhase.Ready,"joyful-stop-option-keeps-control");
            JourneyRequire(visited.Count==3,"joyful-three-seas-through-real-unlocks");JourneyRequire(joyfulResult.reusedModels>0,"joyful-some-actual-model-reuse");
            receipt.pixelsPerPoint=DisplayMetrics.PixelsPerPoint;receipt.safeWidthPoints=DisplayMetrics.SafeArea.width/DisplayMetrics.PixelsPerPoint;receipt.safeHeightPoints=DisplayMetrics.SafeArea.height/DisplayMetrics.PixelsPerPoint;
            game.Pause(true);
        }
        PointerEventData JoyfulPress(Button button,int id)
        {
            Canvas.ForceUpdateCanvases();var rect=button.GetComponent<RectTransform>();var point=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
            var data=new PointerEventData(EventSystem.current){position=point,pointerId=id,button=PointerEventData.InputButton.Left};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
            JourneyRequire(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==button,"joyful-deferred-press-hits-visible-action");ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerDownHandler);return data;
        }
    }
}
