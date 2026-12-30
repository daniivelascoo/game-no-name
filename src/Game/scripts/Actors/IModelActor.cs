using Godot;

namespace LaUltimaLlama.Game.Actors;

/// <summary>
/// Lo que la vista 3D necesita de un actor 2D para moverle su modelo animado (D-046): qué modelo, hacia dónde mira,
/// si anda y las acciones de un solo golpe (cada acción nueva sube <see cref="ActionSerial"/>).
/// </summary>
public interface IModelActor
{
    string ModelId { get; }
    Vector2 Facing { get; }
    bool Moving { get; }
    float MoveSpeedRatio { get; }
    int ActionSerial { get; }
    string LastAction { get; }

    /// <summary>Volteado panza arriba (Escarabajo, Corteza, Jabalí aturdidos).</summary>
    bool Flipped { get; }
}
