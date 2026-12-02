using TMPro;
using UnityEngine;

public class Player_UI : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] TextMeshProUGUI playerLife;

    private void Awake()
    {
        player = FindAnyObjectByType<Player>();
    }

    private void Update()
    {
        playerLife.text = player.life.ToString();
    }
}
