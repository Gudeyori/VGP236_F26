using Unity.VectorGraphics;
using UnityEngine;

public class VictoryVolume : MonoBehaviour
{
    [SerializeField]
    private GameObject victoryScreen = null;

    [SerializeField]
    private PlayerController playerController = null;

    [SerializeField]
    private Rigidbody playerRb = null;

    private void Start()
    {
        victoryScreen.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            EndGame();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        victoryScreen.SetActive(true);
        playerController.enabled = false;

        playerRb.linearVelocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;
    }
    
    private void ResetGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    private void EndGame()
    {
        UnityEngine.Application.Quit();
    }
}
