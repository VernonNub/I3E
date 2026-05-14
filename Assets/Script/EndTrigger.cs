using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

public class EndTrigger : MonoBehaviour
{
    private PlayerItemCollection playerItemCollection;
    public RectTransform endMessage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "PlayerCapsule")
        {
            playerItemCollection = other.GetComponent<PlayerItemCollection>();
            if(playerItemCollection.points == playerItemCollection.maxPoints)
            {
                playerItemCollection.atEnd = true;
                playerItemCollection.endGUI.gameObject.SetActive(false);
                endMessage.gameObject.SetActive(true);
            }
        }
    }
}
