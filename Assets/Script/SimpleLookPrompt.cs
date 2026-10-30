using UnityEngine;

public class SimpleLookPrompt : MonoBehaviour
{
    public float rayDistance = 3.0f;     // مسافة النظر
    public GameObject pressEImageUI;     // اسحب هنا "صورة" Press E الموجودة في الـ Canvas

    void Start()
    {
        // أول ما تبدأ اللعبة، أخفِ الصورة
        if (pressEImageUI != null)
        {
            pressEImageUI.SetActive(false);
        }
    }

    void Update()
    {
        // إطلاق شعاع من منتصف الشاشة (الكاميرا) إلى الأمام
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // إذا الشعاع خبط بشيء ضمن المسافة المحددة
        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            // تحقق إذا كان الشي اللي بتطلع عليه الـ Tag تبعه "AK" أو اسمه يحتوي على "AK"
            if (hit.collider.CompareTag("AK") || hit.collider.gameObject.name.Contains("AK"))
            {
                if (pressEImageUI != null)
                {
                    pressEImageUI.SetActive(true); // أظهر صورة Press E!
                }
                return;
            }
        }

        // إذا ما كنت بتطلع على السلاح، اخفِ الصورة
        if (pressEImageUI != null)
        {
            pressEImageUI.SetActive(false);
        }
    }
}