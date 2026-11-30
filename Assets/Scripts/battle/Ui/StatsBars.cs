using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatsBars : MonoBehaviour
{
    [Header("References")]
    public BattleHandler battleHandler;

    [Header("UI Bars")]
    public Image[] hpBars = new Image[5];
    public Image[] spBars = new Image[5];

    [Header("UI Text")]
    public TMP_Text[] hpTexts = new TMP_Text[5];
    public TMP_Text[] spTexts = new TMP_Text[5];

    private int[] maxHp = new int[5];
    private int[] maxSp = new int[5];

    void Start()
    {
        InitialiseUI();
    }

    private void InitialiseUI()
    {
        // waiting until battlehandler actually exists
        if (battleHandler != null && battleHandler.maxHp[1] > 0)
        {
            for (int i = 0; i < 5; i++)
            {
                maxHp[i] = battleHandler.maxHp[i];
                maxSp[i] = battleHandler.maxSp[i];
            }
        }
        else
        {
            Invoke(nameof(InitialiseUI), 0.1f);
        }
    }

    private void Update()
    {
        if (battleHandler == null) return;

        for (int i = 0; i < 5; i++)
        {
            // float for fillamount %
            if (hpBars[i] != null && maxHp[i] > 0)
            {
                hpBars[i].fillAmount = (float)battleHandler.currentHp[i] / maxHp[i];
            }

            if (hpTexts[i] != null)
            {
                hpTexts[i].text = $"HP {battleHandler.currentHp[i]}";
            }

            if (spBars[i] != null && maxSp[i] > 0)
            {
                spBars[i].fillAmount = (float)battleHandler.currentSp[i] / maxSp[i];
            }

            if (spTexts[i] != null)
            {
                spTexts[i].text = $"SP {battleHandler.currentSp[i]}";
            }
        }
    }
}
