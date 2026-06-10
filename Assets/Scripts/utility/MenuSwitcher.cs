using UnityEngine;

public class MenuSwitcher : MonoBehaviour
{
    public GameObject motorcycleBasicSubmenu;
    public GameObject multilanePanel;

    public void OpenMultilaneMenu()
    {
        motorcycleBasicSubmenu.SetActive(false);
        multilanePanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        multilanePanel.SetActive(false);
        motorcycleBasicSubmenu.SetActive(true);
    }
}