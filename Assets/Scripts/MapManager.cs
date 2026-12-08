using UnityEngine;
using UnityEngine.Tilemaps;

public class MapManager : MonoBehaviour
{
    [SerializeField]
    private Player player;
    public Player Player { get { return player; } }

    [SerializeField]
    private Tilemap theMap;
    public Tilemap Themap { get { return theMap; } }

    [SerializeField]
    private GameObject playerPrefab;

    public static MapManager instance;

    private void Awake()
    {
        instance = this;
        if (Settings.isNewGame)
            GeneratePlayer();
        else
            player = FindPlayer();
    }

    public Player FindPlayer()
    {
        return FindAnyObjectByType<Player>();
    }

    void Start()
    {

    }


    void Update()
    {

    }

    private void GeneratePlayer()
    {
        GameObject playerObj = Instantiate(playerPrefab);
        player = playerObj.GetComponent<Player>();

        Settings.isNewGame = false;
    }

}
