using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorLockedSound;
    [SerializeField] private float lockedSoundCooldown = 1f;
    private int hitCount;
    private float timer;
    private float nextLockedSoundTime;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        hitCount++;
        Debug.Log($"[{Time.frameCount}] Hit: {hit.gameObject.name}");

        if (!hit.gameObject.CompareTag("playerDoor")) return;

        Animator animator = hit.gameObject.GetComponentInParent<Animator>();
        if (animator == null) return;

        if (!animator.GetBool("DoorOpen"))
            OpenDoor(hit.gameObject, animator);
        else
            PlayLockedSound(hit.gameObject);
    }

    private void OpenDoor(GameObject door, Animator animator)
    {
        door.GetComponent<AudioSource>().PlayOneShot(doorOpenSound);
        animator.SetBool("DoorOpen", true);
    }

    private void PlayLockedSound(GameObject door)
    {
        if (Time.time < nextLockedSoundTime) return;

        nextLockedSoundTime = Time.time + lockedSoundCooldown;
        door.GetComponent<AudioSource>().PlayOneShot(doorLockedSound);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            Debug.Log($"OnControllerColliderHit: {hitCount} wywołań/s");
            hitCount = 0;
            timer = 0f;
        }
    }
}