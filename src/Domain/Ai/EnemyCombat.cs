using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Domain.Worlds;

namespace LaUltimaLlama.Domain.Ai;

/// <summary>Resultado de golpear a un enemigo, con lo que haga falta para la presentación.</summary>
public sealed record EnemyHitResult(HitOutcome Outcome, bool Reflected, IReadOnlyList<EnemyAction> DeathActions);

/// <summary>Golpe completo contra un enemigo: defensas de su comportamiento, reglas de combate y reacción.</summary>
public sealed class EnemyCombat(CombatResolver resolver)
{
    public EnemyHitResult Strike(
        Hit hit, Enemy enemy, IEnemyBrain brain, Vec2 attackerPosition, Vec2 enemyPosition, WorldAffinity affinity)
    {
        if (enemy.IsDefeated) return new(new HitOutcome(0, true, false, null, true, []), false, []);

        var incoming = brain.ModifyIncoming(enemy, hit, attackerPosition, enemyPosition);
        var outcome = resolver.Apply(incoming.Hit, enemy, affinity);
        brain.AfterHit(enemy, hit, outcome);

        var events = outcome.Events.ToList();
        var death = enemy.IsDefeated ? brain.OnDeath(enemy, enemyPosition) : [];
        if (enemy.IsDefeated) events.Add(new EnemyDefeated(enemy.Family, enemy.Name, enemy.Level));
        return new(outcome with { Events = events }, incoming.Reflected, death);
    }
}
