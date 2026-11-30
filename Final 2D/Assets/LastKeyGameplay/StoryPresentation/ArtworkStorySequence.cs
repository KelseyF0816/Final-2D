using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ArtworkStorySequence : MonoBehaviour
{
    [SerializeField] private Image _pageImage;
    [SerializeField] private Sprite[] _pages;
    [SerializeField] private Button _pageButton;
    [SerializeField] private GameObject _beginButton;
    [SerializeField] private GameObject _prologueSkipButton;
    [SerializeField] private string _destinationScene;

    private int _currentPage;
    private bool _finished;

    public void Begin()
    {
        if (_beginButton == null || !_beginButton.activeSelf)
            return;

        _beginButton.SetActive(false);
        _pageImage.sprite = _pages[0];
        _pageButton.interactable = true;
        if (_prologueSkipButton != null)
            _prologueSkipButton.SetActive(true);
    }

    public void NextPage()
    {
        if (_finished || (_beginButton != null && _beginButton.activeSelf))
            return;

        if (_currentPage + 1 < _pages.Length)
        {
            _currentPage++;
            _pageImage.sprite = _pages[_currentPage];
            return;
        }

        Finish();
    }

    public void Skip()
    {
        Finish();
    }

    private void Finish()
    {
        if (_finished)
            return;

        if (!string.IsNullOrEmpty(_destinationScene))
        {
            _finished = true;
            SceneManager.LoadScene(_destinationScene);
            return;
        }

        AuctionGameplay game = FindAnyObjectByType<AuctionGameplay>();
        if (game != null)
        {
            _finished = true;
            game.CloseStory(gameObject.scene);
        }
    }
}
