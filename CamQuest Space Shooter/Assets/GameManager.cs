
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
   
   public GameObject GameOverUI;
   public GameObject player;
   public GameObject EnemySpawner;

    void Start()
    {
        Time.timeScale=1f;
        
    }

    public void EndGame()
    {
    
        GameOverUI.SetActive(true);
        var script=player.GetComponent<Listener>();
        script.enabled=false;
        // GameObject spawner;
        var spawner=EnemySpawner.GetComponent<EnemySpawner>();
        spawner.enabled=false;
        DestroyAllEnemies();
        
        
    }

    public void Resart()
    {
        var script=player.GetComponent<Listener>();
        script.enabled=true;
        GameOverUI.SetActive(false);
        var spawner=EnemySpawner.GetComponent<EnemySpawner>();
        spawner.enabled=true;
        FindObjectOfType<ScoreManager>().resetscore();
        
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    void DestroyAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach(GameObject enemy in enemies)
        {
            Destroy(enemy);
        }
    }
}
