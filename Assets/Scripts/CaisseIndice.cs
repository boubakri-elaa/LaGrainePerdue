using UnityEngine;

public class CaisseIndice : MonoBehaviour
{
    Animator anim;
    int calqueMur;

    void Start()
    {
        anim = GetComponent<Animator>();
        calqueMur = LayerMask.NameToLayer("MurCaisse");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Le carton touche un mur : le glow s'arrête
        if (collision.gameObject.layer == calqueMur)
            anim.speed = 0f;
    }
}