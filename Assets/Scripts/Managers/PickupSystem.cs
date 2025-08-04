using System;
using UnityEngine;

public class PickupSystem : MonoBehaviour
{
    public float pickupDistance = 3f;
    public KeyCode pickupKey = KeyCode.E;
    public LayerMask pickupLayer;

    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position,Camera.main.transform.forward );
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, pickupDistance, pickupLayer))
        {
            Item itemToPickup = hit.collider.GetComponent<Item>();
            if (Input.GetKeyDown(pickupKey))
            {
                if(itemToPickup!=null)
                AddItemToInventory(itemToPickup);
            }
        }
    }

    private void AddItemToInventory(Item itemToPickup)
    {
        
    }

}
