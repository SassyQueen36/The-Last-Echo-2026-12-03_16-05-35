using System;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{   // un riferimento alla camera e al nostro traget(player)
    public Camera cam;
    public Transform followTarget;

    // posizone iniziale dell'oggetto di gioco
    Vector2 startingPosition;
    // POszione iniziale Z dell'oggetto
    float startingZ;
    // è un attributo che vine calcolato su ongi frme
    Vector2 camMoveSinceStart => (Vector2)cam.transform.position - startingPosition;

    float zDistanceFromTarget => transform.position.z - followTarget.transform.position.z;
    float clippingPlane => cam.transform.position.z + (zDistanceFromTarget > 0 ? cam.farClipPlane : cam.nearClipPlane);
    // piu lontano è l'oggetto dal player, piu vecloe l'oggetto parallax si muoverà: Trascina il valore di z vicino al target per renderlo piu lento
    float parallaxFactor => Math.Abs(zDistanceFromTarget) / clippingPlane;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;// fa il casting da vector 3 a vector 3
        startingZ = transform.position.z;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 newPosition = startingPosition + camMoveSinceStart * parallaxFactor;

        // la posizione di x e y cambiano in base alla velocità del target, ma la z rimane
        transform.position = new Vector3(newPosition.x, newPosition.y, startingZ);
    }
}
