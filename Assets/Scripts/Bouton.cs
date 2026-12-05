using UnityEngine;

public class Bouton : MonoBehaviour
{
    public GameObject graine;   // glisse Graine ici

    Collider2D maZone;
    Collider2D zoneJoueur;
    bool dejaActive = false;

    void Start()
    {
        maZone = GetComponent<Collider2D>();
        zoneJoueur = FindFirstObjectByType<PlayerMovement>().GetComponent<Collider2D>();
    }

    void Update()
    {
        if (dejaActive) return;

        // Le jardinier touche le bouton (ça marche aussi s'il est déjà dessus au moment de l'apparition)
        if (maZone.bounds.Intersects(zoneJoueur.bounds))
        {
            dejaActive = true;
            graine.SetActive(true);     // la graine apparaît au fond de la pièce
            gameObject.SetActive(false); // le bouton et sa flèche disparaissent
        }
    }
}