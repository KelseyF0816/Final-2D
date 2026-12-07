using UnityEngine;
using UnityEngine.UI;

public class AuctionResults : MonoBehaviour
{
    [SerializeField] private Text _eyesScore;
    [SerializeField] private Text _brainScore;
    [SerializeField] private Text _handsScore;
    [SerializeField] private Text _heartScore;
    [SerializeField] private Text _totalScore;

    private AuctionGameplay _game;
    private bool _restarting;

    private void Start()
    {
        _game = FindAnyObjectByType<AuctionGameplay>();
        if (_game == null)
            return;

        _eyesScore.text = _game.GetOrganScore(Organ.Eyes).ToString();
        _brainScore.text = _game.GetOrganScore(Organ.Brain).ToString();
        _handsScore.text = _game.GetOrganScore(Organ.Hands).ToString();
        _heartScore.text = _game.GetOrganScore(Organ.Heart).ToString();
        _totalScore.text = $"Total Score: {_game.TotalScore}";
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            PlayAgain();
    }

    public void PlayAgain()
    {
        if (_game == null || _restarting)
            return;

        _restarting = true;
        _game.Restart();
    }
}
