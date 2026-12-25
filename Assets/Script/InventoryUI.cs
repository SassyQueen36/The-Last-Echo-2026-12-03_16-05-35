using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
public class InventoryUI : MonoBehaviour
{
    public InventorySystem inventario;
    public GameObject pannelloInventario;
    public Transform contenitoreSlot;
    public GameObject prefabSlotUI;
    public GameObject buttonItem;
    public GameObject buttonKey;
    public static bool inventarioAperto = false;

    // 1. Variabile per sapere quale scheda è attiva
    private bool mostraChiavi;
    private int slotSelezionato = -1;

    // Helper: restituisce automaticamente la lista giusta
    private List<InventorySlot> ListaCorrente => mostraChiavi ? inventario.keySlots : inventario.slots;
    
    private void Start()
    {
        pannelloInventario.SetActive(false);
        inventarioAperto = false;

        inventario.OnInventoryChanged += AggiornaUI;
        
        //Imposto che mostra gli item alla prima esecuzione
        buttonItem.SetActive(false);
        buttonKey.SetActive(true);
        mostraChiavi = false;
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

    // 2. Collega questi due metodi ai pulsanti "Oggetti" e "Chiavi" nella UI
    public void ShowItem()
    {
        mostraChiavi = false;
        slotSelezionato = -1; // Resetta la selezione
        AggiornaUI();
    }

    public void ShowKeys()
    {
        mostraChiavi = true;
        slotSelezionato = -1; // Resetta la selezione
        AggiornaUI();
    }

    private void OnDestroy()
    {
        if (inventario != null)
            inventario.OnInventoryChanged -= AggiornaUI;
    }

    public void SelezionaSlot(int indice)
    {
        List<InventorySlot> lista = ListaCorrente;

        if (indice >= lista.Count || lista[indice].item == null)
        {
            slotSelezionato = -1;
            AggiornaUI();
            return;
        }

        if (indice == slotSelezionato)
        {
            slotSelezionato = -1;
            Debug.Log("Hai deselezionato: " + lista[indice].item.nomeOggetto);
            AggiornaUI();
            return;
        }
        
        slotSelezionato = indice;
        Debug.Log("Hai selezionato: " + lista[indice].item.nomeOggetto);
        AggiornaUI();
    }

    public void AggiornaUI()
    {
        foreach (Transform figlio in contenitoreSlot)
            Destroy(figlio.gameObject);

        List<InventorySlot> lista = ListaCorrente;

        // Per gli oggetti normali mostriamo tutti i maxSlots (anche vuoti).
        // Per le chiavi mostriamo solo quelle possedute.
        int numeroSlotDaDisegnare = mostraChiavi ? lista.Count : inventario.maxSlots;

        for (int i = 0; i < numeroSlotDaDisegnare; i++)
        {
            GameObject nuovoSlot = Instantiate(prefabSlotUI, contenitoreSlot);

            Image icona = nuovoSlot.GetComponent<Image>();
            TextMeshProUGUI testoQta = nuovoSlot.transform.Find("Quantita").GetComponent<TextMeshProUGUI>();

            Button bottone = nuovoSlot.GetComponentInChildren<Button>();            
            if (bottone != null)
            {
                int indiceLocale = i;
                bottone.onClick.AddListener(() => SelezionaSlot(indiceLocale));
            }

            if (i < lista.Count && lista[i].item != null)
            {
                InventorySlot slot = lista[i];

                icona.sprite = slot.item.icona;
                icona.enabled = true;
                icona.color = (i == slotSelezionato) ? Color.red : Color.white;
                
                // Piccolo extra: nasconde la quantità se è una chiave (o se è solo 1)
                testoQta.text = mostraChiavi ? "" : slot.quantita.ToString();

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

                Transform figlioBottone = nuovoSlot.transform.Find("Button (Legacy)");
                if (figlioBottone != null)
                    figlioBottone.gameObject.SetActive(false);
            }
        }
    }
    public void OnButtonItemClicked()
    {
        buttonItem.SetActive(false);
        buttonKey.SetActive(true);
        ShowItem();
    }

    public void OnButtonKeyClicked()
    {
        buttonItem.SetActive(true);
        buttonKey.SetActive(false);
        ShowKeys();
    }
}
