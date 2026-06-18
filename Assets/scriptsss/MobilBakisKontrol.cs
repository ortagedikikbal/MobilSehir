using UnityEngine;
using UnityEngine.EventSystems;

public class MobilBakisKontrol : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public Transform karakterGövdesi; // FPSController ana objesi
    public Transform kameraTransform;  // FPSController içindeki kamera

    public float hassasiyet = 0.2f;
    public float dikeyBakisSiniri = 70f;

    private Vector2 dokunmaPozisyonu;
    private Vector2 rotasyon;

    void Start()
    {
        // Eðer el ile atanmadýysa FPSController içindeki kamerayý otomatik bulmaya çalýþýr
        if (kameraTransform == null) kameraTransform = Camera.main.transform;
        if (karakterGövdesi == null) karakterGövdesi = transform.root;

        // Mevcut rotasyonlarý baþlangýç deðeri olarak alýyoruz
        rotasyon.y = karakterGövdesi.localRotation.eulerAngles.y;
        rotasyon.x = kameraTransform.localRotation.eulerAngles.x;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        dokunmaPozisyonu = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.position - dokunmaPozisyonu;
        dokunmaPozisyonu = eventData.position;

        // Parmaðýn saða-sola ve yukarý-aþaðý hareketine göre rotasyon hesaplama
        rotasyon.y += delta.x * hassasiyet;
        rotasyon.x -= delta.y * hassasiyet;

        // Kafayý çok fazla yukarý veya aþaðý eðip takla attýrmamak için sýnýr koyuyoruz
        rotasyon.x = Mathf.Clamp(rotasyon.x, -dikeyBakisSiniri, dikeyBakisSiniri);

        // Kamerayý yukarý aþaðý, karakter gövdesini ise saða sola döndürüyoruz
        kameraTransform.localRotation = Quaternion.Euler(rotasyon.x, 0, 0);
        karakterGövdesi.localRotation = Quaternion.Euler(0, rotasyon.y, 0);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Parmak ekrandan çekildiðinde yapýlacak bir iþlem yok
    }
}