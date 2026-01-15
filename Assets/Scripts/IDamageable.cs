using System;
using UnityEngine;

public interface IDamageable  { 
    event Action<int> OnTakeDamage;
    void TakeDamage(int damage);
}
