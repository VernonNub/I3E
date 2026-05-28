using System.Data.Common;
using UnityEngine;

public class DoorAnimator : MonoBehaviour
{
    public Animator doorAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorAnimator = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AnimateDoor()
    {
        if (doorAnimator.GetBool("IsOpen") == false)
        {
            doorAnimator.SetTrigger("OpenDoor");
            doorAnimator.SetBool("IsOpen", true);
        }
        else
        {
            doorAnimator.SetTrigger("CloseDoor");
            doorAnimator.SetBool("IsOpen", false);
        }
    }
}
