using Godot;
using LaUltimaLlama.Domain.Ai;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Game.Actors;

namespace LaUltimaLlama.Game.World;

/// <summary>Lo que los actores y efectos necesitan de la partida, sin conocer cómo está montada.</summary>
public interface IArena
{
    RoomView Room { get; }
    PlayerNode Hero { get; }
    void StrikeEnemy(EnemyNode enemy, Hit hit, Vector2 from);
    void Execute(EnemyAction action, EnemyNode source);
    void HurtPlayer(int halfHearts);
    void Popup(string text, Vector2 at, Color color);
}
