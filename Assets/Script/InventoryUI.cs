using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public InventorySystem inventario;
    public GameObject pannelloInventario;
    public Transform contenitoreSlot;
    public GameObject prefabSlotUI;

    public static bool inventarioAperto = false;

    // 1. Ricorda l'indice dello slot selezionato (-1 = nessuno)
    private int slotSelezionato = -1;

    private void Start()
    {
        pannelloInventario.SetActive(false);
        inventarioAperto = false;

        inventario.OnInventoryChanged += AggiornaUI;
        AggiornaUI();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            AlternaInventario();
        }
    }

    public void AlternaInventario()
    {
        inventarioAperto = !inventarioAperto;
        pannelloInventario.SetActive(inventarioAperto);
    }

    private void OnDestroy()
    {
        if (inventario != null)
            inventario.OnInventoryChanged -= AggiornaUI;
    }

    // 2. Metodo chiamato quando clicchi uno slot
    public void SelezionaSlot(int indice)
    {
        // Se clicchi uno slot vuoto, deseleziona
        if (indice >= inventario.slots.Count || inventario.slots[indice].item == null)
        {
            slotSelezionato = -1;
            AggiornaUI();
            return;
        }

        slotSelezionato = indice;
        Debug.Log("Hai selezionato: " + inventario.slots[indice].item.nomeOggetto);

        // Ridisegna la UI per evidenziare lo slot scelto
        AggiornaUI();
    }

    public void AggiornaUI()
    {
        foreach (Transform figlio in contenitoreSlot)
            Destroy(figlio.gameObject);

        for (int i = 0; i < inventario.maxSlots; i++)
        {
            GameObject nuovoSlot = Instantiate(prefabSlotUI, contenitoreSlot);

            Image icona = nuovoSlot.GetComponent<Image>();
            TextMeshProUGUI testoQta = nuovoSlot.transform.Find("Quantita").GetComponent<TextMeshProUGUI>();

            // 3. Collega il clic del Button (salva i in una variabile locale!)
            Button bottone = nuovoSlot.GetComponentInChildren<Button>();            
            if (bottone != null)
            {
                // ...
            }
            else
            {
                Debug.LogWarning("ATTENZIONE: manca il componente Button su " + nuovoSlot.name);
            }
            if (bottone != null)
            {
                int indiceLocale = i;
                bottone.onClick.AddListener(() => SelezionaSlot(indiceLocale));
            }

            if (i < inventario.slots.Count && inventario.slots[i].item != null)
            {
                InventorySlot slot = inventario.slots[i];

                icona.sprite = slot.item.icona;
                icona.enabled = true;
                icona.color = (i == slotSelezionato) ? Color.yellow : Color.white;
                testoQta.text = slot.quantita.ToString();

                // Lo slot è pieno: può essere cliccato e selezionato
                if (bottone != null)
                    bottone.interactable = true;
            }
            else
            {
                icona.sprite = null;
                icona.color = new Color(1f, 1f, 1f, 0f);
                icona.enabled = false;
                icona.raycastTarget = false;
                testoQta.text = "";
                testoQta.raycastTarget = false;

                if (bottone != null)
                {
                    bottone.interactable = false;
                    bottone.enabled = false;
                }

                // Nel caso sia rimasto un Button figlio nel prefab, lo spegne
                Transform figlioBottone = nuovoSlot.transform.Find("Button (Legacy)");
                if (figlioBottone != null)
                    figlioBottone.gameObject.SetActive(false);
            }
        }
    }
}