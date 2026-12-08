using UnityEngine;
using System.Collections;

public class TutorialPoint : MonoBehaviour
{
    public GameObject tutorial1;
    public GameObject tutorial2;

    private bool jaAtivou = false;

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Player") && !jaAtivou)
        {
            jaAtivou = true;
            StartCoroutine(ChangeTutorial());
        }
    }

    private IEnumerator ChangeTutorial()
    {
        yield return new WaitForSeconds(0.5f);

        tutorial1.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        tutorial2.SetActive(true);

        gameObject.SetActive(false);
    }
}