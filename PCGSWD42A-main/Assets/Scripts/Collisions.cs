using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
public class Collisions : MonoBehaviour
{
    bool hasPackage = false;
    int counter = 0;
    
    [SerializeField] float destroyDelay = 0.3f;

    [SerializeField] AudioClip pickupSound;
    [SerializeField] [Range(0,1)] float pickupVolume = 0.5f;
    [SerializeField] AudioClip deliverySound;
    [SerializeField] [Range(0,1)] float deliveryVolume = 0.5f;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] int totalPackages = 3;

    void Start()
    {
        scoreText.text = "Delivery Points :" + counter;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Pickup") && hasPackage == false)
        {
            Debug.Log("Package Collected");
            hasPackage = true;
            AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position, pickupVolume);
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, destroyDelay);
        }

        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Package Delivered");
            hasPackage = false;
            AudioSource.PlayClipAtPoint(deliverySound, Camera.main.transform.position, deliveryVolume);
            GetComponent<ParticleSystem>().Stop();
            counter += 1;

            Debug.Log("counter:" + counter);
            scoreText.text = "Delivery Points :" +counter;
            if (counter == totalPackages)
            {
                StartCoroutine(WinGame());
            }
        }

        IEnumerator WinGame()
        {
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene("Win");
        }
    }
}
