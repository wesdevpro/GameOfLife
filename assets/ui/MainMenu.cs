using Godot;
using System;

public partial class MainMenu : Control
{
	[Signal]
	public void StartGame()
	{
		start_game.emit();
		hide();
	}
	
	public void ExitGame()
	{
		GetTree().quit();
	}
}
