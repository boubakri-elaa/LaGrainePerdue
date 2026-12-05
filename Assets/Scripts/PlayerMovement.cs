using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float vitesse = 3f;
    public float forceSaut = 10f;
    public float dureeTriste = 1f;
    public float dureeJoie = 1.5f;
    public float dureeBravo = 2f;

    public GameObject texteGuide;
    public GameObject texteEchec;
    public GameObject texteBravo;
    public AudioClip sonSaut; 
    public AudioClip sonJoie;
    public AudioClip sonEchec;       // glisse le son d'échec ici        

    Rigidbody2D rb;
    AudioSource audioSrc;
    Animator anim;
    SpriteRenderer sr;
    Vector3 departJardinier;
    bool occupe = false;
    bool auSol = false;
    bool contreCaisse = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        audioSrc = GetComponent<AudioSource>();
        departJardinier = transform.position;

        texteGuide.SetActive(true);
        texteEchec.SetActive(false);
        texteBravo.SetActive(false);
    }

    void Update()
    {
        if (occupe)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("marche", false);
            anim.SetBool("pousse", false);
            anim.SetBool("enSaut", false);   // le saut ne doit pas écraser les autres animations
            return;
        }

        // Gauche / droite
        float h = 0;
        if (Input.GetKey(KeyCode.LeftArrow)) h = -1;
        if (Input.GetKey(KeyCode.RightArrow)) h = 1;

        rb.linearVelocity = new Vector2(h * vitesse, rb.linearVelocity.y);

        if (h < 0) sr.flipX = true;
        if (h > 0) sr.flipX = false;

        // Saut : Espace ou flèche du haut, seulement au sol
        bool demandeSaut = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow);
        if (demandeSaut && auSol)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forceSaut);
            audioSrc.PlayOneShot(sonSaut);
            auSol = false;
        }

        // Animations
        anim.SetBool("marche", h != 0 && auSol && !contreCaisse);
        anim.SetBool("pousse", h != 0 && auSol && contreCaisse);
        anim.SetBool("enSaut", !auSol);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sol") && rb.linearVelocity.y <= 0.1f)
            auSol = true;

        if (collision.gameObject.CompareTag("Caisse"))
            contreCaisse = true;

        if (occupe) return;

        if (collision.gameObject.CompareTag("Obstacle"))
            StartCoroutine(ChocEtRetour());
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sol") && rb.linearVelocity.y <= 0.1f)
            auSol = true;

        if (collision.gameObject.CompareTag("Caisse"))
            contreCaisse = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sol"))
            auSol = false;

        if (collision.gameObject.CompareTag("Caisse"))
            contreCaisse = false;
    }

    // Appelé par la graine une fois qu'elle a disparu
    public void Celebrer()
    {
        if (!occupe) StartCoroutine(JoieEtBravo());
    }

    IEnumerator ChocEtRetour()
{
    occupe = true;
    anim.SetBool("enSaut", false);
    anim.SetBool("marche", false);
    anim.SetBool("pousse", false);
    texteGuide.SetActive(false);
    texteEchec.SetActive(true);
    anim.SetTrigger("triste");
    audioSrc.PlayOneShot(sonEchec);

    yield return new WaitForSeconds(dureeTriste);

    // Recharge la scène : carton, boutons et graine reviennent à leur état de départ
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}

    IEnumerator JoieEtBravo()
    {
        occupe = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("marche", false);
        anim.SetBool("pousse", false);
        anim.SetBool("enSaut", false);
        texteGuide.SetActive(false);
        anim.SetTrigger("joie");
        audioSrc.PlayOneShot(sonJoie);

        yield return new WaitForSeconds(dureeJoie);

        texteBravo.SetActive(true);

        yield return new WaitForSeconds(dureeBravo);

        SceneManager.LoadScene("Marche");
    }
}