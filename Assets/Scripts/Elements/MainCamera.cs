using UnityEngine;

public class MainCamera : MonoBehaviour
{
    public Player player; // Takip edilecek karakter
    public float offsetZ = -10f; // Kameranýn karakterin ne kadar arkasýnda duracaðý
    public float offsetY = 5f;  // Kameranýn ne kadar yukarýda duracaðý

    void Start()
    {
        // Oyun baþladýðýnda sahnede "Player" ismindeki objeyi bul ve kameraya baðla
        if (player == null)
        {
            player = GameObject.FindWithTag("Player").GetComponent<Player>();
        }
    }
    void LateUpdate()
    {
        if (player == null) return;

        Debug.Log("Kamera güncelleniyor, Player Z: " + player.transform.position.z);

        transform.position = new Vector3(
            transform.position.x,
            player.transform.position.y + offsetY,
            player.transform.position.z + offsetZ
        );
    }

}
