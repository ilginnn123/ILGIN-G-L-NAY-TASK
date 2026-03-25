using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;

    // Değiştirebileceğimiz ayarlar
    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        // Karakterin üzerindeki CharacterController'ı otomatik bulup tanımlıyoruz
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. Karakterin yerde olup olmadığını kontrol et
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Yere basarken havada süzülmemesi için
        }

        // 2. Yürüme Mekaniği (WASD veya Yön Tuşları)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        // 3. Zıplama Mekaniği (Space Tuşu)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 4. Yerçekimi Uygulaması
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}