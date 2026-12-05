using System.Collections;
using UnityEngine;

public class Graine : MonoBehaviour
{
    public float vitesseRotation = 120f;
    public float dureeBrillage = 0.8f;
    public AudioClip sonApparition;   // son quand la graine apparaît

    Animator anim;
    AudioSource audioSrc;
    Collider2D maZone;
    PlayerMovement joueur;
    Collider2D zoneJoueur;
    bool ramassee = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        audioSrc = GetComponent<AudioSource>();
        maZone = GetComponent<Collider2D>();
        joueur = FindFirstObjectByType<PlayerMovement>();
        zoneJoueur = joueur.GetComponent<Collider2D>();

        audioSrc.PlayOneShot(sonApparition);   // le son joue à l'apparition
    }

    void Update()
    {
        transform.Rotate(0, 0, vitesseRotation * Time.deltaTime);

        if (ramassee) return;

        // Vérifie à chaque image si le jardinier touche la graine
        if (maZone.bounds.Intersects(zoneJoueur.bounds))
        {
            ramassee = true;
            StartCoroutine(Sequence());
        }
    }

    IEnumerator Sequence()
    {
        anim.SetTrigger("ramassee");        // brillage
        yield return new WaitForSeconds(dureeBrillage);

        gameObject.SetActive(false);        // la graine disparaît
        joueur.Celebrer();                  // joie puis « Bravo ! »
    }
}