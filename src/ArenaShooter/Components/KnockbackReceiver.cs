using Microsoft.Xna.Framework;

namespace ArenaShooter;

class KnockbackReceiver
{
    private Vector2 _velocity;
    private readonly float _decay = 0.85f;
    private readonly float _minVelocitySquared = 1f;

    public float Strength { get; } = 300f;

    public Vector2 Velocity => _velocity;

    public void Apply(Vector2 direction, float strength = -1)
    {
        if (direction != Vector2.Zero)
        {
            direction.Normalize();
            _velocity = direction * (strength < 0 ? Strength : strength);
        }
    }

    public Vector2 Update(float deltaTime)
    {
        Vector2 displacement = _velocity * deltaTime;

        _velocity *= _decay;

        if (_velocity.LengthSquared() < _minVelocitySquared)
            _velocity = Vector2.Zero;

        return displacement;
    }
}