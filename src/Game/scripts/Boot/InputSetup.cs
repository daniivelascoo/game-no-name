using Godot;

namespace LaUltimaLlama.Game.Boot;

/// <summary>Acciones de control. Se registran en código para que teclado y mando estén siempre definidos.</summary>
public static class InputSetup
{
    public const string Left = "move_left", Right = "move_right", Up = "move_up", Down = "move_down";
    public const string Attack1 = "attack_1", Attack2 = "attack_2", Attack3 = "attack_3", Attack4 = "attack_4";
    public const string Dash = "dash", Interact = "interact", Lantern = "lantern", Map = "map", Back = "back";

    public static void Register()
    {
        Add(Left, Key.A, Key.Left, joyAxis: (JoyAxis.LeftX, -1));
        Add(Right, Key.D, Key.Right, joyAxis: (JoyAxis.LeftX, 1));
        Add(Up, Key.W, Key.Up, joyAxis: (JoyAxis.LeftY, -1));
        Add(Down, Key.S, Key.Down, joyAxis: (JoyAxis.LeftY, 1));
        Add(Attack1, Key.J, joyButton: JoyButton.X);
        Add(Attack2, Key.K, joyButton: JoyButton.A);
        Add(Attack3, Key.L, joyButton: JoyButton.B);
        Add(Attack4, Key.I, joyButton: JoyButton.Y);
        Add(Dash, Key.Space, joyButton: JoyButton.RightShoulder);
        Add(Interact, Key.E, joyButton: JoyButton.LeftShoulder);
        Add(Lantern, Key.F, joyButton: JoyButton.Back);
        Add(Map, Key.Tab, joyButton: JoyButton.Start);
        Add(Back, Key.Escape);
    }

    private static void Add(string action, Key key, Key? alt = null, JoyButton? joyButton = null, (JoyAxis Axis, float Value)? joyAxis = null)
    {
        if (InputMap.HasAction(action)) return;
        InputMap.AddAction(action, 0.3f);
        InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = key });
        if (alt is { } a) InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = a });
        if (joyButton is { } b) InputMap.ActionAddEvent(action, new InputEventJoypadButton { ButtonIndex = b });
        if (joyAxis is { } j) InputMap.ActionAddEvent(action, new InputEventJoypadMotion { Axis = j.Axis, AxisValue = j.Value });
    }
}
