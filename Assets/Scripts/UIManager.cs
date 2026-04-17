using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject mainPanel;

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }
    public void CloseSettings(){
        settingsPanel.SetActive(false);
    }
}
