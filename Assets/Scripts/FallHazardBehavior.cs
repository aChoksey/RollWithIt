using UnityEngine;
using UnityEngine.SceneManagement;
public class FallHazardBehavior : MonoBehaviour
{
    
    private GameObject objectInScene;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        objectInScene = collision.gameObject;
        if (objectInScene.tag == "Player")
        {
            Reset();
        }
        
    }
    
    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
