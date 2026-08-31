using UnityEngine;
using UnityEngine.SceneManagement; // Required to restart or load scenes

public class GameOverTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the zone is the player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Game Over!");

            // Option A: Print message and reload the current scene
            ReloadCurrentScene();

            // Option B: If you have a UI Game Over screen, activate it here instead
        }
    }

    void ReloadCurrentScene()
    {
        // Reloads the active scene to restart the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
