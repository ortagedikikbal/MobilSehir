using System.Collections;
using UnityEngine;
using TMPro;

public class DaktiloYaziEfekti : MonoBehaviour
{
    public TextMeshProUGUI yaziElementi;

    [TextArea(3, 10)]
    public string tamMetin = "DPU MERKEZ MAHALLESI\nProje 1: Mobil Sehir Simulasyonu";
    public float harfHizi = 0.05f;
    public float ekrandaKalmaSuresi = 3f;

    void Start()
    {
        if (yaziElementi != null)
        {
            yaziElementi.text = "";
            StartCoroutine(YaziyiYazdir());
        }
    }

    IEnumerator YaziyiYazdir()
    {
        foreach (char harf in tamMetin.ToCharArray())
        {
            yaziElementi.text += harf;
            yield return new WaitForSeconds(harfHizi);
        }

        yield return new WaitForSeconds(ekrandaKalmaSuresi);

        float sure = 1f;
        while (yaziElementi.color.a > 0)
        {
            Color yeniRenk = yaziElementi.color;
            yeniRenk.a -= Time.deltaTime / sure;
            yaziElementi.color = yeniRenk;
            yield return null;
        }

        gameObject.SetActive(false);
    }
}