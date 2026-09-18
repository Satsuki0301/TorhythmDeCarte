using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private MetronomeSound metronomeSound;

    private void Start()
    {
        metronomeSound.StartMetronome();
    }
}
