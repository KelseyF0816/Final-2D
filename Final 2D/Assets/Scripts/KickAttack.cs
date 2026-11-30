using System.Collections.Generic;
using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    private readonly HashSet<Kickable> _hitItems = new();
    private float _timeLeft;

    private void OnEnable()
    {
        _hitItems.Clear();
        _timeLeft = _lifetime;
    }

    private void Update()
    {
        _timeLeft -= Time.deltaTime;
        if (_timeLeft <= 0f)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Kickable item = other.GetComponentInParent<Kickable>();
        if (item != null && _hitItems.Add(item))
            item.Kick(_kickAmount);
    }
}
