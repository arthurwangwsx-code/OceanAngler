using System;
using System.Linq;
namespace OceanAngler
{
    // One selection path for the actual controller and balance simulation.
    // Easy fishing favours discoveries and avoids the most recent fish. It
    // still selects real catalogue species and keeps random catch dimensions.
    public static class EncounterSelection
    {
        public static FishDefinition Choose(ContentCatalog catalog,ProgressData progress,Random random)
        {
            if(catalog==null)throw new ArgumentNullException(nameof(catalog));
            if(progress==null)throw new ArgumentNullException(nameof(progress));
            if(random==null)throw new ArgumentNullException(nameof(random));
            var pool=catalog.fish.Where(f=>f.habitatId==progress.habitatId).ToArray();
            if(pool.Length==0)throw new InvalidOperationException("Habitat has no catchable fish");
            if(!progress.tutorialComplete)return pool[0];
            if(!progress.settings.assisted)return pool[random.Next(pool.Length)];
            var last=progress.catches.LastOrDefault(c=>c.habitatId==progress.habitatId)?.fishId;
            var counts=new int[pool.Length];int total=0;
            for(int i=0;i<pool.Length;i++)
            {
                if(pool.Length>1&&pool[i].id==last)continue;
                counts[i]=progress.catches.Exists(c=>c.fishId==pool[i].id)?1:3;total+=counts[i];
            }
            int draw=random.Next(total);
            for(int i=0;i<pool.Length;i++){draw-=counts[i];if(draw<0)return pool[i];}
            throw new InvalidOperationException("Encounter weights exhausted");
        }
    }
}
