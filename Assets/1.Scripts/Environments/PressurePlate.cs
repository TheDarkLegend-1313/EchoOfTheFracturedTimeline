using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public Door targetDoor;
    public GameObject exit;

    private int objectsOnPlate = 0;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        exit.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Echo"))
        {
            objectsOnPlate++;
            sr.color = new Color(0.6f, 0.8f, 0.6f); // pressed look
            targetDoor.OpenDoor();
            exit.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Echo"))
        {
            objectsOnPlate--;

            if (objectsOnPlate <= 0)
            {
                sr.color = Color.white;
                targetDoor.CloseDoor();
                exit.SetActive(false);
            }
        }
    }
}
