using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace OceanAngler
{
    // A reused button can change from "retrieve" to "record" while a finger
    // is still down. Only complete the role that was actually pressed.
    public sealed class FishingActionButton : Button
    {
        public Func<int> ReadState;
        int displayedState=-1;
        readonly Dictionary<int,int> presses=new Dictionary<int,int>();
        public void DisplayState(int state)
        {if(displayedState!=state){displayedState=state;presses.Clear();}}
        bool Current(out int state)
        {state=ReadState?.Invoke()??-1;return state>=0&&state==displayedState&&IsActive()&&IsInteractable();}
        public override void OnPointerDown(PointerEventData data)
        {
            if(data.button==PointerEventData.InputButton.Left)
            {if(Current(out int state))presses[data.pointerId]=state;else presses.Remove(data.pointerId);}
            base.OnPointerDown(data);
        }
        public override void OnPointerClick(PointerEventData data)
        {
            bool hadPress=presses.TryGetValue(data.pointerId,out int pressed);presses.Remove(data.pointerId);
            if(data.button==PointerEventData.InputButton.Left&&hadPress&&Current(out int state)&&pressed==state)base.OnPointerClick(data);
        }
        public override void OnSubmit(BaseEventData data)
        {if(Current(out _))base.OnSubmit(data);}
        protected override void OnDisable(){presses.Clear();base.OnDisable();}
    }
}
