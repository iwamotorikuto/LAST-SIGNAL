using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemPickUp : MonoBehaviour
{
    [SerializeField] private ItemData data;
    [SerializeField] private int amount = 1;

    private bool pickedUp = false;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 多重取得防止
        if (pickedUp)
            return;

        Debug.Log("接触 : " + other.name);

        PlayerInventory inv =
            other.GetComponent<PlayerInventory>();

        if (inv == null)
            inv = other.GetComponentInParent<PlayerInventory>();

        if (inv == null)
        {
            Debug.Log("PlayerInventory が見つからない");
            return;
        }
        int added = inv.Add(data, amount);

        if (added <= 0)
            return;

        amount -= added;

        Debug.Log("残量 = " + amount);

        if (amount <= 0)
        {
            Debug.Log("アイテム削除");

            Destroy(gameObject);
        }
      
        // 取得成功
        if (amount <= 0)
        {
            pickedUp = true;

            Collider col = GetComponent<Collider>();
            if (col != null)
                col.enabled = false;

            Renderer[] renderers =
                GetComponentsInChildren<Renderer>();

            foreach (Renderer r in renderers)
            {
                r.enabled = false;
            }

            Destroy(gameObject);
        }
    }
}