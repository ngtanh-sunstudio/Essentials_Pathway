using UnityEngine;


public class DoorOpener : MonoBehaviour
{
   public Animator doorAnimator;

   void Start()
   {
       
   }


   private void OnTriggerEnter(Collider other)
   {
       // Check if the object entering the trigger is the player (or another specified object)
       if (other.CompareTag("Player")) // Make sure the player GameObject has the tag "Player"
       {
           if (doorAnimator != null)
           {
               // Trigger the Door_Open animation
               doorAnimator.SetBool("Door_Open", true);
           }
       }
   }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (doorAnimator != null)
            {
                doorAnimator.SetBool("Door_Open", false);
            }
        }
    }
}