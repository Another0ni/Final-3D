using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Security.Cryptography;
using UnityEngine;

// Add an enum to represent an item's rarity.
public enum _itemRarity { common, uncommon, rare };


public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.

    private Collider[] _colliders;
    private Rigidbody _rigidbody;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Transform _sphereTransform;
    [SerializeField] private GameObject _katamari;
    Collider _objectCollider;
    public _itemRarity currentRarity;

    // ------------------------------------------------------------------------
    private void Start()
    {
        _gameController = FindFirstObjectByType<GameController>();
        

    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect()
    {
        //UnityEngine.Debug.Log("Collect ", this);
        // Set the new parent and position of the Collectable.
        transform.parent = _katamari.transform;
        transform.localPosition = new Vector3(0,0,0);
        // Disable all of this object's colliders.

        GetComponent<Collider>().enabled = false;
  
        //_objectCollider.enabled = false;
        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        _rigidbody.isKinematic = true;

        // Tell the GameController that we collected this item.

    
        //_gameController.CollectItem(_itemRarity.common); common++
        _gameController.CollectItem(currentRarity);



    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop(Vector3 dropPosition)
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        //transform.SetParent(null);
        //  and give it a new position ABOVE the Katamari sphere.
        transform.localPosition = dropPosition;

        GetComponent<Collider>().enabled = true;

        // Enable all of this object's colliders.

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;

        // Add a force to the rigidbody to make it fly upwards.
        _rigidbody.AddForce(Vector3.up * 1f, ForceMode.Impulse);
        // Tell the UI that we removed this item.


        //_gameController.RemoveItem(_itemRarity.common); commmon--dropObject.GetComponent<_itemRarity>()
        _gameController.RemoveItem(currentRarity);


    }
}