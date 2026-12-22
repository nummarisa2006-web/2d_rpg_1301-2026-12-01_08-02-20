using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class Hero : MonoBehaviour
{
    [SerializeField]
    private string heroName;
    public string HeroName { get { return heroName; } set { heroName = value; } }

    [SerializeField]
    private int level = 1;
    public int Level { get { return level; } set { level = value; } }

    [SerializeField]
    private int curExp = 1;
    public int CurExp { get { return curExp; } set { curExp = value; } }
    
    [SerializeField]
    private int curHP = 10;
    public int CurHP { get { return curHP; } set { curHP = value; } }
    
    [SerializeField]
    private int maxHP = 100;
    public int MaxHP { get { return maxHP; } set { maxHP = value; } }

    [SerializeField]
    private int curMP = 0;
    public int CurMP { get { return curMP; } set { curMP = value; } }

    [SerializeField]
    private int maxMP = 100;
    public int MaxMP { get { return maxMP; } set { maxMP = value; } }

    [SerializeField]
    private int strength = 1;
    public int Strength { get { return strength; } set { strength = value; } }

    [SerializeField]
    private int defense = 1;
    public int Defense { get { return defense; } set { defense = value; } }

    [SerializeField]
    private int wpnPer;
    public int WpnPer { get { return wpnPer; } set { wpnPer = value; } }

    [SerializeField]
    private int amrPwr;
    public int AmrPwr { get { return amrPwr; } set { amrPwr = value; } }

    [SerializeField]
    private int eqWpnId;
    public int EqWpnId { get { return eqWpnId; } set { eqWpnId = value; } }

    [SerializeField]
    private int eqAmrId;
    public int EqAmrId { get { return eqAmrId; } set { eqAmrId = value; } }

    [SerializeField]
    private Sprite charImage;
    public Sprite CharImage { get { return charImage; } set { charImage = value; } }








    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
