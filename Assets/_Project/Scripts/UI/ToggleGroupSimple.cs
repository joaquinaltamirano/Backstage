using UnityEngine;

public class ToggleGroupSimple : MonoBehaviour
{
    public ToggleButtonUI onButton;
    public ToggleButtonUI offButton;

    bool isOn = true;

    void Start()
    {
        Refresh();
    }

    public void SetOn()
    {
        isOn = true;
        Refresh();
    }

    public void SetOff()
    {
        isOn = false;
        Refresh();
    }

    void Refresh()
    {
        onButton.SetSelected(isOn);
        offButton.SetSelected(!isOn);
    }
}