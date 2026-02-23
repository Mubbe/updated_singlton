using Godot;
using System;

public partial class Menu : Node3D, Injection
{
    private LevelManager manager;
    public override void _Ready()
    {

    }
    public void Injection(LevelManager levelManager)
    {
        manager = levelManager;
    }
    void _on_play_pressed()
	{
        manager.loadscene(2);
    }

    void _on_options_pressed()
    {
        manager.loadscene(1);
    }

    void _on_exit_pressed()
    {
        GetTree().Quit();
    }

}
