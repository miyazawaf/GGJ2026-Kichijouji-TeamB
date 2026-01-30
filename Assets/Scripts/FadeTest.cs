using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class FadeTest : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _testTime;
    [SerializeField] private string _nextSceneName;

    private float _time;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _time = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if(!GameManager.IsSceneReady)
        {
            return;
        }

        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneLoader.Instance.LoadSceneWithFade(_nextSceneName);
        }

        _time += Time.deltaTime;
        _testTime.text = _time.ToString();
    }
}
