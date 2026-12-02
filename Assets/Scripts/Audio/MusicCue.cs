using UnityEngine;


[CreateAssetMenu(fileName = "New Music Cue", menuName = "Audio/Music Cue")]
public class MusicCue : ScriptableObject
{
    public AudioClip introClip;
    public AudioClip loopClip;
    public AudioClip outroClip;
}
