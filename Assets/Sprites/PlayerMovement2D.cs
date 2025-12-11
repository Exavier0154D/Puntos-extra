using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    Rigidbody2D rb;
    Vector2 movement;

    [Header("Vidas")]
    public int maxLives = 3;
    int currentLives;
    bool isGameOver = false;

    [Header("Puntaje")]
    public int scorePerVegetal = 10;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentLives = maxLives;

        if (GameUI.Instance != null)
        {
            GameUI.Instance.SetLives(currentLives); // contador vidas
            GameUI.Instance.SetScore(0);            // contador puntos
        }
    }

    void Update()
    {
        if (isGameOver)
        {
            movement = Vector2.zero;
            return;
        }

        float moveX = 0f;
        float moveY = 0f;

        if (Input.GetKey(KeyCode.A)) moveX = -1;
        if (Input.GetKey(KeyCode.D)) moveX =  1;
        if (Input.GetKey(KeyCode.W)) moveY =  1;
        if (Input.GetKey(KeyCode.S)) moveY = -1;

        movement = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        if (isGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement * moveSpeed;
    }

    // ✅ AQUÍ SE DECIDE SI ES BUENO O MALO
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver) return;

        Item item = other.GetComponent<Item>();
        if (item == null) return;

        if (item.type == Item.ItemType.Vegetal)
        {
            // Vegetal: sumar puntos
            if (GameUI.Instance != null)
                GameUI.Instance.AddScore(scorePerVegetal);

            Destroy(other.gameObject);
        }
        else if (item.type == Item.ItemType.Basura)
        {
            // Basura: quitar vida
            LoseLife(1);
            Destroy(other.gameObject);
        }
    }

    void LoseLife(int amount)
    {
        currentLives -= amount;
        if (currentLives < 0) currentLives = 0;

        if (GameUI.Instance != null)
            GameUI.Instance.SetLives(currentLives);

        if (currentLives <= 0)
            GameOver();
    }

    void GameOver()
    {
        isGameOver = true;
        rb.linearVelocity = Vector2.zero;
        Debug.Log("GAME OVER");
    }
}
