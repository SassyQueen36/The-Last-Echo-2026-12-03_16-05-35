using UnityEngine;

[CreateAssetMenu(fileName = "NuovoOggetto", menuName = "Inventario/Oggetto")]
public class ItemData : ScriptableObject
{
    public string id;
    public string nomeOggetto;
    public Sprite icona;
    public bool impilabile = true;
    public bool isKey = false;
    public int maxStack = 99;
}