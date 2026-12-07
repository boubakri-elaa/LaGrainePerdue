using UnityEngine;

// À mettre sur un objet vide "Fond" (position 0,0,0).
// Le fond d'origine (l'image du marché) est un ENFANT de "Fond" : on le glisse dans le champ "Modele".
// Au lancement, le script ajoute des copies à droite, en miroir une fois sur deux :
// les bords se raccordent parfaitement, et le décor devient 2 ou 3 fois plus long.
public class FondLong : MonoBehaviour
{
    public SpriteRenderer modele;     // l'image du marché (enfant de "Fond")
    public int nombreCopies = 2;      // nombre d'images au total (1 = pas de copie)

    [Range(0.05f, 1f)]
    public float partieDerniereCopie = 0.2f;   // seule cette partie de la DERNIÈRE copie est accessible
                                               // (0.3 = un petit morceau en miroir, 1 = copie entière)

    [Header("Valeurs calculées (à lire pendant le Play)")]
    public float largeurUneImage;
    public float bordGauche;
    public float bordDroit;

    // Utilisés par la caméra
    public float Gauche { get { return modele.bounds.min.x; } }
    public float Droite
    {
        get
        {
            float largeur = modele.bounds.size.x;
            if (nombreCopies <= 1) return modele.bounds.min.x + largeur;
            return modele.bounds.min.x + largeur * (nombreCopies - 1 + partieDerniereCopie);
        }
    }

    void Start()
    {
        float largeur = modele.bounds.size.x;

        for (int i = 1; i < nombreCopies; i++)
        {
            SpriteRenderer copie = Instantiate(modele, transform);
            copie.transform.position = modele.transform.position + new Vector3(largeur * i, 0f, 0f);
            copie.flipX = (i % 2 == 1);   // une copie sur deux en miroir
        }

        largeurUneImage = largeur;
        bordGauche = Gauche;
        bordDroit = Droite;
    }
}