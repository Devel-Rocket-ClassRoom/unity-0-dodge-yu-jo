using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float speedBuffTimer;

    private int bomb = 3;
    public int Bomb
    {
        get { return bomb; }
        set 
        {  
            bomb = value;
            gameManager.SetBombUI(bomb);
        }
    }

    private int hp = 3;
    private float invulnerableTimer = 1f;

    private const float k_SpeedNormal = 8f;
    private const float k_SpeedBuffed = 12f;

    public Renderer renderer;

    public GameManager gameManager;
    public Rigidbody rigidbody;
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        gameManager = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
        renderer = GetComponent<Renderer>();
    }

    // Update is called once per frames
    void Update()
    {

        if (speedBuffTimer>0)
        {
            speedBuffTimer -= Time.deltaTime;
            if (speedBuffTimer <= 0)
            {
                speed = k_SpeedNormal;
            }
        }
        if (invulnerableTimer > 0)
        {
            invulnerableTimer -= Time.deltaTime;

            if( (int)(invulnerableTimer*4)%2 ==0)
            {
                renderer.enabled = false;
            }
            else
            {
                renderer.enabled = true;
            }

            if (invulnerableTimer <= 0)
            {
                renderer.enabled = true;
            }
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        
        Vector3 direction = new Vector3(h, 0f, v);

        direction = Vector3.ClampMagnitude(direction, 1f);
        rigidbody.linearVelocity = direction * speed;

        if (Input.GetKeyDown(KeyCode.B))
        {
            UseBomb();
        }
    }
    public void BombUp()
    {
        if(bomb >= 3)
        {
            return;
        }
        Bomb = Bomb + 1;
    }
    public void SpeedUp()
    {
        speedBuffTimer = 3f;
        speed = k_SpeedBuffed;
    }

    public void UseBomb()
    {
        if(Bomb <= 0 || hp <= 0 || gameManager.pause)
        {
            return;
        }
        Bomb -= 1;

        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
        foreach (GameObject bullet in bullets)
        {
            Destroy(bullet);
        }
        invulnerableTimer = 1f;
    }
    public void TakeDamaged()
    {
        if(invulnerableTimer > 0)
        {
            return;
        }
        hp -= 1;
        invulnerableTimer = 1f;
        gameManager.SetHPUI(hp);
        if(hp <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
        gameObject.SetActive(false);
        gameManager.EndGame();
    }
}
