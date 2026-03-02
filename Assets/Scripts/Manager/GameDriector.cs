using System;
using UnityEngine;

public class GameDriector : MonoBehaviour
{
    public Score score;
    public static GameDriector Instance;
    public GameObject playerPrefabs;
    public LevelManager LevelManager;
    public Gold gold;
    private void Awake()
    {
        // 2. ADIM: Kapýyý bu objeye baðlýyoruz
        // Oyun açýldýðýnda "Instance" dendiðinde bu objeye gidilecek
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        createPlayer();
    }

    private void createPlayer()
    {
        Vector3 startPosition = Vector3.zero;
        Quaternion startRotation = Quaternion.identity;

        // "GameObject" büyük harfle yazýlmalý. 
        // "player" deðiþkenine Instantiate ettiðimiz objeyi atýyoruz.
        GameObject player = Instantiate(playerPrefabs, startPosition, startRotation);

        // ScoreManager üzerindeki metoda, yeni oluþturduðumuz oyuncunun Transform'unu gönderiyoruz
        score.scorePlayer(player.transform);
    }

    public void nextStep()
    {
        LevelManager.nextStepPlace();
    }


    public void collectableGoldGD()
    {
        gold.collectGold();
    }
}
