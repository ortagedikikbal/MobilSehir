using UnityEngine;

public class JoystickKameraKontrol : MonoBehaviour
{
    private FixedJoystick joystick;
    public float hareketHizi = 5f;
    private CharacterController characterController;
    public Transform kameraTransform; // Kameranýn bakýþ yönünü almak için

    void Start()
    {
        joystick = FindObjectOfType<FixedJoystick>();
        characterController = GetComponent<CharacterController>();

        // Eðer el ile kamera atanmadýysa içindeki kamerayý otomatik bulur
        if (kameraTransform == null)
        {
            kameraTransform = GetComponentInChildren<Camera>().transform;
        }
    }

    void Update()
    {
        if (joystick != null && characterController != null && kameraTransform != null)
        {
            float yatay = joystick.Horizontal;
            float dikey = joystick.Vertical;

            // Kameranýn baktýðý yönü referans alýyoruz (Y eksenini sýfýrlayarak sadece yerde yürümesini saðlýyoruz)
            Vector3 kameraIleri = kameraTransform.forward;
            Vector3 kameraSag = kameraTransform.right;
            kameraIleri.y = 0;
            kameraSag.y = 0;
            kameraIleri.Normalize();
            kameraSag.Normalize();

            // Yeni hareket yönümüz
            Vector3 hareketYonu = (kameraIleri * dikey) + (kameraSag * yatay);

            // Karakteri hareket ettir ve yerçekimi uygulayarak yere basmasýný saðla
            Vector3 finalHareket = hareketYonu * hareketHizi;
            finalHareket.y = Physics.gravity.y; // Karakter havada kalmasýn, yere bassýn

            characterController.Move(finalHareket * Time.deltaTime);
        }
    }
}