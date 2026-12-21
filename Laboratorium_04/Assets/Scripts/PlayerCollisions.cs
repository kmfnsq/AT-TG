using UnityEngine;
public class PlayerCollisions : MonoBehaviour
{
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;
    [SerializeField] private float doorOpenTime = 3f;
    private bool doorIsOpen;
    private float doorTimer;
    private GameObject currentDoor;
    void Update()
    {
        if (!doorIsOpen)
            return;
        doorTimer += Time.deltaTime;
        if (doorTimer > doorOpenTime)
            Door(currentDoor, false, doorShutSound);
    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("playerDoor") && !doorIsOpen)
        {
            currentDoor = hit.gameObject;
            Door(currentDoor, true, doorOpenSound);
        }
    }
    private void Door(GameObject door, bool open, AudioClip sound)
    {
        doorIsOpen = open;
        doorTimer = 0f;
        door.GetComponent<AudioSource>().PlayOneShot(sound);
        door.GetComponentInParent<Animator>().SetBool("DoorOpen", open);
    }
}