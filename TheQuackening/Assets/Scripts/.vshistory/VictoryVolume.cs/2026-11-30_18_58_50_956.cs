using UnityEngine;

public class VictoryVolume : MonoBehaviour
{
    [SerializeField]
    private GameObject victoryScreen = null;

    private void OnTriggerEnter(Collider other)
    {
        victoryScreen.SetActive(true);   
    }
}
