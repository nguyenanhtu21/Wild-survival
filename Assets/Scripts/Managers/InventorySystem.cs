using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; set; }
    public GameObject inventoryUI;
    public bool isOpen = false;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (isOpen == false)
            {
                inventoryUI.SetActive(true);
                isOpen = true;
            }
            else
            {
                inventoryUI.SetActive(false);
                isOpen = false;
            }
        }

    }

    public void CloseInventory()
    {
        Debug.Log("CloseInventory was called");
        if (isOpen == true)
        {
            inventoryUI.SetActive(false);
            isOpen = false;
        }
    }
}
