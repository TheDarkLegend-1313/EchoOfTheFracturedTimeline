using UnityEngine;

public class Door : MonoBehaviour
{
    public float openHeight = 2f;
    public float speed = 2f;

    private Vector3 closedPos;
    private Vector3 openPos;
    private bool isOpen;

    void Start()
    {
        closedPos = transform.position;
        openPos = closedPos + Vector3.up * openHeight;
    }

    void Update()
    {
        Vector3 target = isOpen ? openPos : closedPos;
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * speed);
    }

    public void OpenDoor()
    {
        isOpen = true;
        GetComponent<Collider2D>().enabled = false;
    }

    public void CloseDoor()
    {
        isOpen = false;
        GetComponent<Collider2D>().enabled = true;
    }
}
