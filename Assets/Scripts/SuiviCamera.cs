using UnityEngine;

// À mettre sur la Main Camera.
// La caméra suit le jardinier vers la droite, sans sortir du décor.
public class SuiviCamera : MonoBehaviour
{
    public Transform cible;            // le Jardinier
    public FondLong fond;              // l'objet "Fond" (pour connaître les bords du décor)
    public float lissage = 5f;         // plus grand = la caméra suit plus vite
    public float decalageX = 1f;       // la caméra regarde un peu devant le jardinier

    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (cible == null || fond == null) return;

        float demiLargeur = cam.orthographicSize * cam.aspect;
        float voulu = cible.position.x + decalageX;
        float x = Mathf.Lerp(transform.position.x, voulu, lissage * Time.deltaTime);

        // la caméra s'arrête aux bords du décor
        x = Mathf.Clamp(x, fond.Gauche + demiLargeur, fond.Droite - demiLargeur);

        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}