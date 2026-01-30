using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private Image _fadeImage;
    [SerializeField] private float _fadeDuration;

    public static SceneLoader Instance { get; private set; }

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }

        DontDestroyOnLoad(gameObject);
        GameManager.SetSceneReady(true);
    }

    public void LoadSceneWithFade(string sceneName)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        GameManager.SetSceneReady(false);

        // フェードアウト
        yield return Fade(0f, 1f);

        // シーンロード（ここで他の処理は止まる）
        yield return SceneManager.LoadSceneAsync(sceneName);

        // フェードイン
        yield return Fade(1f, 0f);

        GameManager.SetSceneReady(true);
    }

    private IEnumerator Fade(float from, float to)
    {
        float time = 0f;
        Color color = _fadeImage.color;

        while (time < _fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(from, to, time / _fadeDuration);
            _fadeImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        _fadeImage.color = new Color(color.r, color.g, color.b, to);
    }
}
