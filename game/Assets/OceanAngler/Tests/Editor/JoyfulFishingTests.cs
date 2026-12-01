using System;
using System.Linq;
using NUnit.Framework;
namespace OceanAngler.Tests
{
    public sealed class JoyfulFishingTests
    {
        static float CatchOne(ContentCatalog catalog,FishDefinition fish,ProgressData data)
        {
            var session=new FishingSession();session.Cast(fish,data,catalog,new Random(5));
            for(int tick=0;tick<450&&session.Phase!=FishingPhase.Landed;tick++)
            {
                // No strike input or gear tuning. Retrieval begins when the
                // automatic hook presents the child's single retrieve action.
                session.Tick(1f/30,session.Phase==FishingPhase.Fighting);
                Assert.That(session.Phase,Is.Not.EqualTo(FishingPhase.Escaped));
                Assert.That(session.Tension,Is.LessThan(.8f));
            }
            Assert.That(session.Phase,Is.EqualTo(FishingPhase.Landed),fish.id);
            Assert.That(session.Catch.fishId,Is.EqualTo(fish.id));
            Assert.That(session.Catch.weight,Is.InRange(fish.minWeight,fish.maxWeight));
            Assert.That(session.Catch.mode,Is.EqualTo("assisted"));return session.Elapsed;
        }
        [Test] public void StarterEquipmentCatchesEverySpeciesWithinFifteenSecondsWithoutStrikeOrTensionManagement()
        {
            var catalog=ContentCatalog.Load();
            foreach(var fish in catalog.fish)
            {
                var data=new ProgressData{tutorialComplete=true,habitatId=fish.habitatId};
                float duration=CatchOne(catalog,fish,data);Assert.That(duration,Is.InRange(6,15),fish.id);
            }
        }
        [Test] public void EasyFishingGearChoiceCannotChangeTheTimeToCatch()
        {
            var catalog=ContentCatalog.Load();var fish=catalog.Fish("trevally");float baseline=CatchOne(catalog,fish,new ProgressData());
            foreach(var gear in catalog.gear)
            {
                var data=new ProgressData();
                switch(gear.category){case "rod":data.rodId=gear.id;break;case "reel":data.reelId=gear.id;break;case "line":data.lineId=gear.id;break;case "lure":data.lureId=gear.id;break;}
                Assert.That(CatchOne(catalog,fish,data),Is.EqualTo(baseline).Within(.04f),gear.id);
            }
        }
        [Test] public void AutomaticHookStillWaitsForTheChildToStartRetrievingAndPauseFreezesIt()
        {
            var catalog=ContentCatalog.Load();var session=new FishingSession();session.Cast(catalog.Fish("trevally"),new ProgressData(),catalog,new Random(7));
            for(int tick=0;tick<600;tick++)session.Tick(1f/30,false);
            Assert.That(session.Phase,Is.EqualTo(FishingPhase.Fighting));Assert.That(session.Progress,Is.Zero);
            session.Paused=true;for(int tick=0;tick<600;tick++)session.Tick(1f/30,true);
            Assert.That(session.Progress,Is.Zero);session.Paused=false;
            for(int tick=0;tick<240&&session.Phase!=FishingPhase.Landed;tick++)session.Tick(1f/30,true);
            Assert.That(session.Phase,Is.EqualTo(FishingPhase.Landed));
        }
        [Test] public void EasyEncountersAvoidImmediateRepeatsWithoutIntroducingProtectedSpeciesOrMutatingTheLedger()
        {
            var catalog=ContentCatalog.Load();var random=new Random(73);
            foreach(var habitat in catalog.habitats)
            {
                var data=new ProgressData{tutorialComplete=true,habitatId=habitat.id};string last=null;var seen=new System.Collections.Generic.HashSet<string>();
                for(int draw=0;draw<120;draw++)
                {
                    int count=data.catches.Count;var fish=EncounterSelection.Choose(catalog,data,random);
                    Assert.That(data.catches.Count,Is.EqualTo(count));Assert.That(fish.id,Is.Not.EqualTo(last));
                    Assert.That(fish.habitatId,Is.EqualTo(habitat.id));Assert.That(catalog.observations.Any(o=>o.id==fish.id),Is.False);
                    seen.Add(fish.id);data.catches.Add(new CatchRecord{fishId=fish.id,habitatId=habitat.id});last=fish.id;
                }
                Assert.That(seen.Count,Is.EqualTo(4));Assert.That(data.totalPoints,Is.Zero);
            }
        }
    }
}
