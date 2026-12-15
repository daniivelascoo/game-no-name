namespace LaUltimaLlama.Domain.Shared;

/// <summary>Vector 2D propio del dominio, para no depender del motor. Unidades: píxeles del juego.</summary>
public readonly record struct Vec2(float X, float Y)
{
    public static readonly Vec2 Zero = new(0, 0);

    public float Length => MathF.Sqrt(X * X + Y * Y);

    public Vec2 Normalized => Length < 1e-5f ? Zero : new Vec2(X / Length, Y / Length);

    public float DistanceTo(Vec2 other) => (other - this).Length;

    public float Dot(Vec2 other) => X * other.X + Y * other.Y;

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vec2 operator *(Vec2 a, float k) => new(a.X * k, a.Y * k);

    public static Vec2 FromAngle(float radians) => new(MathF.Cos(radians), MathF.Sin(radians));
}
