using UnityEngine;
using UnityEngine.Events;


public class CharacterEvents
    {
    // l'oggetto che ha preso danno ed il danno che effettivamente ha preso 
    public static UnityAction <GameObject,int> characterDamaged;
    // l'oggetto che ha preso vita e la vita  che effettivamente ha recuperato
    public static UnityAction<GameObject, int> characterHealed;
    public static UnityAction<GameObject, int> arrowsPickedUp;

}
