using UnityEngine;
using UnityEngine.UI;

public class WrongShot : MonoBehaviour
{
    public GameObject screenPanel;

    private void OnTriggerEnter(Collider other)
    {
        // Mengubah layar menjadi merah transparan saat bola mengenai Not Target
        screenPanel.GetComponent<Image>().color = new Color(1.0f, 0.0f, 0.0f, 0.2f);
    }
}