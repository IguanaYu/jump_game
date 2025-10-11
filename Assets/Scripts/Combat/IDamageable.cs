// ???Assets/Scripts/Combat/IDamageable.cs
using UnityEngine;

public interface IDamageable
{
    void ApplyDamage(int amount, Vector2 hitPoint);
}
