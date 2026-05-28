using UnityEngine;

public class ItemTrigger : MonoBehaviour
{
    private AudioSource itemCollectedSFX;
    private PlayerItemCollection playerItemCollection;

    void Start()
    {
        itemCollectedSFX = gameObject.GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "PlayerCapsule")
        {
            playerItemCollection = other.GetComponent<PlayerItemCollection>();

            playerItemCollection.canCollect = true;
            playerItemCollection.itemToCollect = this.gameObject;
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

    public void PlayCollectAudio()
    {
        Debug.Log("yo");
        if(itemCollectedSFX != null)
        {
            Debug.Log("playing");
            itemCollectedSFX.Play();
            Destroy(gameObject, itemCollectedSFX.clip.length);
        }
        else
        {
            Debug.Log("No audio detected");
        }
    }
}
