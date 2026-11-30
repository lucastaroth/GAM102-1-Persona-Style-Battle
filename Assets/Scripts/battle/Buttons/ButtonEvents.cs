using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonEvents : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TMP_Text skillDesc;
    public GameObject skillDescPanel;
    private Buttonstats buttonStats;

    private void Start()
    {
        buttonStats = GetComponent<Buttonstats>();
        skillDescPanel.SetActive(false);
    }
    public void OnPointerEnter(PointerEventData data)
    {
        Debug.Log("hovered yay does this work i hope this works");
        skillDesc.text = buttonStats.skillDesc;
        skillDescPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData data)
    {
        Debug.Log("unhovered yay i also hope this works");
        skillDesc.text = "";
        skillDescPanel.SetActive(false);
    }
}
