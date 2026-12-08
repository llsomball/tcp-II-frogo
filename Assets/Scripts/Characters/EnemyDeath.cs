using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyDeath : MonoBehaviour
{
    public GameObject enemy;

    private bool deathStarted = false;

    void Update()
    {
        if (!deathStarted && !enemy.activeSelf)
        {
            deathStarted = true;
            StartCoroutine(ReturnToFirstLevel());
        }
    }

    IEnumerator ReturnToFirstLevel()
    {
        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("FirstLevel");
    }
}