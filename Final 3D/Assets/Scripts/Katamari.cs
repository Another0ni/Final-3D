using System;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.IO.Pipes;
using UnityEngine;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 2.0f;
    [SerializeField] private Collider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;


    List<Collectable> _katamariCollection;
    [SerializeField] private Collectable _collectable;
    [SerializeField] private NPC _npc;
    [SerializeField] private GameController _gameController;
   
    //rivate Collectable _collectables;
    // Add a member variable to represent a LIST of all of the Collectable 
    //      objects we've collected named _katamariCollection.
    // Then, uncomment the code in SetSpherePosition().


    private void Start()
    {

        _katamariCollection = new List<Collectable>();
    }
    // ------------------------------------------------------------------------
    // There's probably a member variable you need to declare in a built-in
    //      Unity method that runs once, before Update starts...


    // ------------------------------------------------------------------------
    private void OnTriggerEnter(Collider otherCollider)
    {
        UnityEngine.Debug.Log("Collect ", this);
        // Find the Collectable Component on the object we collided with.
        Collectable _foundCollectable = otherCollider.gameObject.GetComponent<Collectable>();

        // Modify this if statement to ALSO check and make sure the Collectable
        //      actually exists, since we might collide with other kinds of objects too.

        if (otherCollider.bounds.extents.magnitude <= _katamariCollider.bounds.extents.magnitude && _foundCollectable != null)
        {
            
            // Grow the SPHERE OBJECT, which should be a CHILD of the Katamari object,
            //      by _radiusGrowAmount.
            _sphereTransform.localScale *= _radiusGrowAmount;

            // AFTER growing the sphere, call SetSpherePosition() to update the sphere's position.
            SetSpherePosition();
            // Add the new Collectable to our list of hit objects.
            
            _katamariCollection.Add(_foundCollectable); //adds all collided objects permanently

            // Tell the Collectable that we want to collect it.
            //
            _collectable.Collect();

            // If the object has an NPC Component, let it know about being collected
            //      by calling PickUp on the NPC.

            //wip
            /*
            if(otherCollider.gameObject.GetComponent<NPC>()!=null)
            {
                _npc.PickUp();
            }
            */

            _equipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter (Collision collision)
    {
        // Modify this if statement to ALSO check if we have any entries in our
        //  katamari collection.
        if (collision.gameObject.tag.Equals("Obstacle") && _katamariCollider !=null) //&& _katamariCollection[0] != null
        {
            // SHRINK the katamari SPHERE by _radiusGrowAmount.
            if(_sphereTransform.localScale.x > 1.0f)
            {
                _sphereTransform.localScale /= _radiusGrowAmount;
            }
           
            // AFTER changing its size, call SetSpherePosition() to fix its position.
            SetSpherePosition();

            // Grab a RANDOM member of our katamari collection.
            int randomInt = UnityEngine.Random.Range(0, _katamariCollection.Count + 1);


            // Generate a position to drop it at- preferably by launching it far above the katamari sphere.
            // Then, DROP that Collectable.

            //wip
            Vector3 dropPosition = _sphereTransform.position;
            _collectable.Drop(dropPosition);
            _katamariCollection.Remove(_katamariCollection[randomInt]);
            // Finally, remove the entry from the _katamariCollection.

            _unequipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    // Uncomment this method by removing the /* and */ AFTER you've added the
    //      _katamariCollection member variable.
    // You don't need to code anything else in this method :)
    // This method sets up the sphere to be in the corret position in front
    //      of the player, and ensures all of the objects inside the katamari
    //      remain in its center.
    
    private void SetSpherePosition ()
    {
        // place the sphere in front of the player
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/1.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        // move all of the katamari objects to the new katamari center
        foreach(Collectable collectable in _katamariCollection)
        {
            if(collectable != null)
            {
                collectable.transform.position = _sphereTransform.position;   
            }
            else
            {
                Debug.LogError("null item in katamari collectables list");
            }
        }
    }
    
}
