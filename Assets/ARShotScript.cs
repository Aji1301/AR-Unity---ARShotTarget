using UnityEngine;
using UnityEngine.InputSystem;

public class ARShotScript : MonoBehaviour
{
    public GameObject bolaPrefab;
    public GameObject kamera;

    void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            GameObject bola = Instantiate(bolaPrefab, kamera.transform.position, kamera.transform.rotation);
            bola.GetComponent<Rigidbody>().AddForce(kamera.transform.forward * 5f, ForceMode.Impulse);
        }
    }
}