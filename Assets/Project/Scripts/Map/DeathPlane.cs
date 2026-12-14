using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    public Camera spectatorCamera;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.SetActive(false);
        }
    }
}
