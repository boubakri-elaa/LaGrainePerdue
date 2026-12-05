using UnityEngine;

public class Gestion : MonoBehaviour
{
    public Transform caisse;
    public GameObject boutonClique;
    public GameObject boutonMonde;
    public float distancePoussee = 0.3f;
    public AudioClip sonBouton;      // son d'apparition des boutons

    AudioSource audioSrc;
    Vector3 positionDepartCaisse;
    bool caisseAPoussee = false;

    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
        positionDepartCaisse = caisse.position;
        boutonClique.SetActive(false);
        boutonMonde.SetActive(false);
    }

    void Update()
    {
        // Le carton a bougé : on affiche le bouton « Clique ici »
        if (!caisseAPoussee && Vector3.Distance(caisse.position, positionDepartCaisse) > distancePoussee)
        {
            caisseAPoussee = true;
            boutonClique.SetActive(true);
            audioSrc.PlayOneShot(sonBouton);
        }
    }

    // Appelé par le clic sur le bouton « Clique ici »
    public void OnClicBoutonUI()
    {
        boutonClique.SetActive(false);
        boutonMonde.SetActive(true);
        audioSrc.PlayOneShot(sonBouton);
    }
}