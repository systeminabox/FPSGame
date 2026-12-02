using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class MusicTrigger : MonoBehaviour
{
    public MusicCue musicCue;
    private BoxCollider _collider;
    
    
    public void Awake()
    {
        _collider = GetComponent<BoxCollider>();
        _collider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!musicCue) return;
        if (other.CompareTag("Player"))
        {
            Debug.Log("Music Triggered");
            AudioManager.Instance.StartQueuedMusic(musicCue);
            Destroy(gameObject);
        }
    }
}
