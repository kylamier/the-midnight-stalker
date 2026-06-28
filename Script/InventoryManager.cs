using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class KeycardSlot
{
    public Image iconImage;    // drag the slot's Image component here
    public Sprite iconSprite;  // the keycard icon to show when filled
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    private List<string> collectedKeycards = new List<string>();

    [Header("UI Slots")]
    public List<KeycardSlot> slots; // just 3 generic slots, no ID assigned

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        foreach (var slot in slots)
        {
            if (slot.iconImage != null)
                slot.iconImage.enabled = false;
        }
    }

    public void AddKeycard(string id)
    {
        if (collectedKeycards.Contains(id)) return;

        collectedKeycards.Add(id);
        FillNextSlot();
    }

    public bool HasKeycard(string id)
    {
        return collectedKeycards.Contains(id);
    }

    public int GetKeycardCount()
    {
        return collectedKeycards.Count;
    }

    private void FillNextSlot()
    {
        // Fill slots in order — next empty slot gets the icon
        int index = collectedKeycards.Count - 1;

        if (index < slots.Count && slots[index].iconImage != null)
        {
            slots[index].iconImage.sprite = slots[index].iconSprite;
            slots[index].iconImage.enabled = true;
        }
    }
}