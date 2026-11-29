using UnityEngine;

public interface IInteractable
{



    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    void Interact(GameObject player);
    string GetInteractMessage();
}
