using UnityEngine;

public class VictoryVolume : MonoBehaviour
{
    [SerializeField]
    private GameObject victoryScreen = null;

    [SerializeField]
    private PlayerController playerController = null;

    private void Start()
    {
        victoryScreen.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        victoryScreen.SetActive(true);
        playerController.enabled = false;
    }
}
