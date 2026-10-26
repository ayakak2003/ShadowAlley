using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private Animator anim;
    private bool isRightTurn = true; // متغير للتبديل بين اليمين والشمال

    void Start()
    {
        anim = GetComponent<Animator>();
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {
        // 1. كليك الماوس الأيسر: يبدل بين ضربة يمين وضربة شمال تلقائياً
        if (Input.GetMouseButtonDown(0))
        {
            if (anim != null)
            {
                if (isRightTurn)
                {
                    anim.SetTrigger("PunchRight");
                }
                else
                {
                    anim.SetTrigger("PunchLeft");
                }
                
                // عكس الدور للضربة القادمة
                isRightTurn = !isRightTurn;
            }
        }

        // 2. كليك الماوس الأيمن: للدفع (Push)
        if (Input.GetMouseButtonDown(1))
        {
            if (anim != null)
            {
                anim.SetTrigger("Push");
            }
        }
    }
}