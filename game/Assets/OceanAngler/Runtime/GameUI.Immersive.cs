using UnityEngine;
using UnityEngine.UI;
namespace OceanAngler
{
    public sealed partial class GameUI
    {
        float hintBegan;
        FishingPhase hintPhase;
        GameObject hintGroup;
        bool fishingHudBuilt;
        bool fishingHudLeft;
        Vector2 fishingHudSize;
        Button fishingAction,releaseOnly;
        TouchSymbol fishingSymbol;
        RectTransform phaseHud,fightHud,tensionTrack,progressTrack;
        Text catchMoment;
        Vector2 fishingLabelPosition,fishingLabelSize;
        FishingPhase configuredPhase;
        bool configuredHud;
        void GoBack()
        {
            string target=pageTrail.Count>0?pageTrail.Pop():"首页";
            OpenPage(target,false);
        }
        Button IconButton(Transform parent,string title,TouchSymbol.Kind symbol,float x,float y,float w,float h,System.Action click,float iconSize=52,bool phaseAware=false)
        {
            var button=Button(parent,title,x,y,w,h,click,Color.clear,phaseAware);button.name="Touch-"+symbol;button.GetComponent<Image>().raycastTarget=true;button.GetComponent<Image>().canvasRenderer.cullTransparentMesh=false;
            var mark=new GameObject("Symbol",typeof(RectTransform),typeof(TouchSymbol));var rt=mark.GetComponent<RectTransform>();rt.SetParent(button.transform,false);rt.anchorMin=rt.anchorMax=new Vector2(.5f,1);rt.pivot=new Vector2(.5f,1);rt.anchoredPosition=new Vector2(0,-2);rt.sizeDelta=new Vector2(iconSize,iconSize);
            var graphic=mark.GetComponent<TouchSymbol>();graphic.symbol=symbol;graphic.raycastTarget=false;button.targetGraphic=graphic;
            var text=button.GetComponentInChildren<Text>();text.fontSize=17;text.rectTransform.anchoredPosition=new Vector2(0,-iconSize-4);text.rectTransform.sizeDelta=new Vector2(0,h-iconSize-4);text.alignment=TextAnchor.UpperCenter;
            if(h<60)
            {
                rt.anchorMin=rt.anchorMax=new Vector2(0,.5f);rt.pivot=new Vector2(0,.5f);rt.anchoredPosition=new Vector2(0,0);rt.sizeDelta=new Vector2(28,28);
                text.rectTransform.anchoredPosition=new Vector2(29,0);text.rectTransform.sizeDelta=new Vector2(-29,h);text.alignment=TextAnchor.MiddleLeft;
            }
            var outline=text.gameObject.AddComponent<Outline>();outline.effectColor=new Color(0,.04f,.07f,.95f);outline.effectDistance=new Vector2(1,-1);return button;
        }
        RectTransform HudRegion(string name,float x,float y,float w,float h)
        {
            var region=FixedBox(pageRoot,name,Color.clear,x,y,w,h);region.gameObject.AddComponent<HudFootprint>();return region;
        }
        void BuildFishing()
        {
            bool left=game.Progress.Data.settings.leftHanded;
            fishingHudBuilt=true;fishingHudLeft=left;fishingHudSize=new Vector2(Width,Height);configuredHud=false;
            var pause=HudRegion("PauseHUD",left?Width-78:14,12,64,70);
            IconButton(pause,"暂停",TouchSymbol.Kind.Pause,0,0,64,70,()=>{game.Pause(true);Navigate("出海");},40);
            // Navigate("出海") normally retains pause. Opening the pause control
            // must freeze the simulation before replacing a held action.
            float actionWidth=112,actionX=left?14:Width-actionWidth-14;
            var actionRegion=HudRegion("ActionHUD",actionX,Height-128,actionWidth,114);
            fishingAction=IconButton(actionRegion,ActionName(),TouchSymbol.Kind.Rod,0,0,actionWidth,114,MainAction,58,true);((FishingActionButton)fishingAction).ReadState=FishingActionState;actionText=fishingAction.GetComponentInChildren<Text>();fishingSymbol=fishingAction.GetComponentInChildren<TouchSymbol>();
            fishingLabelPosition=actionText.rectTransform.anchoredPosition;fishingLabelSize=actionText.rectTransform.sizeDelta;
            float hintWidth=Mathf.Min(260,Width-actionWidth-44);
            var hint=HudRegion("PhaseHUD",left?Width-hintWidth-14:14,Height-78,hintWidth,66);hintGroup=hint.gameObject;phaseHud=hint;
            phaseText=Label(hint,"",20,Color.white,0,0,-1,34);hintText=Label(hint,"",17,Color.white,0,38,-1,28);
            catchMoment=Label(hint,"",17,Color.white,0,70,-1,28);
            releaseOnly=Button(actionRegion,"记录并放流",0,68,actionWidth,44,game.Release,Navy);releaseOnly.GetComponentInChildren<Text>().fontSize=17;
            foreach(var t in hint.GetComponentsInChildren<Text>()){var shadow=t.gameObject.AddComponent<Outline>();shadow.effectColor=new Color(.01f,.05f,.08f,.95f);shadow.effectDistance=new Vector2(1,-1);}
                var meters=HudRegion("FightHUD",left?Width-242:14,Height-62,228,48);
                fightHud=meters;
                const float tensionWidth=128,progressX=tensionWidth+8,progressWidth=228-progressX;
                tensionText=Label(meters,"",17,Color.white,0,0,tensionWidth,26);progressText=Label(meters,"",17,Color.white,progressX,0,progressWidth,26);
                // Keep values legible against sunlit sand without a HUD panel.
                foreach(var text in new[]{tensionText,progressText}){var outline=text.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.01f,.05f,.08f,.95f);outline.effectDistance=new Vector2(1,-1);}
                var tension=FixedBox(meters,"TensionTrack",Navy,0,28,tensionWidth,8);tensionTrack=tension;tensionFill=Box(tension,"Fill",Teal,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero).GetComponent<Image>();
                // A stationary notch and the !/松手 label encode danger without
                // relying on red/green or a color-only boundary.
                FixedBox(tension,"WarningNotch",Color.white,tensionWidth*.8f-1.5f,-4,3,16);
                var progress=FixedBox(meters,"ProgressTrack",Navy,progressX,28,progressWidth,8);progressTrack=progress;progressFill=Box(progress,"Fill",Gold,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero).GetComponent<Image>();
            ConfigureFishingHud();
        }
        void ConfigureFishingHud()
        {
            var phase=game.Session.Phase;bool fighting=phase==FishingPhase.Fighting,landed=phase==FishingPhase.Landed,easy=game.Session.Assisted;
            if(!configuredHud||configuredPhase!=phase)
            {
                charging=false;
                foreach(var hold in fishingAction.GetComponents<HoldInput>()){hold.changed=null;Destroy(hold);}
                fishingAction.onClick.RemoveAllListeners();fishingAction.onClick.AddListener(MainAction);BindFishingInput(fishingAction);
                configuredPhase=phase;configuredHud=true;
                bool resultChoices=landed&&easy;
                float width=Mathf.Min(landed?260:210,Width-156);
                phaseHud.anchoredPosition=new Vector2(game.Progress.Data.settings.leftHanded?Width-width-14:14,-(Height-(fighting?132:landed?110:78)));
                phaseHud.sizeDelta=new Vector2(width,landed?98:66);
                // Put both result actions inside the existing action region.
                // The fish name/size/celebration keep their readable heights.
                fishingAction.GetComponent<RectTransform>().sizeDelta=new Vector2(112,resultChoices?54:114);
                fishingSymbol.gameObject.SetActive(!resultChoices);
                actionText.rectTransform.anchoredPosition=resultChoices?Vector2.zero:fishingLabelPosition;
                actionText.rectTransform.sizeDelta=resultChoices?new Vector2(0,54):fishingLabelSize;
                actionText.alignment=resultChoices?TextAnchor.MiddleCenter:TextAnchor.UpperCenter;
                fishingAction.GetComponent<Image>().color=resultChoices?Teal:Color.clear;
                fishingAction.targetGraphic=resultChoices?(Graphic)fishingAction.GetComponent<Image>():fishingSymbol;
                catchMoment.gameObject.SetActive(landed);releaseOnly.gameObject.SetActive(landed&&easy);
                if(landed&&game.Session.Catch!=null)catchMoment.text=easy?CatchCelebration():GentleResult(game.Session.Catch);
                fightHud.gameObject.SetActive(fighting);
                tensionTrack.gameObject.SetActive(!easy);tensionText.gameObject.SetActive(!easy);
                progressTrack.anchoredPosition=new Vector2(easy?0:136,-28);progressTrack.sizeDelta=new Vector2(easy?228:92,8);
                progressText.rectTransform.anchoredPosition=new Vector2(easy?0:136,0);progressText.rectTransform.sizeDelta=new Vector2(easy?228:92,26);
                lastTension=lastRetrieve=-1;
                if(hintPhase!=phase){hintPhase=phase;hintBegan=Time.unscaledTime;}
            }
            fishingAction.interactable=phase!=FishingPhase.Casting&&phase!=FishingPhase.Waiting&&!game.Continuing;
            ((FishingActionButton)fishingAction).DisplayState(FishingActionState());
            fishingSymbol.symbol=phase==FishingPhase.Ready||phase==FishingPhase.Bite?TouchSymbol.Kind.Rod:fighting?TouchSymbol.Kind.Reel:landed?TouchSymbol.Kind.Release:phase==FishingPhase.Escaped?TouchSymbol.Kind.Play:TouchSymbol.Kind.Fish;fishingSymbol.SetVerticesDirty();
            actionText.text=ActionName();
        }
        int FishingActionState()=>game.Session.Paused?-1:(int)game.Session.Phase*2+(game.Session.Phase==FishingPhase.Fighting&&game.Session.Assisted&&game.Reeling?1:0);
        string CatchCelebration()
        {
            var caught=game.Session.Catch;bool known=false;float longest=0;
            foreach(var prior in game.Progress.Data.catches)if(prior.fishId==caught.fishId){known=true;longest=Mathf.Max(longest,prior.length);}
            return !known?"新朋友！图鉴又丰富了":caught.length>longest?"比以前更大！新纪录":"又钓到一条！真棒";
        }
        void UpdateImmersiveHint()
        {
            if(hintGroup==null||!Playing)return;
            if(game.Session.Phase==FishingPhase.Landed&&game.Session.Catch!=null)
            {
                var caught=game.Session.Catch;phaseText.text=game.Content.Fish(caught.fishId).name;
                hintText.text=caught.length.ToString("F1")+"厘米 · "+caught.weight.ToString("F2")+"千克";
                if(game.Notice!=null&&game.Notice.StartsWith("暂时无法"))hintText.text="暂时无法保存，请重试。";
            }
            if(game.Session.Phase==FishingPhase.Ready&&game.Notice!=null&&game.Notice.StartsWith("已记录并放流")&&game.Progress.Data.catches.Count>0)
            {
                phaseText.text="已记录并放流";
                hintText.text=game.TripCatches>0?"已钓 "+game.TripCatches+" 条 · "+game.TripSpecies+" 种":"获得 "+game.Progress.Data.catches[game.Progress.Data.catches.Count-1].awardedPoints+" 研究积分";
            }
            bool showRest=game.RestReminder&&game.Session.Phase==FishingPhase.Ready;
            if(showRest)hintText.text="和家人休息一下吧。";
            bool quiet=game.Progress.Data.tutorialComplete&&(game.Session.Phase==FishingPhase.Ready||game.Session.Phase==FishingPhase.Waiting)&&Time.unscaledTime-hintBegan>6;
            hintGroup.SetActive(!quiet||showRest);
        }
        void BuildPauseMenu(bool home)
        {
            Box(pageRoot,"MenuShade",new Color(.01f,.06f,.1f,.56f),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            float w=Mathf.Min(660,Width-24),h=Mathf.Min(334,Height-24),x=(Width-w)/2,y=(Height-h)/2;
            var panel=FixedBox(pageRoot,home?"HomeMenu":"PauseMenu",Panel,x,y,w,h);
            Label(panel,home?"海洋小钓手":"探索已暂停",26,Color.white,20,12,-40,40);
            Label(panel,game.DeveloperMode?"开发者模式 · 全部内容已开放":game.Content.Habitat(game.Progress.Data.habitatId).name+" · 研究积分 "+game.Progress.Data.totalPoints,17,game.DeveloperMode?Gold:Muted,20,53,-40,28);
            float half=(w-52)/2;bool shortMenu=h<324;float primary=shortMenu?76:88,links=shortMenu?130:146,ending=shortMenu?212:240,note=shortMenu?264:294;
            Button(panel,game.RestReminder?"休息好了，继续":"继续探索",20,primary,half,46,()=>{if(game.RestReminder)game.DismissRest();page="出海";focusedFish=null;game.Pause(false);dirty=false;Rebuild();},Teal);
            Button(panel,"海域与装备",32+half,primary,half,46,()=>Navigate("准备"),Navy);
            string[] names={"出海","图鉴","钓具","任务","设置"};TouchSymbol.Kind[] icons={TouchSymbol.Kind.Rod,TouchSymbol.Kind.Book,TouchSymbol.Kind.Reel,TouchSymbol.Kind.Tasks,TouchSymbol.Kind.Settings};float cell=(w-32)/5;
            for(int i=0;i<names.Length;i++){string target=names[i];IconButton(panel,target,icons[i],16+i*cell,links,cell,shortMenu?76:82,()=>Navigate(target),shortMenu?42:48);}
            Button(panel,"结束本次 · 返回准备",20,ending,half,44,()=>Navigate("退出确认"),Navy).GetComponentInChildren<Text>().fontSize=17;
            Button(panel,home?"返回暂停":"返回首页",32+half,ending,half,44,()=>Navigate(home?"出海":"首页"),Navy).GetComponentInChildren<Text>().fontSize=17;
            Label(panel,game.DeveloperProfileNeedsAttention?"测试存档待确认，请在家长区处理。":game.RestReminder?"和家人休息一下，准备好再继续。":"当前探索会保留，点继续才恢复。",17,Muted,20,note,-40,28);
        }
        void BuildExitConfirmation()
        {
            Box(pageRoot,"ExitShade",new Color(.01f,.06f,.1f,.68f),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            float w=Mathf.Min(520,Width-24),h=276;var p=FixedBox(pageRoot,"ExitConfirmation",Panel,(Width-w)/2,(Height-h)/2,w,h);
            Label(p,"结束本次探索？",26,Color.white,22,18,-44,40);
            Label(p,game.Session.Catch!=null?"本次还没记录的鱼会放回海中。\n已有图鉴、记录和研究积分都会保留。":"已有图鉴、记录和研究积分都会保留。\n你可以在准备页再次出海。",18,Muted,22,72,-44,82);
            Button(p,"取消，继续留在这里",22,166,-44,44,()=>Navigate("出海"),Teal).GetComponentInChildren<Text>().fontSize=18;
            Button(p,"确认结束并返回准备",22,222,-44,44,()=>{game.ReturnToPreparation();pageTrail.Clear();OpenPage("准备",false);},Navy).GetComponentInChildren<Text>().fontSize=18;
        }
        void BuildPreparation()
        {
            bool split=PageWidth>=540;float column=split?(PageWidth-56)*.52f:PageWidth-44;
            var p=PagePanel("Preparation",Vector2.zero,Vector2.one,split?202:426);
            var scroll=p.GetComponentInParent<ScrollRect>();var viewport=scroll!=null?scroll.viewport:p;viewport.offsetMin+=new Vector2(0,56);
            if(scroll==null&&split&&viewport.rect.height<202)
            {
                // Short phones scroll the content while departure stays fixed.
                viewport.gameObject.AddComponent<RectMask2D>();
                var content=new GameObject("ScrollableContent",typeof(RectTransform)).GetComponent<RectTransform>();content.SetParent(viewport,false);content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,202);
                scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.viewport=viewport;scroll.content=content;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;p=content;
            }
            Label(p,game.DeveloperMode?"选择海域 · 全部开放":"选择海域",22,Color.white,22,8,column,32);
            bool ready=game.Session.Phase==FishingPhase.Ready;
            for(int i=0;i<game.Content.habitats.Length;i++)
            {
                var habitat=game.Content.habitats[i];bool unlocked=game.Progress.IsUnlocked(habitat.unlockPoints);
                var b=Button(p,habitat.name+(unlocked?"":" · "+habitat.unlockPoints+"分"),22,48+i*50,column,44,()=>game.SelectHabitat(habitat.id),habitat.id==game.Progress.Data.habitatId?Teal:Navy);b.GetComponentInChildren<Text>().fontSize=18;b.interactable=ready&&unlocked;
            }
            float x=split?34+column:22,y=split?8:214,w=split?PageWidth-x-22:PageWidth-44;
            Label(p,game.EasyFishing?"轻松出发就好":"已装备",22,Color.white,x,y,w,32);
            Label(p,game.EasyFishing?"入门钓组也能钓到这里的鱼。\n想换装备时，再去钓具页看看。":game.Content.Gear(game.Progress.Data.rodId).name+"\n"+game.Content.Gear(game.Progress.Data.reelId).name,17,Muted,x,y+38,w,56);
            Button(p,"更换钓具",x,y+100,w,44,()=>Navigate("钓具"),Navy).GetComponentInChildren<Text>().fontSize=18;
            if(MarineHabitat.ResourceFor(game.Progress.Data.habitatId)!=null)Button(p,game.Progress.Data.habitatId=="bay"?"看看海湾":"看看海域",x,y+150,w,44,()=>Navigate("海湾观察"),Navy).GetComponentInChildren<Text>().fontSize=18;
            Button(pageRoot,ready?"开始钓鱼":"返回当前探索",(Width-PageWidth)/2,Height-56,PageWidth,44,()=>{pageTrail.Clear();page="出海";focusedFish=null;game.Pause(false);dirty=false;Rebuild();},Teal).GetComponentInChildren<Text>().fontSize=18;
        }
    }
}
