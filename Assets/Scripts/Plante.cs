using UnityEngine;
using System.Collections;

// À mettre sur l'objet Plante (dans la scène Marche).
// Le décor change dès le salut du vendeur, puis la plante pousse ou se fane.
[RequireComponent(typeof(AudioSource))]
public class Plante : MonoBehaviour
{
    [Header("Références")]
    public SpriteRenderer rendu;          // le SpriteRenderer de la Plante
    public GameObject fondMarche;         // le décor actuel du marché
    public GameObject fondJardin;         // décor de la fin heureuse
    public GameObject fondTempete;        // décor de la fin triste
    public FinDuJeu finDuJeu;             // l'objet FinDuJeu (boutons de fin)

    [Header("Frames de la feuille Plante (0 à 19)")]
    public Sprite[] frames;               // 20 sprites, rangés dans l'ordre 0 à 19

    [Header("Tempête sur la plante")]
    public SpriteRenderer renduTempete;   // le SpriteRenderer de l'objet Tempete (enfant de Plante)
    public Sprite[] framesTempete;        // 16 sprites de la feuille Tempête, dans l'ordre 0 à 15
    public float delaiTempete = 0.2f;     // temps entre deux images de tempête
    public int cyclesTempete = 2;         // nombre de passages de l'animation de tempête

    [Header("Vitesse")]
    public float delaiEtapePatience = 1f; // temps entre deux étapes (patience)
    public float delaiEtapePotion = 0.3f; // temps entre deux étapes (potion)
    public float delaiBoutonsFin = 1.5f;  // pause avant l'apparition des boutons

    [Header("Sons de la plante")]
    public AudioClip sonPousse;           // la plante commence à grandir (patience seulement)
    public AudioClip sonTempete;          // la tempête commence
    public AudioClip sonMort;             // la plante meurt

    [Header("Sons du jardinier")]
    public AudioClip sonJoie;             // son de joie du jardinier
    public AudioClip sonTriste;           // son de tristesse du jardinier

    [Header("Test (laisser vide dans le jeu final)")]
    public string choixTest = "";         // "patience" ou "potion" pour tester seul

    // Indices des frames dans la feuille Plante
    readonly int[] etapesPatience = { 0, 1, 2, 3, 4, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19 };
    readonly int[] etapesPotionAvantTempete = { 5, 6, 7 };   // la fleur rose qui balance
    readonly int[] etapesPotionApresTempete = { 8, 9 };      // la fleur qui se fane

    // Indices des frames de tempête : éclairs (4 à 7) puis pluie (8 à 11)
    readonly int[] etapesTempete = { 4, 5, 6, 7, 8, 9, 10, 11 };

    Animator animJardinier;
    AudioSource audioJardinier;
    AudioSource audioPlante;

    void Start()
    {
        rendu.enabled = false;
        if (renduTempete != null) renduTempete.enabled = false;

        audioPlante = GetComponent<AudioSource>();

        // trouve le Jardinier automatiquement
        PlayerMovement joueur = FindFirstObjectByType<PlayerMovement>();
        if (joueur != null)
        {
            animJardinier = joueur.GetComponent<Animator>();
            audioJardinier = joueur.GetComponent<AudioSource>();
        }

        if (choixTest != "") Demarrer(choixTest);
    }

    // Appelé au moment où le vendeur salue après l'échange
    public void Demarrer(string choix)
    {
        rendu.enabled = true;

        if (choix == "patience")
        {
            Jouer(sonPousse);          // son de croissance : seulement pour la patience
            ChangerDecor(fondJardin);
            StartCoroutine(CroissancePatience());
        }
        else
        {
            ChangerDecor(fondTempete);
            StartCoroutine(CroissancePotion());
        }
    }

    IEnumerator CroissancePatience()
    {
        foreach (int i in etapesPatience)
        {
            rendu.sprite = frames[i];
            yield return new WaitForSeconds(delaiEtapePatience);
        }

        // la plante est grande : le jardinier est content, puis la fin s'affiche
        Joie();
        yield return new WaitForSeconds(delaiBoutonsFin);
        if (finDuJeu != null) finDuJeu.AfficherFin();
    }

    IEnumerator CroissancePotion()
    {
        // la plante pousse vite
        foreach (int i in etapesPotionAvantTempete)
        {
            rendu.sprite = frames[i];
            yield return new WaitForSeconds(delaiEtapePotion);
        }

        // la tempête passe sur la plante
        yield return StartCoroutine(Tempete());

        // la plante se fane
        Jouer(sonMort);
        foreach (int i in etapesPotionApresTempete)
        {
            rendu.sprite = frames[i];
            yield return new WaitForSeconds(delaiEtapePotion);
        }

        // la plante est morte : le jardinier est triste, puis la fin s'affiche
        Triste();
        yield return new WaitForSeconds(delaiBoutonsFin);
        if (finDuJeu != null) finDuJeu.AfficherFin();
    }

    // Anime la tempête par-dessus la plante
    IEnumerator Tempete()
    {
        if (renduTempete == null || framesTempete.Length == 0) yield break;

        renduTempete.enabled = true;
        Jouer(sonTempete);

        for (int cycle = 0; cycle < cyclesTempete; cycle++)
        {
            foreach (int i in etapesTempete)
            {
                renduTempete.sprite = framesTempete[i];
                yield return new WaitForSeconds(delaiTempete);
            }
        }

        renduTempete.enabled = false;
    }

    // Joue un son sur l'Audio Source de la Plante
    void Jouer(AudioClip son)
    {
        if (audioPlante != null && son != null) audioPlante.PlayOneShot(son);
    }

    void Joie()
    {
        if (animJardinier != null)
        {
            animJardinier.SetBool("fin", true);   // bloque le retour à l'attente
            animJardinier.SetTrigger("joie");
        }
        if (audioJardinier != null && sonJoie != null) audioJardinier.PlayOneShot(sonJoie);
    }

    void Triste()
    {
        if (animJardinier != null)
        {
            animJardinier.SetBool("fin", true);   // bloque le retour à l'attente
            animJardinier.SetTrigger("triste");
        }
        if (audioJardinier != null && sonTriste != null) audioJardinier.PlayOneShot(sonTriste);
    }

    void ChangerDecor(GameObject nouveauDecor)
    {
        if (fondMarche != null) fondMarche.SetActive(false);
        if (nouveauDecor != null) nouveauDecor.SetActive(true);
    }
}