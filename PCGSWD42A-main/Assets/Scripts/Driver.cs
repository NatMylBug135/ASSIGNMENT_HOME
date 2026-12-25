using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
public class Driver : MonoBehaviour
{

    bool foward = false;
    bool reverse = false;
    bool left = false;
    bool right = false;
    bool boost = false;
    int health = 100;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float steerSpeed = 150f;



    [SerializeField] TMP_Text boostText;
    [SerializeField] TMP_Text healthText;
    [SerializeField] SpriteRenderer driverSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostText.gameObject.SetActive(false);
        healthText.text = "Driver Health: " + health;
        StartCoroutine(HealthRegen());
    }

    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;


        if (Keyboard.current?.wKey.isPressed == true || foward)
        {
            move = 1f;
        }

        if (Keyboard.current?.sKey.isPressed == true || reverse)
        {
            move = -1f;
        }

        if (Keyboard.current?.aKey.isPressed == true || left)
        {
            steer = 1f;
        }

        if (Keyboard.current?.dKey.isPressed == true || right)
        {
            steer = -1f;
        }

        float moveAmount = move * moveSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed * Time.deltaTime;

        transform.Rotate(0, 0, steerAmount);
        transform.Translate(0, moveAmount, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost") && boost == false)
        {
            boost = true;
            boostText.gameObject.SetActive(true);
            moveSpeed = boostSpeed;
            Destroy(collision.gameObject);
            StartCoroutine(SpeedBoost());
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = regularSpeed;
        boost = false;
        boostText.gameObject.SetActive(false);
        health -= 10;
        StartCoroutine(Damage());
        Debug.Log("counter" + health);
        healthText.text = "Driver Health: " + health;
    }
    IEnumerator Damage()
    {
        driverSprite.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        driverSprite.color = Color.white;
    }


    IEnumerator SpeedBoost()
    {
        yield return new WaitForSeconds(5f);
        moveSpeed = regularSpeed;
        boost = false;
        boostText.gameObject.SetActive(false);
    }
    IEnumerator HealthRegen()
    {
        while (true)
        {
            yield return new WaitForSeconds(10f);

            if (health < 100)
            {
                health += 5;
                health = Mathf.Min(health, 100);
                healthText.text = "Driver Health: " + health;
            }
        }
    }

    public void FowardDown()
    {
        foward = true;
    }

    public void FowardUp()
    {
        foward = false;
    }

    public void ReverseDown()
    {
        reverse = true;
    }

    public void ReverseUp()
    {
        reverse = false;
    }

    public void LeftLeft()
    {
        left = true;
    }

    public void LeftRight()
    {
        left = false;
    }

    public void RightLeft()
    {
        right = false;
    }

    public void RightRight()
    {
        right = true;
    }
}
