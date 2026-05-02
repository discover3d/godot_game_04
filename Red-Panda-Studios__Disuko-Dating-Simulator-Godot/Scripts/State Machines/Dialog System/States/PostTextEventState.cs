using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

public partial class PostTextEventState : DialogState
{
    private List<StoryEvent> StoryEvents = new List<StoryEvent>();
    private StoryEvent currentEvent;
    private bool isEnd = false;
    private bool hasResponse;
    private bool hasSpecial;
    public override void Start()
    {
        if (DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Event == null)
        {
            GD.Print("No events...");
            return;
        }
        foreach (StoryEvent evnt in DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Event) 
        {
            GD.Print("events...");
            if (!evnt.isPost) 
            {
                continue;
            }

            if (evnt.GetType() == typeof(ResponseEvent) || evnt.GetType() == typeof(IceCreamFlavorEvent)) 
            {
                hasResponse = true;
            }

            if (evnt.GetType() == typeof(BitFightersEvent) || evnt.GetType() == typeof(SceneSwapEvent)) 
            {
                hasSpecial = true;
            }

            StoryEvents.Add(evnt);
        }
        if (DialogManager.Instance.currentScene.Scene.Length - 1 <= DialogManager.Instance.CurrentPosition) 
        {
            isEnd = true;
        }
        LoadNextEvent();
    }

    public void LoadNextEvent() 
    {
        if (StoryEvents.Count <= 0)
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

        if (!isEnd) 
        {
            DialogManager.Instance.IncrementPosition();
        }

        if (isEnd && !hasSpecial && !hasResponse && DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Branch.Length > 0) 
        {
            GD.Print("Swapping to branch: " + DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Branch + " Scene: " + DialogManager.Instance.currentScene.SceneId);
            ScenePlay scene = StoryManager.Instance.GetScenePlay(DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Branch, DialogManager.Instance.currentScene.SceneId);

            DialogManager.Instance.LoadDeck(scene);

            DialogManager.Instance.ChangeState(new LoadTextState());
            return;
        }

        DialogManager.Instance.ChangeState(new LoadTextState());
    }

    public override void Select(int index)
    {
        EventManager.Instance.PulseSelect(index);
    }
}
