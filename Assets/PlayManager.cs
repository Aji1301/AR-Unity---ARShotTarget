using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayManager : MonoBehaviour
{
    public void klikPlay()
    {
        SceneManager.LoadScene(1); // Memuat scene indeks 1 (ARShotTarget)
    }
}