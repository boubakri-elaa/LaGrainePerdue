using UnityEngine;
using UnityEngine.SceneManagement;

// À mettre sur un objet vide "MenuPrincipal" dans la scène Menu.
// Lance le niveau 1 quand on clique sur "Jouer".
public class MenuPrincipal : MonoBehaviour
{
    [Header("Scène de jeu")]
    public string sceneJeu = "Maison";

    // Bouton "Jouer" (On Click)
    public void Jouer()
    {
        Progression.choix = "";
        SceneManager.LoadScene(sceneJeu);
    }
}