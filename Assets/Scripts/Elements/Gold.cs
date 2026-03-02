using TMPro;
using UnityEngine;

public class Gold : MonoBehaviour
{
    public TextMeshPro totalGoldMesh;
    public TextMeshPro goldMesh;
    int totalGold;
    int gold = 0;
    void Start()
    {
        totalGold = PlayerPrefs.GetInt("totalGold", 0);
        totalGoldMesh.text="Toplam:"+totalGold;
        goldMesh.text = "Þuan:" + gold;
    }

    public void collectGold()
    {
        totalGold++;
        gold++;
        totalGoldMesh.text = "Toplam:" + totalGold;
        goldMesh.text = "Þuan:" + gold;
        PlayerPrefs.SetInt("totalGold",totalGold);
        PlayerPrefs.Save();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
