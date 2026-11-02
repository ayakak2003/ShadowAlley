using UnityEngine;

public class ChainScroll : MonoBehaviour
{
    private Material chainMaterial;
    public float scrollSpeed = 5f; // سرعة حركة الأسنان (قدر تزيدها أو تنقصها من الـ Inspector)

    void Start()
    {
        // جلب الماتيريال الخاصة بالمنشار من الـ Renderer
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            // بنستخدم sharedMaterial أو material حسب إعدادات الموديل
            chainMaterial = rend.material;
        }
    }

    void Update()
    {
        if (chainMaterial != null)
        {
            // حساب حركة الإزاحة بناءً على الوقت والسرعة
            float offset = Time.time * scrollSpeed;
            
            // تغيير الإحداثي العمودي أو الأفقي (ح حسب تصميم التكتشر عندك، غالباً Y أو X)
            chainMaterial.mainTextureOffset = new Vector2(0, -offset);
        }
    }
}