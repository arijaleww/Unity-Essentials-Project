using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallBall : MonoBehaviour
{
    [Header("SFX Settings")]
    public AudioClip hitSFX;     // Drag & drop SFX ke Inspector
    [Range(0f, 1f)]
    public float volume = 1f;    // Atur volume suara

    private void OnCollisionEnter(Collision collision)
    {
        // Cek apakah bola menyentuh objek dengan tag "Ground"
        if (collision.gameObject.CompareTag("Ground"))
        {
            // Mainkan SFX di posisi bola jatuh
            if (hitSFX != null)
            {
                AudioSource.PlayClipAtPoint(hitSFX, transform.position, volume);
            }
        }
    }
}
