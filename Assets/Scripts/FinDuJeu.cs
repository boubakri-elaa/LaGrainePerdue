using UnityEngine;
using UnityEngine.SceneManagement;

// À mettre sur un objet vide "FinDuJeu" dans la scène Marche.
// Affiche les boutons "Rejouer" et "Quitter" à la fin de l'histoire.
public class FinDuJeu : MonoBehaviour
{
    [Header("Boutons")]
    public GameObject boutonRejouer;
    public GameObject boutonQuitter;

    [Header("Scène de départ")]
    public string sceneDepart = "Maison";

    void Start()
    {
        if (boutonRejouer != null) boutonRejouer.SetActive(false);
        if (boutonQuitter != null) boutonQuitter.SetActive(false);
    }

    // Appelé par la Plante à la fin de l'histoire
    public void AfficherFin()
    {
        if (boutonRejouer != null) boutonRejouer.SetActive(true);
        if (boutonQuitter != null) boutonQuitter.SetActive(true);
    }

    // Bouton "Rejouer" (On Click)
    public void Rejouer()
    {
        Progression.choix = "";
        SceneManager.LoadScene(sceneDepart);
    }

    // Bouton "Quitter" (On Click)
    public void Quitter()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}