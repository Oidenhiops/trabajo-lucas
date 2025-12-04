using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform rifleStart;
    [SerializeField] private Text HpText;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private GameObject GameOver;
    [SerializeField] private GameObject Victory;
    [SerializeField] private bool cantTakeDamage = false;
    [SerializeField] private Vector2 inputs;
    [SerializeField] private Vector3 movementDirection;
    [SerializeField] private float gravity;
    [SerializeField] private float movementSpeed;
    [SerializeField] private Vector3 camRight;
    [SerializeField] private Vector3 camForward;
    public int amountEnemies;
    public float health = 0;

    void Start()
    {
        ChangeHealth(0);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ChangeHealth(int hp)
    {
        health += hp;
        if (health > 100)
        {
            health = 100;
        }
        else if (health <= 0)
        {
            Lost();
        }
        HpText.text = health.ToString();
    }

    public void Win()
    {
        Victory.SetActive(true);
        Destroy(GetComponent<PlayerLook>());
        Cursor.lockState = CursorLockMode.None;
    }

    public void Lost()
    {
        GameOver.SetActive(true);
        Destroy(GetComponent<PlayerLook>());
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        inputs.x = Input.GetAxis("Horizontal");
        inputs.y = Input.GetAxis("Vertical");
        inputs.Normalize();

        camRight = Camera.main.transform.right.normalized;
        camForward = Camera.main.transform.forward.normalized;
        camRight.y = 0;
        camForward.y = 0;

        movementDirection = (inputs.x * camRight + inputs.y * camForward).normalized;

        movementDirection *= movementSpeed;

        ApplyGravity();

        movementDirection.y = gravity;

        characterController.Move(movementDirection * Time.deltaTime);

        if (Input.GetMouseButtonDown(0))
        {
            GameObject buf = Instantiate(bullet);
            buf.transform.position = rifleStart.position;
            buf.GetComponent<Bullet>().setDirection(rifleStart.forward);
            buf.transform.rotation = rifleStart.rotation;
            Destroy(buf, 5f);
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            Collider[] tar = Physics.OverlapSphere(transform.position, 2);
            foreach (var item in tar)
            {
                if (item.tag == "Enemy")
                {
                    Destroy(item.gameObject);
                }
            }
        }

        Collider[] targets = Physics.OverlapSphere(transform.position, 3);
        foreach (var item in targets)
        {
            if (item.tag == "Heal")
            {
                ChangeHealth(50);
                Destroy(item.gameObject);
            }
            if (item.tag == "Finish")
            {
                Win();
            }
            if (item.tag == "Enemy")
            {
                Lost();
            }
        }
    }
    public void DiscountEnemyAfterDead()
    {
        amountEnemies--;
        if (amountEnemies <= 0)
        {
            Win();
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Heal"))
        {
            ChangeHealth(50);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Finish"))
        {
            Win();
        }
    }
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !cantTakeDamage)
        {
            cantTakeDamage = true;
            StartCoroutine(ResetDamageCooldown());
            ChangeHealth(-10);
        }
    }
    private IEnumerator ResetDamageCooldown()
    {
        yield return new WaitForSeconds(0.1f);
        cantTakeDamage = false;
    }
    void ApplyGravity()
    {
        if (characterController.isGrounded)
        {
            gravity = -0.5f;
        }
        else
        {
            gravity += -9.81f * Time.deltaTime;
        }
    }
}
