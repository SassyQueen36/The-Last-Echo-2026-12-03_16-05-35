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
    public int maxSlots = 12;
    
    // Evento per aggiornare la UI solo quando cambia qualcosa
    public event Action OnInventoryChanged;

    public bool AggiungiOggetto(ItemData item, int quantita = 1)
    {
        // 1. Se è impilabile, cerca uno slot che ha già l'oggetto
        if (item.impilabile)
        {
            foreach (InventorySlot slot in slots)
            {
                if (slot.item == item && slot.quantita < item.maxStack)
                {
                    slot.quantita += quantita;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        // 2. Altrimenti, aggiungi un nuovo slot se c'è spazio
        if (slots.Count < maxSlots)
        {
            slots.Add(new InventorySlot(item, quantita));
            OnInventoryChanged?.Invoke();
            return true;
        }

        Debug.Log("Inventario pieno!");
        return false;
    }

    public void RimuoviOggetto(ItemData item, int quantita = 1)
    {
        InventorySlot slot = slots.Find(s => s.item == item);
        if (slot != null)
        {
            slot.quantita -= quantita;
            if (slot.quantita <= 0)
            {
                slots.Remove(slot);
            }
            OnInventoryChanged?.Invoke();
        }
    }
}