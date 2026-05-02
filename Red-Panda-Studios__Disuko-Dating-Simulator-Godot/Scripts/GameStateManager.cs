using Godot;
using System;
using System.Collections.Generic;

public partial class GameStateManager : Node
{
    public static GameStateManager Instance { get; private set; }
    private Dictionary<string, Variant> globalVariables = new Dictionary<string, Variant>();

    public override void _Ready()
    {
        if (Instance != null) 
        {
            QueueFree();
            return;
        }
        Instance = this;
    }

    public void SetString(string parameter, string value) 
    {
        if (parameter == string.Empty) 
        {
            GD.PrintErr("String value is empty!");
            return;
        }

        if (!globalVariables.ContainsKey(parameter)) 
        {
            globalVariables.Add(parameter, value);
            return;
        }

        if (globalVariables[parameter].Obj == null)
        {
            GD.PrintErr("Value is null!");
            return;
        }

        if (globalVariables[parameter].Obj.GetType() != typeof(string))
        {
            GD.PrintErr("Value is not typeof(string)");
            return;
        }

        globalVariables[parameter] = value;
    }

    public void SetInt(string parameter, int value)
    {
        if (parameter == string.Empty)
        {
            GD.PrintErr("String value is empty!");
            return;
        }

        if (!globalVariables.ContainsKey(parameter))
        {
            globalVariables.Add(parameter, value);
            return;
        }

        if (globalVariables[parameter].Obj == null)
        {
            GD.PrintErr("Value is null!");
            return;
        }

        if (globalVariables[parameter].Obj.GetType() != typeof(int))
        {
            GD.PrintErr("Value is not typeof(string)");
            return;
        }

        globalVariables[parameter] = value;
    }

    public Variant GetValue(string parameter) => globalVariables[parameter];
}
