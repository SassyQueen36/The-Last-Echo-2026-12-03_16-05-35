using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int quantita;

    public InventorySlot(ItemData item, int quantita)
    {
        this.item = item;
        this.quantita = quantita;
    }
}

public class InventorySystem : MonoBehaviour
{
    public List<InventorySlot> slots = new List<InventorySlot>();
    public List<InventorySlot> keySlots = new List<InventorySlot>(); // Lista per le chiavi
    public int maxSlots = 12;

    public event Action OnInventoryChanged;

    public InventorySlot getItemSelected(int index) => (index >= 0 && index < slots.Count) ? slots[index] : null;
    public InventorySlot getKeySelected(int index) => (index >= 0 && index < keySlots.Count) ? keySlots[index] : null;

    public bool AddItem(ItemData item, int quantity = 1)
    {
        if (item == null || quantity <= 0) return false; 
        
        
        // Scegliamo su quale lista lavorare in base al tipo di oggetto
        List<InventorySlot> listaTarget = item.isKey ? keySlots : slots;
        int remain = quantity;
        // 1. Se è impilabile, cerca uno slot che ha già l'oggetto
        if (item.impilabile)
        {
            foreach (InventorySlot slot in listaTarget)
            {
                if (slot.item == item && slot.quantita < item.maxStack)
                {
                    int spaceFree = item.maxStack - slot.quantita;
                    int byAdding = Mathf.Min(spaceFree, remain);
                    slot.quantita += byAdding;
                    remain -= byAdding;

                    if (remain <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }

                }
            }
        }

        // 2. Aggiungi uno o più nuovi slot per la quantità rimasta
        while (remain > 0)
        {
            if (!item.isKey && listaTarget.Count >= maxSlots)
            {
                Debug.Log("Inventario pieno! Alcuni oggetti potrebbero non essere stati aggiunti.");
                OnInventoryChanged?.Invoke();
                return remain < quantity; // true se almeno una parte è stata aggiunta
            }

            int daMettere = item.impilabile ? Mathf.Min(item.maxStack, remain) : 1;
            listaTarget.Add(new InventorySlot(item, daMettere));
            remain -= daMettere;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public void RemoveObject(ItemData item, int quantita = 1)
    {
        if (item == null || quantita <= 0) return;

        List<InventorySlot> listaTarget = item.isKey ? keySlots : slots;
        int daRimuovere = quantita;
        bool modificato = false;

        // Scorriamo la lista al contrario così possiamo rimuovere gli slot vuoti in sicurezza
        for (int i = listaTarget.Count - 1; i >= 0 && daRimuovere > 0; i--)
        {
            if (listaTarget[i].item == item)
            {
                if (listaTarget[i].quantita > daRimuovere)
                {
                    listaTarget[i].quantita -= daRimuovere;
                    daRimuovere = 0;
                }
                else
                {
                    daRimuovere -= listaTarget[i].quantita;
                    listaTarget.RemoveAt(i);
                }
                modificato = true;
            }
        }

        if (modificato)
        {
            OnInventoryChanged?.Invoke();
        }
    }
}