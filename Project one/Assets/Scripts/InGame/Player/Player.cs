using System;
using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour, IBallHittable
{
    private bool _isDead = false;
    public bool IsDead => _isDead;

    [SerializeField] private UnityEvent _onPlayerDead;

    public void RegisterOnPlayerDead(UnityAction action)
    {
        _onPlayerDead.AddListener(action);
    }

    public void BallHit(Collider2D ballCollider)
    {
        Debug.Log($"[{GetType()}]: Player hitted by ball");

        if (_isDead == false)
        {
            _isDead = true;
            _onPlayerDead?.Invoke();
        }
    }
}
