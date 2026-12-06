using UnityEngine;

public class AreaTransicao : MonoBehaviour
{
    public FadeController fadeController;

    public string nomeDaCena;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(fadeController.FadeToScene(nomeDaCena));
        }
    }
}