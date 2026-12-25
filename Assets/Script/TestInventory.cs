using UnityEngine;

public class TestInventory : MonoBehaviour
{
    public InventorySystem inventario;
    public ItemData oggettoTest1;
    public ItemData oggettoTest2;
    public ItemData oggettoTest3;
    public ItemData oggettoTest4;
    public ItemData oggettoTest5;

    void Start()
    {
        if (inventario == null)
            inventario = GetComponent<InventorySystem>();

        // Aggiunge gli oggetti di prova appena premi Play
        if (oggettoTest1 != null)
            inventario.AggiungiOggetto(oggettoTest1, 3); // Ne aggiunge 3 (vedrai il numero "3")

        if (oggettoTest2 != null)
            inventario.AggiungiOggetto(oggettoTest2, 5); // Ne aggiunge 1 (senza numero)
        if (oggettoTest3 != null)
            inventario.AggiungiOggetto(oggettoTest3, 5); // Ne aggiunge 1 (senza numero)
        if (oggettoTest4 != null)
            inventario.AggiungiOggetto(oggettoTest4, 1); // Ne aggiunge 1 (senza numero)
        if (oggettoTest5 != null)
            inventario.AggiungiOggetto(oggettoTest5, 76); // Ne aggiunge 1 (senza numero)
    }
}