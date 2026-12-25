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

    public bool AggiungiOggetto(ItemData item, int quantita = 1)
    {
        // Scegliamo su quale lista lavorare in base al tipo di oggetto
        List<InventorySlot> listaTarget = item.isKey ? keySlots : slots;

        // 1. Se è impilabile, cerca uno slot che ha già l'oggetto
        if (item.impilabile)
        {
            foreach (InventorySlot slot in listaTarget)
            {
                if (slot.item == item && slot.quantita < item.maxStack)
                {
                    slot.quantita += quantita;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        // 2. Aggiungi un nuovo slot: per le chiavi non mettiamo limite di spazio
        if (item.isKey || listaTarget.Count < maxSlots)
        {
            listaTarget.Add(new InventorySlot(item, quantita));
            OnInventoryChanged?.Invoke();
            return true;
        }

        Debug.Log("Inventario pieno!");
        return false;
    }

    public void RimuoviOggetto(ItemData item, int quantita = 1)
    {
        List<InventorySlot> listaTarget = item.isKey ? keySlots : slots;
        InventorySlot slot = listaTarget.Find(s => s.item == item);
        
        if (slot != null)
        {
            slot.quantita -= quantita;
            if (slot.quantita <= 0)
            {
                listaTarget.Remove(slot);
            }
            OnInventoryChanged?.Invoke();
        }
    }
}