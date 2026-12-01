using UnityEngine;

public class VictoryVolume : MonoBehaviour
{
    [SerializeField]
    private GameObject victoryScreen = null;

    private void Start()
    {
        victoryScreen.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        victoryScreen.SetActive(true);   
    }
}
