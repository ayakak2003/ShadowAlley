using UnityEngine;

public class BulletTracer : MonoBehaviour
{
    private LineRenderer lineRend;

    void Start()
    {
        lineRend = GetComponent<LineRenderer>();
        // إخفاء الخط في البداية حتى يتم إطلاق النار
        if (lineRend != null)
        {
            lineRend.positionCount = 0;
        }
    }

    // دالة عامة لاستدعائها عند إطلاق الرصاص لرسم خط الطلقة
    public void ShowBulletPath(Vector3 startPoint, Vector3 endPoint)
    {
        if (lineRend != null)
        {
            lineRend.positionCount = 2;
            lineRend.SetPosition(0, startPoint);
            lineRend.SetPosition(1, endPoint);

            // إيقاف الخط بعد جزء من الثانية (مثلاً 0.05 ثانية) ليعطي تأثير طلقة سريعة
            CancelInvoke("HideLine");
            Invoke("HideLine", 0.05f);
        }
    }

    void HideLine()
    {
        if (lineRend != null)
        {
            lineRend.positionCount = 0;
        }
    }
}