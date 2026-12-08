
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    public GameObject player;

    private bool deathStarted = false;

    void Update()
    {
        if (!deathStarted && player != null)
        {
            Player personagem = player.GetComponent<Player>();

            if (personagem != null && personagem.life <= 0)
            {
                deathStarted = true;
                StartCoroutine(RestartLevel());
            }
        }
    }

    IEnumerator RestartLevel()
    {
        yield return new WaitForSeconds(0.7f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}