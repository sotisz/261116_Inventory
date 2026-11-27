using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth _Inst { get; private set; }

    [Header("기본 체력")] [SerializeField] private float _maxHealth = 10f;
    [Header("초당 체력 감소량")] [SerializeField] private float _drainPerSecond = 1f;

    private float _health;
    private bool _isDead;

    // 체력이 0이 되었을 때 한 번만 발행
    public event Action OnDead;

    // UI 표시용 (소수점은 올림해서 보여줌)
    public int _Health => Mathf.CeilToInt(Mathf.Max(_health, 0f));
    public bool _IsDead => _isDead;

    private void Awake()
    {
        _Inst = this;
        _health = _maxHealth;
        _isDead = false;
    }

    private void Update()
    {
        if (_isDead) return;

        // Time.timeScale이 0이면 deltaTime도 0이라 게임 종료 후에는 자동으로 멈춤
        _health -= _drainPerSecond * Time.deltaTime;

        if (_health <= 0f)
        {
            _health = 0f;
            _isDead = true;
            OnDead?.Invoke();
        }
    }

    public void AddHealth(int hp)
    {
        if (_isDead) return;

        _health += hp;
    }
}
