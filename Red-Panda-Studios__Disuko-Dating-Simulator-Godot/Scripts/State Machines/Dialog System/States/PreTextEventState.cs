using Godot;
using System;
using System.Collections.Generic;

public partial class PreTextEventState : DialogState
{
    private List<StoryEvent> StoryEvents = new List<StoryEvent>();
    private StoryEvent currentEvent;
    public override void Start()
    {
        if (DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Event == null) 
        {
            return;
        }

        foreach (StoryEvent evnt in DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Event)
        {
            if (evnt.isPost)
            {
                continue;
            }
            StoryEvents.Add(evnt);
        }
        LoadNextEvent();
    }

    public void LoadNextEvent()
    {
        if(StoryEvents.Count <= 0) 
        {
            Complete();
            return;
        }

        currentEvent = StoryEvents[0];
        StoryEvents.RemoveAt(0);

        currentEvent.Completed += Complete;
        EventManager.Instance.PlayStoryEvent(currentEvent);
    }

    public override void Complete()
    {
        if (StoryEvents.Count > 0)
        {
            currentEvent.Completed -= Complete;
            LoadNextEvent();
        }

        if (currentEvent != null) 
        {
            currentEvent.Completed -= Complete;
        }

        DialogManager.Instance.ChangeState(new RenderTextState());
    }
}
