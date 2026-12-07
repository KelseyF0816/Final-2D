using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AuctionGameplay : MonoBehaviour
{
    [Serializable]
    public class Trade
    {
        public Organ Organ;
        public string ScenePath;
        public Image Checkbox;
    }

    public Player Player;
    public Transform JumpPlatforms;
    public List<Trade> RequiredTrades = new();
    public List<TradeItem> Items = new();
    public Text Countdown;
    public GameObject TimeoutPanel;
    [SerializeField] private Text _rarityScore;
    [SerializeField] private Text _timeoutScore;
    [SerializeField] private string _resultsScenePath;
    public float TimeLimit = 120f;

    private const float MaxKickFlightTime = 2.5f;
    private const string GameplayScene = "Assets/Scenes/Gameplay.unity";
    public string EndingScenePath;
    private readonly Dictionary<Organ, int> _organScores = new();
    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;
    public int TotalScore => _commonPoints + _uncommonPoints + _rarePoints;

    public int GetOrganScore(Organ organ) => _organScores.GetValueOrDefault(organ);

    private Rigidbody2D _playerBody;
    private float _remaining;
    private bool _busy;
    private string _openStoryPath;

    private void Start()
    {
        _playerBody = Player.GetComponent<Rigidbody2D>();
        _remaining = TimeLimit;
        // Shuffle the platforms so a different set gets two props each round.
        var platforms = new List<Transform>();
        foreach (Transform platform in JumpPlatforms)
            platforms.Add(platform);

        int doubleCount = Items.Count - platforms.Count;
        var positions = new List<Vector3>(Items.Count);
        for (int i = 0; i < platforms.Count; i++)
        {
            int other = UnityEngine.Random.Range(i, platforms.Count);
            (platforms[i], platforms[other]) = (platforms[other], platforms[i]);
            Transform platform = platforms[i];
            platform.position += new Vector3(UnityEngine.Random.Range(-0.16f, 0.16f), 0f, 0f);
            Vector3 center = platform.position + Vector3.up * 0.015f;
            if (i < doubleCount)
            {
                positions.Add(center + Vector3.left * 0.53f);
                positions.Add(center + Vector3.right * 0.53f);
            }
            else
            {
                positions.Add(center);
            }
        }

        for (int i = Items.Count - 1; i > 0; i--)
        {
            int other = UnityEngine.Random.Range(0, i + 1);
            (positions[other], positions[i]) = (positions[i], positions[other]);
        }

        for (int i = 0; i < Items.Count; i++)
        {
            Items[i].transform.position = positions[i];
            Items[i].SetGame(this);
        }

        UpdateCountdown();
        UpdateScore();
    }

    private void Update()
    {
        if (_busy)
        {
            if (TimeoutPanel.activeSelf && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
                Restart();
            return;
        }

        _remaining -= Time.deltaTime;
        UpdateCountdown();
        if (_remaining <= 0f)
        {
            _busy = true;
            SetPlayerEnabled(false);
            _timeoutScore.text = $"Total Score: {TotalScore}";
            TimeoutPanel.SetActive(true);
        }
    }

    private void UpdateCountdown()
    {
        int seconds = Mathf.Max(0, Mathf.CeilToInt(_remaining));
        Countdown.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    public bool TryTrade(TradeItem item)
    {
        if (_busy || _organScores.ContainsKey(item.Organ))
            return false;

        Trade trade = RequiredTrades.Find(entry => entry.Organ == item.Organ);
        if (trade == null)
            return false;

        _busy = true;
        int points = item.Rarity switch
        {
            ItemRarity.Common => 1,
            ItemRarity.Uncommon => 2,
            ItemRarity.Rare => 3,
            _ => 0
        };
        _organScores.Add(item.Organ, points);
        trade.Checkbox.enabled = true;
        switch (item.Rarity)
        {
            case ItemRarity.Common:
                _commonPoints += points;
                break;
            case ItemRarity.Uncommon:
                _uncommonPoints += points;
                break;
            case ItemRarity.Rare:
                _rarePoints += points;
                break;
        }

        UpdateScore();
        StartCoroutine(ShowTrade(trade, item));
        return true;
    }

    private void UpdateScore()
    {
        _rarityScore.text = $"Common {_commonPoints} pts     Uncommon {_uncommonPoints} pts     Rare {_rarePoints} pts";
    }

    private IEnumerator ShowTrade(Trade trade, TradeItem kickedItem)
    {
        foreach (TradeItem item in Items)
        {
            if (item != null && item != kickedItem && item.Organ == trade.Organ)
                item.gameObject.SetActive(false);
        }

        GameObject sideWalls = CreateKickSideWalls();
        // Keep the story pending until the collision has removed the kicked item.
        float deadline = Time.time + MaxKickFlightTime;
        while (kickedItem != null && Time.time < deadline)
            yield return null;

        Destroy(sideWalls);
        if (kickedItem == null)
            yield return new WaitForSeconds(KickExplosion.VisibleDuration);
        else
            Destroy(kickedItem.gameObject);

        SetPlayerEnabled(false);
        yield return OpenStory(trade.ScenePath);
    }

    private GameObject CreateKickSideWalls()
    {
        Camera camera = Camera.main;
        if (camera == null || !camera.orthographic)
            return null;

        // Outward kicks at the edge of the level still hit something on screen.
        var walls = new GameObject("Kick Side Walls");
        Collider2D[] playerColliders = Player.GetComponentsInChildren<Collider2D>();
        Vector3 bottomLeft = camera.ViewportToWorldPoint(Vector3.zero);
        Vector3 topRight = camera.ViewportToWorldPoint(Vector3.one);
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? bottomLeft.x + 0.15f : topRight.x - 0.15f;
            var wall = walls.AddComponent<EdgeCollider2D>();
            wall.points = new[]
            {
                new Vector2(x, bottomLeft.y),
                new Vector2(x, topRight.y + 2f)
            };
            foreach (Collider2D playerCollider in playerColliders)
                Physics2D.IgnoreCollision(wall, playerCollider);
        }

        return walls;
    }

    private IEnumerator OpenStory(string path)
    {
        _openStoryPath = path;
        yield return SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);
    }

    public void CloseStory(Scene scene)
    {
        if (scene.path != _openStoryPath)
            return;

        _openStoryPath = null;
        StartCoroutine(AdvanceAfterStory(scene));
    }

    private IEnumerator AdvanceAfterStory(Scene scene)
    {
        string nextScenePath = null;
        if (scene.path == EndingScenePath)
            nextScenePath = _resultsScenePath;
        else if (_organScores.Count == RequiredTrades.Count)
            nextScenePath = EndingScenePath;

        // Keep the current story visible while the next scene loads.
        if (nextScenePath != null)
            yield return OpenStory(nextScenePath);

        yield return SceneManager.UnloadSceneAsync(scene);
        if (nextScenePath != null)
            yield break;

        SetPlayerEnabled(true);
        _busy = false;
    }

    private void SetPlayerEnabled(bool active)
    {
        Player.enabled = active;
        _playerBody.linearVelocity = Vector2.zero;
        _playerBody.simulated = active;
    }

    public void Restart()
    {
        SceneManager.LoadScene(GameplayScene);
    }
}
