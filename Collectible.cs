using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed;
    public GameObject onCollectEffect;
    public AudioClip collectSFX; // Tambahan: SFX ketika dikoleksi
    public float sfxVolume; // Volume SFX

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         transform.Rotate(0, rotationSpeed, 0); 
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
          // Destroy the collectible
         Destroy(gameObject);

         // instantiate the particle effect
         Instantiate(onCollectEffect, transform.position, transform.rotation);

          // Mainkan sound effect
        if(collectSFX != null)
          {
                AudioSource.PlayClipAtPoint(collectSFX, transform.position, sfxVolume);
          }
       }
    }
}
