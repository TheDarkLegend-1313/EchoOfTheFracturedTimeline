using UnityEngine;
using System.Collections.Generic;

public class echoActionScript : MonoBehaviour
{
    private List<PlayerSnapshot> _path;
    private int _currentIndex = 0;
    private bool _isPlaying = false;
    private Vector3 _positionOffset;
    public void PlayData(List<PlayerSnapshot> data) {
        _path = new List<PlayerSnapshot>(data); // Copy the list
        _positionOffset = transform.position - _path[0].position;
        _currentIndex = 0;
        _isPlaying = true;
    }

    void FixedUpdate() {
        if (!_isPlaying || _path == null)
        {
        return; // Don't do anything if we aren't playing or data is missing
        }
        if (_isPlaying && _currentIndex < _path.Count) {
            transform.position = _path[_currentIndex].position + _positionOffset;
            transform.rotation = _path[_currentIndex].rotation;
            _currentIndex++;
        }
        // } else if (_currentIndex >= _path.Count) {
            // Destroy(gameObject); // Or disable it/loop it
        // }
    }
}
