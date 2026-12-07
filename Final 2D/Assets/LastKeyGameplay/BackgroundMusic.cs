using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class BackgroundMusic : MonoBehaviour
{
    private const string GameplayScene = "Assets/Scenes/Gameplay.unity";
    private const string TitleScene = "Assets/LastKeyGameplay/StoryPresentation/Title.unity";
    private const string StoryFolder = "Assets/LastKeyGameplay/Story/";

    private AudioSource _source;
    private AudioClip _story;
    private AudioClip _gameplay;
    private float _storyPosition;
    private float _gameplayPosition;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        var music = new GameObject("Background Music");
        DontDestroyOnLoad(music);
        music.AddComponent<BackgroundMusic>();
    }

    private void Awake()
    {
        _story = Resources.Load<AudioClip>("Music/ADTurnUp - running away");
        _gameplay = Resources.Load<AudioClip>("Music/Modern Wah-wah Effects");
        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.loop = true;

        SceneManager.sceneLoaded += SceneLoaded;
        SceneManager.sceneUnloaded += SceneUnloaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
        SceneManager.sceneUnloaded -= SceneUnloaded;
    }

    private void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.path == TitleScene || IsStoryScene(scene))
            Play(_story);
        else if (scene.path == GameplayScene && mode == LoadSceneMode.Single)
            Play(_gameplay);
        else if (mode == LoadSceneMode.Single)
            Play(null);
    }

    private void SceneUnloaded(Scene scene)
    {
        if (!IsStoryScene(scene) || !SceneManager.GetSceneByPath(GameplayScene).isLoaded)
            return;

        // The next story scene can already be visible when the previous one unloads.
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene loadedScene = SceneManager.GetSceneAt(index);
            if (loadedScene != scene && loadedScene.isLoaded && IsStoryScene(loadedScene))
                return;
        }

        Play(_gameplay);
    }

    private static bool IsStoryScene(Scene scene) =>
        scene.path.StartsWith(StoryFolder, System.StringComparison.Ordinal);

    private void Play(AudioClip clip)
    {
        if (_source.clip == clip)
            return;

        if (_source.clip == _story && _story != null)
            _storyPosition = _source.time;
        else if (_source.clip == _gameplay && _gameplay != null)
            _gameplayPosition = _source.time;

        _source.Stop();
        _source.clip = clip;
        if (clip == null)
            return;

        bool story = clip == _story;
        _source.volume = story ? 0.28f : 0.32f;
        _source.time = story ? _storyPosition : _gameplayPosition;
        _source.Play();
    }
}
