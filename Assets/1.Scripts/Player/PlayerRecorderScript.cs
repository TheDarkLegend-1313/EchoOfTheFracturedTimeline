using UnityEngine;
using System.Collections.Generic;

public struct PlayerSnapshot {
    public Vector3 position;
    public Quaternion rotation;
}

public class PlayerRecorderScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("Recording Data")]

    public List<PlayerSnapshot> recordedActions = new List<PlayerSnapshot>();
    public bool isRecording = false;
    public GameObject echoPrefab;
    public bool echoSpawned = false;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        handleRecordPlayer();
        handleSpawnEcho();
    }

    void FixedUpdate()
    {
        if (isRecording) {
            RecordPlayerState();
        }
    }

    private void RecordPlayerState()
    {
        if (isRecording) {
            recordedActions.Add(new PlayerSnapshot {
                position = transform.position,
                rotation = transform.rotation
            });
        }
    }

    private void handleRecordPlayer()
    {
        if (Input.GetKeyDown(KeyCode.J)) {
            isRecording = !isRecording;
            if (isRecording) {
                recordedActions.Clear(); // Fresh start for a new recording
                Debug.Log("Recording Started");
            } else {
                Debug.Log("Recording Stopped");
            }
        }
    }


    private void handleSpawnEcho()
    {
        if (Input.GetKeyDown(KeyCode.K) && !isRecording && recordedActions.Count > 0) {
            SpawnEcho();
        }
    }

    private void StopRecording()
    {
        isRecording = false;
    }
    void SpawnEcho() 
    {
        if (echoSpawned) {
            Debug.Log("Echo already spawned, cannot spawn another.");
            return;
        }
        else
        {
            GameObject echo = Instantiate(echoPrefab, transform.position, transform.rotation);
            echo.GetComponent<echoActionScript>().PlayData(recordedActions);
            echo.SetActive(true);
            echoSpawned = true;
        }
        

    }
}
