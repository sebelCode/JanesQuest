using Godot;
using System;

public partial class Level : Node2D
{

	[Export]
	public Marker2D SpawnPoint;

	[Export]
	public TileMapLayer Terrain;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("Helloooo?");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
