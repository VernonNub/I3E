using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;
using System.Threading;
using Unity.Mathematics;
using JetBrains.Annotations;

public class PlayerItemCollection : MonoBehaviour
{
    public float points = 0;
    public int maxPoints = 5;
    public TMP_Text pointsUI;
    public RectTransform endGUI;

    public bool atEnd = false;
    public bool canCollect = false;
    public GameObject itemToCollect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandlePoints();
    }

    void OnInteraction()
    {
        if(itemToCollect != null && itemToCollect.name != "Door")
        {
            Debug.Log("Collected");
            points += itemToCollect.transform.Find("Item").GetComponent<ItemManager>().points;
            itemToCollect.GetComponent<ItemTrigger>().PlayCollectAudio();
            GameObject.Destroy(itemToCollect.transform.Find("Item").gameObject);
        }
        else if (itemToCollect != null && itemToCollect.name == "Door")
        {
            itemToCollect.GetComponent<DoorAnimator>().AnimateDoor();
        }
    }

    public void HandlePoints()
    {
        pointsUI.SetText(math.floor(points) + "/" + maxPoints);
        if(points == maxPoints && !atEnd)
        {
            endGUI.gameObject.SetActive(true);
        }
    }
}
