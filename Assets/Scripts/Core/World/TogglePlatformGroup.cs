using UnityEngine;

public class TogglePlatformGroup : MonoBehaviour
{
    public GameObject trueGroup;
    public GameObject falseGroup;
    bool showingTrue = true;

    public void Toggle()
    {
        showingTrue = !showingTrue;
        if (trueGroup) trueGroup.SetActive(showingTrue);
        if (falseGroup) falseGroup.SetActive(!showingTrue);
    }
}