using UnityEngine;

public class DoorManager : MonoBehaviour
{
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;
    [SerializeField] private float doorOpenTime = 3f;

    private AudioSource audioSource;
    private Animator animator;
    private bool doorIsOpen;
    private bool playerInside;
    private float doorTimer;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        animator = GetComponentInParent<Animator>();
    }

    void Update()
    {
        if (!doorIsOpen || playerInside)
            return;

        doorTimer += Time.deltaTime;
        if (doorTimer > doorOpenTime)
            Door(false, doorShutSound);
    }

    public void PlayerEntered()
    {
        playerInside = true;
        doorTimer = 0f;

        if (!doorIsOpen)
            Door(true, doorOpenSound);
    }

    public void PlayerExited()
    {
        playerInside = false;
        doorTimer = 0f;
    }

    public void DoorCheck()
    {
        doorTimer = 0f;
        if (!doorIsOpen)
            Door(true, doorOpenSound);
    }

    private void Door(bool open, AudioClip sound)
    {
        doorIsOpen = open;
        doorTimer = 0f;
        audioSource.PlayOneShot(sound);
        animator.SetBool("DoorOpen", open);
    }
}