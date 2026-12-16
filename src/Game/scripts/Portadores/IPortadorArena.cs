using Godot;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Combat;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Portadores;

/// <summary>Lo que las pasivas y los efectos de habilidad necesitan de la partida. Lo implementa GameRoot.</summary>
public interface IPortadorArena : IArena
{
    RunState Run { get; }
    IPortadorPassive Passive { get; }

    /// <summary>Golpea a todos los enemigos en un círculo, con su destello.</summary>
    void StrikeArea(Vector2 center, float radius, Hit hit, Color color);

    /// <summary>Lanza un proyectil del Portador (o de su farol de campaña).</summary>
    void ShootHeroProjectile(AttackDefinition attack, Hit hit, Vector2 from, Vector2 direction);
}

/// <summary>Una habilidad en el momento de usarla.</summary>
public sealed record AbilityUse(IPortadorArena Arena, AttackDefinition Attack, Hit Hit, Vector2 Facing, AttackVisual Visual);
