using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct SoundData
{
    [SerializeField] private AudioClip _audio;
    [SerializeField] private string _name;

    [Range(0f, 1f)]
    [SerializeField] private float _volume;

    public AudioClip Audio => _audio;
    public string Name => _name;
    public float Volume => _volume;
}

public class AudioController : MonoBehaviour
{
    public static AudioController Instance { get; private set; }

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private SoundData[] _soundData;

    private Dictionary<string, SoundData> _sounds;
    private Coroutine _coroutine;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitSounds();
    }

    private void InitSounds()
    {
        _sounds = new Dictionary<string, SoundData>();

        foreach (var sound in _soundData)
        {
            if(sound.Audio != null)
            {
                _sounds.Add(sound.Name, sound);
            }
        }
    }

    public void PlaySound(string soundName)
    {
        _audioSource.pitch = 1;

        if(_sounds.TryGetValue(soundName, out SoundData data))
        {
            _audioSource.PlayOneShot(data.Audio, data.Volume);
        }
    }

    public void RandomPitch(float secondValue, float firstValue)
    {
        float randomValue = Random.Range(secondValue, firstValue);

        _audioSource.pitch = Mathf.Clamp(randomValue, 0.1f, 3f);
    }
}
