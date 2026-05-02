using Godot;
using System;

[GlobalClass]
public partial class StoryEvent : Resource
{
    public event Complete Completed;
    public delegate void Complete();

    public virtual bool isPost 
    {
        get { return false; }
    }

    public virtual void Start() { }
    public virtual void Update(float Delta) { }
    public virtual void Select(int sel) { }

    protected void InvokeComplete() 
    {
        Completed?.Invoke();
    }
}
