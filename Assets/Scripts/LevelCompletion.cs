using UnityEngine;

public class LevelCompletion : MonoBehaviour
{
    private GameObject objectInScene;
    public GameObject winScreen;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        objectInScene = collision.gameObject;
        if (objectInScene.tag == "Player")
        {
            print("touched");
            winScreen.SetActive(true);
        }
        
    }
}
