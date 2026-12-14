using Godot;
using System;

[GlobalClass]
public partial class Controller : Node
{

	public bool IsActionPressed(string action)
	{
		return Input.IsActionPressed(action);
	}

	public bool IsActionJustPressed(string action)
	{
		return Input.IsActionJustPressed(action);
	}

	public bool IsActionJustReleased(string action)
	{
		return Input.IsActionJustReleased(action);
	}

	public float GetActionStrength(string action)
	{
		return Input.GetActionStrength(action);
	}

	public float GetAxis(string negativeAction, string positiveAction)
	{
		return -Input.GetActionStrength(negativeAction) + Input.GetActionStrength(positiveAction);
	}
}
