using UnityEngine;
using System.Collections;
using TMPro;

// À mettre sur le Vendeur (qui a un Box Collider 2D en Is Trigger et un Audio Source).
// Le jardinier arrive : le vendeur salue, parle, puis les boutons apparaissent.
// Au choix : le vendeur offre l'objet, le jardinier le prend,
// puis (après un délai réglable) le vendeur dit au revoir.
public class DialogueVendeur : MonoBehaviour
{
    [Header("Références")]
    public Animator animVendeur;          // l'Animator du Vendeur
    public TMP_Text texteDialogue;        // Texte_Dialogue
    public GameObject boutonPatience;     // Bouton_Patience
    public GameObject boutonPotion;       // Bouton_Potion

    [Header("Sons")]
    public AudioSource audioVendeur;      // l'Audio Source du Vendeur
    public AudioClip sonSalut;            // salut du début
    public AudioClip sonParle;            // parole
    public float dureeParle = 1f;         // durée de la parole, en secondes
    public AudioClip sonOffre;            // le vendeur tend l'objet
    public AudioClip sonPrise;            // le jardinier attrape l'objet
    public AudioClip sonAuRevoir;         // au revoir de la fin

    [Header("Dialogue")]
    [TextArea]
    public string message = "Bonjour, petit jardinier ! Veux-tu faire pousser ta graine avec patience, ou avec ma potion magique ?";
    public float delaiSalue = 1.2f;       // temps du salut avant de parler
    public float delaiBoutons = 2.5f;     // temps (depuis le début du salut) avant les boutons

    [Header("Échange (à régler en regardant le jeu)")]
    public float delaiPrendGraine = 0.75f;  // moment où le jardinier attrape la graine (depuis le début de l'offre)
    public float delaiPrendPotion = 1.0f;   // moment où le jardinier attrape la potion (depuis le début de l'offre)
    public float delaiAuRevoir = 2.5f;      // entre le geste du jardinier et le "au revoir" du vendeur
    public float dureeAuRevoir = 1.5f;      // durée du "au revoir" avant de libérer le jardinier

    bool dejaDeclenche = false;
    GameObject joueur;

    void Start()
    {
        CacherDialogue();
    }

    void OnTriggerEnter2D(Collider2D autre)
    {
        if (dejaDeclenche || !autre.CompareTag("Player")) return;

        dejaDeclenche = true;
        joueur = autre.gameObject;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        BloquerJoueur(true);

        // le texte apparaît en même temps que le salut
        animVendeur.SetTrigger("salue");
        JouerVendeur(sonSalut);
        texteDialogue.text = message;
        texteDialogue.gameObject.SetActive(true);

        yield return new WaitForSeconds(delaiSalue);
        animVendeur.SetTrigger("parle");
        StartCoroutine(JouerExtrait(sonParle, dureeParle));

        float attenteRestante = Mathf.Max(0f, delaiBoutons - delaiSalue);
        yield return new WaitForSeconds(attenteRestante);
        boutonPatience.SetActive(true);
        boutonPotion.SetActive(true);
    }

    // Bouton "Patience" (On Click)
    public void ChoisirPatience()
    {
        CacherDialogue();
        Progression.choix = "patience";
        StartCoroutine(Echange("offreGraine", "prendGraine", delaiPrendGraine, true));
    }

    // Bouton "Potion magique" (On Click)
    public void ChoisirPotion()
    {
        CacherDialogue();
        Progression.choix = "potion";
        // Après l'échange, le jardinier reste bloqué : l'étape 7 chargera la scène suivante.
        StartCoroutine(Echange("offrePotion", "prendPotion", delaiPrendPotion, false));
    }

    IEnumerator Echange(string triggerVendeur, string triggerJoueur, float delaiPrise, bool libererApres)
    {
        animVendeur.SetTrigger(triggerVendeur);
        JouerVendeur(sonOffre);

        // le jardinier attrape l'objet au moment où le vendeur le tend
        yield return new WaitForSeconds(delaiPrise);
        joueur.GetComponent<Animator>().SetTrigger(triggerJoueur);
        JouerJardinier(sonPrise);

        // on laisse le jardinier finir son geste, puis le vendeur dit au revoir
        yield return new WaitForSeconds(delaiAuRevoir);
        animVendeur.SetTrigger("salue");
        JouerVendeur(sonAuRevoir);

        yield return new WaitForSeconds(dureeAuRevoir);
        if (libererApres) BloquerJoueur(false);
    }

    void CacherDialogue()
    {
        texteDialogue.gameObject.SetActive(false);
        boutonPatience.SetActive(false);
        boutonPotion.SetActive(false);
    }

    void BloquerJoueur(bool bloquer)
    {
        PlayerMovement mouvement = joueur.GetComponent<PlayerMovement>();
        if (mouvement != null) mouvement.Bloquer(bloquer);
    }

    // Joue un son entier sur l'Audio Source du Vendeur
    void JouerVendeur(AudioClip son)
    {
        if (audioVendeur != null && son != null) audioVendeur.PlayOneShot(son);
    }

    // Joue un son sur l'Audio Source du Jardinier
    void JouerJardinier(AudioClip son)
    {
        if (joueur == null || son == null) return;
        AudioSource sourceJardinier = joueur.GetComponent<AudioSource>();
        if (sourceJardinier != null) sourceJardinier.PlayOneShot(son);
    }

    // Joue seulement les premières secondes d'un son
    IEnumerator JouerExtrait(AudioClip son, float duree)
    {
        if (audioVendeur == null || son == null) yield break;

        audioVendeur.clip = son;
        audioVendeur.Play();
        yield return new WaitForSeconds(duree);
        audioVendeur.Stop();
    }
}