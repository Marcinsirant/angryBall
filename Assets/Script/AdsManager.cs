using UnityEngine;

// Ad-free placeholder that keeps the scene wiring (button -> ViewAd) intact.
// The rewarded action is granted directly until an ad SDK is integrated on purpose.
public class AdsManager : MonoBehaviour
{
    public int panel;

    public void setPanel(int number)
    {
        panel = number;
    }

    public void ViewAd()
    {
        if (panel == 0)
        {
            Manager.manager.menuPanelController.GetComponent<MenuPanelController>().StartGameWithoutResetLevel();
        }
        else
        {
            Manager.manager.coin += 250;
            Manager.manager.setCoinTextInStore();
        }
    }
}