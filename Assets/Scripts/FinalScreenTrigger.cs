
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalScreenTrigger : MonoBehaviour
{
    [SerializeField] private string finalSceneName = "FinalScreen";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        SceneManager.LoadScene(finalSceneName);
    }
}
