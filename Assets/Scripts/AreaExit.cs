using UnityEngine;
using UnityEngine.SceneManagement;

public class AreaExit : MonoBehaviour
{
    [SerializeField]
    private GameObject spawnPoint;
    public GameObject SpawnPoint { get { return spawnPoint; } }

    [SerializeField]
    private string newScene;

    [SerializeField]
    private int enterPointId;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "player")
        {
            SceneManager.LoadScene(newScene);
            Settings.enterPointId = enterPointId;
            Settings.isWarping = true;
        }    
    }
}
