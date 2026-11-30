using UnityEngine;

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;

    private bool _wasKicked;
    private bool _exploded;
    private GameController _gameController;

    private void Start()
    {
        _gameController = FindFirstObjectByType<GameController>();
    }

    public void Kick(Vector3 force)
    {
        if (_wasKicked)
            return;

        if (_rigidbody == null)
            _rigidbody = GetComponent<Rigidbody2D>();
        if (_rigidbody == null)
            return;

        TradeItem tradeItem = GetComponent<TradeItem>();
        if (tradeItem != null && !tradeItem.PrepareKick())
            return;

        _wasKicked = true;
        _rigidbody.AddForce(force, ForceMode2D.Impulse);
        if (_gameController != null)
            _gameController.Kicked();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_wasKicked || _exploded)
            return;

        _exploded = true;
        Vector2 contact = collision.GetContact(0).point;
        KickExplosion.Play(new Vector3(contact.x, contact.y, transform.position.z));
        Destroy(gameObject);
    }
}
