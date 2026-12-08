using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossDeath : MonoBehaviour
{
    public GameObject boss;

    private bool deathStarted = false;

    void Update()
    {
        if (!deathStarted && !boss.activeSelf)
        {
            deathStarted = true;
            StartCoroutine(ReturnToVictory());
        }
    }

    IEnumerator ReturnToVictory()
    {
        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("Victory");
    }
}