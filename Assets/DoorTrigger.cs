using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    private PlayerItemCollection playerItemCollection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "PlayerCapsule")
        {
            playerItemCollection = other.GetComponent<PlayerItemCollection>();

            playerItemCollection.canCollect = true;
            playerItemCollection.itemToCollect = this.gameObject.transform.parent.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.gameObject.name == "PlayerCapsule")
        {
            playerItemCollection = other.GetComponent<PlayerItemCollection>();

            playerItemCollection.canCollect = false;
            playerItemCollection.itemToCollect = null;
        }
    }
}
