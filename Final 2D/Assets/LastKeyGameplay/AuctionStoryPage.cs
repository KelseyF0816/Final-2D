using UnityEngine;
using UnityEngine.UI;

public class AuctionStoryPage : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _openingAudio;
    [SerializeField] private bool _isEnding;

    [SerializeField] private Text _totalScore;

    private bool _closing;

    private void Start()
    {
        if (_openingAudio != null)
            _audioSource.PlayOneShot(_openingAudio);

        if (_isEnding && _totalScore != null)
        {
            AuctionGameplay game = FindAnyObjectByType<AuctionGameplay>();
            _totalScore.text = $"Total Score: {game?.TotalScore ?? 0}";
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            Continue();
    }

    public void Continue()
    {
        if (_closing)
            return;

        AuctionGameplay game = FindAnyObjectByType<AuctionGameplay>();
        if (game == null)
            return;

        _closing = true;
        if (_isEnding)
            game.Restart();
        else
            game.CloseStory(gameObject.scene);
    }
}
