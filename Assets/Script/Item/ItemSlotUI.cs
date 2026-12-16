using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;

    [Header("UI")]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text countText;

    [Header("包帯データ")]
    [SerializeField] private ItemData bandageData;

    private void Awake()
    {
        if (inventory == null)
            inventory = FindObjectOfType<PlayerInventory>();
    }

    private void OnEnable()
    {
        Debug.Log("ItemSlotUI OnEnable");

        if (inventory != null)
            inventory.OnChanged += OnChanged;
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnChanged -= OnChanged;
    }

    private void Start()
    {
        Debug.Log("ItemSlotUI Start");
        Refresh();
    }

    private void OnChanged(ItemType type, int count)
    {
        if (type != ItemType.Bandage)
            return;

        Refresh();
    }

    private void Refresh()
    {
        int count = inventory.Count(ItemType.Bandage);

        if (count > 0)
        {
            icon.enabled = true;
            icon.sprite = bandageData.icon;
            countText.text = count.ToString();
        }
        else
        {
            icon.enabled = false;
            countText.text = "";
        }
    }
}