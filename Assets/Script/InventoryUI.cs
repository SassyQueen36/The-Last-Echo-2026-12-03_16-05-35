using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
public class InventoryUI : MonoBehaviour
{
    public InventorySystem inventory;
    public GameObject inventoryPanel;
    public Transform slotContainer;
    public GameObject prefabSlotUI;
    public GameObject buttonItem;
    public GameObject buttonKey;
    public Text textInventorySelected;
    public static bool OpenInventory = false;

    //Variabile per sapere quale scheda è attiva
    private bool showKeys;
    private int selectedSlotItem = -1;
    private int selectedSlotKey = -1;

    // Helper: restituisce automaticamente la lista giusta
    private List<InventorySlot> CurrentList => showKeys ? inventory.keySlots : inventory.slots;
    
    private void Start()
    {
        inventoryPanel.SetActive(false);
        OpenInventory = false;

        inventory.OnInventoryChanged += UpdateUI;
        
        //Imposto che mostra gli item alla prima esecuzione
        OnButtonItemClicked();
        UpdateUI();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            AlternaInventory();
        }
    }

    public void AlternaInventory()
    {
        OpenInventory = !OpenInventory;
        inventoryPanel.SetActive(OpenInventory);
    }

    public void ShowItem()
    {
        showKeys = false;
        UpdateUI();
    }

    public void ShowKeys()
    {
        showKeys = true;
        UpdateUI();
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.OnInventoryChanged -= UpdateUI;
    }

    public void SelectSlot(int index)
    {
        List<InventorySlot> lista = CurrentList;

        if (index >= lista.Count || lista[index].item == null)
        {
            if (!showKeys)
            {
                selectedSlotItem = -1;
            }
            else
            {
                selectedSlotKey = -1;
            }
            UpdateUI();
            return;
 
        }

        if (!showKeys)
        {
            if (index == selectedSlotItem)
            {
                selectedSlotItem = -1;
                Debug.Log("Hai deselezionato: " + lista[index].item.nomeOggetto);
                UpdateUI();
                return;
            }
            selectedSlotItem = index;

        }
        else
        {
            if (index == selectedSlotKey)
            {
                selectedSlotKey = -1;
                Debug.Log("Hai deselezionato: " + lista[index].item.nomeOggetto);
                UpdateUI();
                return;
            }
            selectedSlotKey = index;

        }

        Debug.Log("Hai selezionato: " + lista[index].item.nomeOggetto);
        UpdateUI();
    }

    public void UpdateUI()
    {
        foreach (Transform figlio in slotContainer)
            Destroy(figlio.gameObject);

        List<InventorySlot> list = CurrentList;

        // Per gli oggetti normali mostriamo tutti i maxSlots (anche vuoti).
        // Per le chiavi mostriamo solo quelle possedute.
        int numberSlotDraw = showKeys ? list.Count : inventory.maxSlots;

        for (int i = 0; i < numberSlotDraw; i++)
        {
            GameObject newSlot = Instantiate(prefabSlotUI, slotContainer);

            Image icon = newSlot.GetComponent<Image>();
            TextMeshProUGUI textQta = newSlot.transform.Find("Quantita").GetComponent<TextMeshProUGUI>();

            Button button = newSlot.GetComponentInChildren<Button>();            
            if (button != null)
            {
                int localIndex = i;
                button.onClick.AddListener(() => SelectSlot(localIndex));
            }

            if (i < list.Count && list[i].item != null)
            {
                InventorySlot slot = list[i];

                icon.sprite = slot.item.icona;
                icon.enabled = true;
                if (!showKeys)
                {
                    icon.color = (i == selectedSlotItem) ? Color.red : Color.white;

                }
                else
                {
                    icon.color = (i == selectedSlotKey) ? Color.red : Color.white;

                }
                
                // nasconde la quantità se è una chiave (o se è solo 1)
                textQta.text = showKeys ? "" : slot.quantita.ToString();

                if (button != null)
                    button.interactable = true;
            }
            else
            {
                // Nascone il bottone se non c'è un oggetto
                icon.sprite = null;
                icon.color = new Color(1f, 1f, 1f, 0f);
                icon.enabled = false;
                icon.raycastTarget = false;
                textQta.text = "";
                textQta.raycastTarget = false;

                if (button != null)
                {
                    button.interactable = false;
                    button.enabled = false;
                }

                Transform bottonChild = newSlot.transform.Find("Button (Legacy)");
                if (bottonChild != null)
                    bottonChild.gameObject.SetActive(false);
            }
        }
    }
    public void OnButtonItemClicked()
    {
        buttonItem.SetActive(false);
        buttonKey.SetActive(true);
        textInventorySelected.text = "Oggetti";
        ShowItem();
    }

    public void OnButtonKeyClicked()
    {
        buttonItem.SetActive(true);
        buttonKey.SetActive(false);
        textInventorySelected.text = "Chiavi";
        ShowKeys();
    }
}
