using UnityEngine;

public class Restart : MonoBehaviour
{ 
    [SerializeField] GameObject objChangeScene;
    [SerializeField] Player player;

    private void Awake()
    {
        player = FindAnyObjectByType<Player>();
    }

    public void RestartLevel()
    {
            objChangeScene.SetActive(true);
            ChangeScene changeScene = FindAnyObjectByType<ChangeScene>();
            changeScene.StartFade();
    }
}
