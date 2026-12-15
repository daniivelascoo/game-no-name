namespace LaUltimaLlama.Domain.Shared;

public readonly record struct AttackId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct EnemyFamilyId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct CharacterClassId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct WorldId(string Value)
{
    public override string ToString() => Value;
}
