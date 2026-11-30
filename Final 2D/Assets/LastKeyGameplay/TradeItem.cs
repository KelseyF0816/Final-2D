using UnityEngine;

public enum Organ
{
    Eyes,
    Brain,
    Hands,
    Heart
}

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare
}

[RequireComponent(typeof(Kickable), typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class TradeItem : MonoBehaviour
{
    public Organ Organ;
    public ItemRarity Rarity;
    private AuctionGameplay _game;

    public void SetGame(AuctionGameplay game)
    {
        _game = game;
    }

    public bool PrepareKick()
    {
        if (_game == null || !_game.TryTrade(this))
            return false;

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        BoxCollider2D itemCollider = GetComponent<BoxCollider2D>();
        itemCollider.isTrigger = false;
        // Keep the item from pushing the player or overlapping the kick collider again.
        foreach (Collider2D playerCollider in _game.Player.GetComponentsInChildren<Collider2D>(true))
            Physics2D.IgnoreCollision(itemCollider, playerCollider);

        return true;
    }
}
