using UnityEngine;
using UnityEngine.SceneManagement;

public class Killzone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Message pour voir si quelque chose entre dans la killzone
        Debug.Log("Quelque chose a touché la killzone : " + other.name);

        // Si le joueur entre dans la killzone
        if (other.CompareTag("Player"))
        {
            Debug.Log("C'est bien le joueur ! Reset de la scène...");
            // Recharge la scène actuelle
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Debug.Log("Ce n'est pas le joueur, son tag est : " + other.tag);
        }
    }
}