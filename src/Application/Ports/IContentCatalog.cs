using LaUltimaLlama.Domain.Characters;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Domain.Worlds;

namespace LaUltimaLlama.Application.Ports;

/// <summary>Datos de un mundo: afinidad, familias de enemigos y avisos para la Mesa de Ataques.</summary>
public sealed record WorldDefinition(
    WorldId Id,
    string Name,
    WorldAffinity Affinity,
    IReadOnlyList<EnemyFamilyId> Families,
    IReadOnlyList<ILoadoutAdviceRule> AdviceRules);

/// <summary>Todo el contenido del juego. En Godot se carga desde los recursos .tres.</summary>
public interface IContentCatalog
{
    AttackDefinition GetAttack(AttackId id);
    EnemyFamily GetFamily(EnemyFamilyId id);
    CharacterClass GetCharacter(CharacterClassId id);
    WorldDefinition GetWorld(WorldId id);
    IReadOnlyList<CharacterClass> AllCharacters { get; }
}
