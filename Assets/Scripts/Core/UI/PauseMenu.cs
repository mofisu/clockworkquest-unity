// Assets/Scripts/UI/PauseMenu.cs
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    bool _paused;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            _paused = !_paused;
            if (panel) panel.SetActive(_paused);
            Time.timeScale = _paused ? 0 : 1;
        }
    }

    void OnDisable() { Time.timeScale = 1; }
}