using UnityEngine;
using TMPro;

public class EnterCar : MonoBehaviour
{
    public Transform seat;
    public GameObject player;
    public GameObject pressText;

    public float enterDistance = 3f;

    private bool inside = false;
    private float cooldown = 0f;

    private Rigidbody playerRb;
    private CharacterController playerCC;
    private Collider playerCol;

    void Start()
    {
        playerRb = player.GetComponent<Rigidbody>();
        playerCC = player.GetComponent<CharacterController>();
        playerCol = player.GetComponent<Collider>();
    }

    void Update()
    {
        cooldown -= Time.deltaTime;

        float distance = Vector3.Distance(player.transform.position, seat.position);

        if (!inside && distance < enterDistance)
        {
            pressText.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E) && cooldown <= 0)
            {
                EnterTheCar();
                cooldown = 0.7f; // biraz daha güvenli
            }
        }
        else
        {
            if (!inside) pressText.SetActive(false);
        }

        if (inside && Input.GetKeyDown(KeyCode.E) && cooldown <= 0)
        {
            ExitTheCar();
            cooldown = 0.7f;
        }
    }

    void EnterTheCar()
    {
        // Player’ý seat pozisyonuna taþý
        player.transform.position = seat.position;
        player.transform.rotation = seat.rotation;

        // Physics ve controller devre dýþý
        if (playerRb != null) playerRb.isKinematic = true;
        if (playerCC != null) playerCC.enabled = false;
        if (playerCol != null) playerCol.enabled = false;

        inside = true;
        pressText.SetActive(false);
    }

    void ExitTheCar()
    {
        // Player’ý arabanýn yanýna býrak
        Vector3 exitPos = seat.position + seat.right * 3f;
        player.transform.position = exitPos;

        // Physics ve controller tekrar aktif
        if (playerRb != null) playerRb.isKinematic = false;
        if (playerCC != null) playerCC.enabled = true;
        if (playerCol != null) playerCol.enabled = true;

        inside = false;
    }
}