
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
   
   public GameObject GameOverUI;
   public GameObject player;
   public GameObject EnemySpawner;

   public void EndGame()
    {
    
        GameOverUI.SetActive(true);
        var script=player.GetComponent<Listener>();
        script.enabled=false;
        var spawner=EnemySpawner.GetComponent<EnemySpawner>();
        spawner.enabled=false;
        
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
}
