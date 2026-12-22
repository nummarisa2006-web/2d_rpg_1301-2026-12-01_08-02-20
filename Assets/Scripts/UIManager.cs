using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject mainPanel;

    [SerializeField]
    private GameObject[] heroStatsPanel;

    [SerializeField]
    private Image[] charImage;

    [SerializeField]
    private TMP_Text[] nameText;

    [SerializeField]
    private TMP_Text[] hpText;

    [SerializeField]
    private TMP_Text[] mpText;

    [SerializeField]
    private TMP_Text[] lvlText;

    public static UIManager instance;

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        
    }

    
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (mainPanel.activeInHierarchy)
                ToggleMainPane(false);
            else
                ToggleMainPane(true);
        }
    }

    private void UpdateHeroStatsPanel()
    {
        Hero[] heroes = MapManager.instance.Heroes;

        for (int i =0; i < heroes.Length; i++)
        {
            if (heroes[i].gameObject.activeInHierarchy)
            {
                charImage[i].sprite = heroes[i].CharImage;
                nameText[i].text = heroes[i].HeroName;
                hpText[i].text = string.Format("HP: {0}/{1}", heroes[i].CurHP, heroes[i].MaxHP);
                mpText[i].text = string.Format("MP: {0}/{1}", heroes[i].CurMP, heroes[i].MaxMP);
                lvlText[i].text = string.Format("Lvl: {0}", heroes[i].Level);
            }
            else
            {
                heroStatsPanel[i].SetActive(false);
            }
        }
    }

    public void ToggleMainPane(bool flag)
    {
        if (flag)
        {
            UpdateHeroStatsPanel();
            MapManager.instance.Player.CanMove = false;
        }
        else
            MapManager.instance.Player.CanMove = true;

        mainPanel.SetActive(flag);
    }
}
