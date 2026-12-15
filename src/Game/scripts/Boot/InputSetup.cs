using Godot;

namespace LaUltimaLlama.Game.Boot;

/// <summary>Acciones de control. Se registran en código para que teclado y mando estén siempre definidos.</summary>
public static class InputSetup
{
    public const string Left = "move_left", Right = "move_right", Up = "move_up", Down = "move_down";
    public const string Attack1 = "attack_1", Attack2 = "attack_2", Attack3 = "attack_3", Attack4 = "attack_4";
    public const string Basic = "basic_attack";
    public const string Dash = "dash", Interact = "interact", Lantern = "lantern", Map = "map", Back = "back";
    public const string AimLeft = "aim_left", AimRight = "aim_right", AimUp = "aim_up", AimDown = "aim_down";

    public static void Register()
    {
        Add(Left, Key.A, Key.Left, joyAxis: (JoyAxis.LeftX, -1));
        Add(Right, Key.D, Key.Right, joyAxis: (JoyAxis.LeftX, 1));
        Add(Up, Key.W, Key.Up, joyAxis: (JoyAxis.LeftY, -1));
        Add(Down, Key.S, Key.Down, joyAxis: (JoyAxis.LeftY, 1));
        // GDD §4: ataque básico con clic izquierdo (RT) y habilidades de la barra en 1-4 (X, A, B, Y).
        Add(Basic, null, joyAxis: (JoyAxis.TriggerRight, 1), mouse: MouseButton.Left);
        Add(Attack1, Key.Key1, joyButton: JoyButton.X);
        Add(Attack2, Key.Key2, joyButton: JoyButton.A);
        Add(Attack3, Key.Key3, joyButton: JoyButton.B);
        Add(Attack4, Key.Key4, joyButton: JoyButton.Y);
        Add(AimLeft, null, joyAxis: (JoyAxis.RightX, -1));
        Add(AimRight, null, joyAxis: (JoyAxis.RightX, 1));
        Add(AimUp, null, joyAxis: (JoyAxis.RightY, -1));
        Add(AimDown, null, joyAxis: (JoyAxis.RightY, 1));
        Add(Dash, Key.Space, joyButton: JoyButton.RightShoulder);
        Add(Interact, Key.E, joyButton: JoyButton.LeftShoulder);
        Add(Lantern, Key.F, joyAxis: (JoyAxis.TriggerLeft, 1));
        Add(Map, Key.Tab, joyButton: JoyButton.Back);
        Add(Back, Key.Escape, joyButton: JoyButton.Start);
    }

    private static void Add(string action, Key? key, Key? alt = null, JoyButton? joyButton = null,
        (JoyAxis Axis, float Value)? joyAxis = null, MouseButton? mouse = null)
    {
        if (InputMap.HasAction(action)) return;
        InputMap.AddAction(action, 0.3f);
        if (key is { } k) InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = k });
        if (mouse is { } m) InputMap.ActionAddEvent(action, new InputEventMouseButton { ButtonIndex = m });
        if (alt is { } a) InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = a });
        if (joyButton is { } b) InputMap.ActionAddEvent(action, new InputEventJoypadButton { ButtonIndex = b });
        if (joyAxis is { } j) InputMap.ActionAddEvent(action, new InputEventJoypadMotion { Axis = j.Axis, AxisValue = j.Value });
    }
}
