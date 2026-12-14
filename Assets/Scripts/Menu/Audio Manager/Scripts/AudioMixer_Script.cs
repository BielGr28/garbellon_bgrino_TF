using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

//This Script controls the volume settings of our game;
public class AudioMixer_Script : MonoBehaviour
{
    //Reference to our Game Audio Mixer
    [SerializeField] AudioMixer gameAuMixer;

    //Reference to the sliders that control our Master, Music and Sound Effects volume;
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //We check if the player has already saved some data in any of our volume settings and aplay it.
        //Otherwise we set the values to its default setting;
        if (PlayerPrefs.HasKey("music") || PlayerPrefs.HasKey("sfx") || PlayerPrefs.HasKey("master"))
        {
            LoadVolume();
        }
        else
        {
            SetMasterVolume();
            SetMusicVolume();
            SetSFXVolume();
        }
    }
    //Sets the volume for our master mixer;
    public void SetMasterVolume()
    {
        float masterVolume = masterSlider.value;
        gameAuMixer.SetFloat("Master_Volume", Mathf.Log10(masterVolume) * 20);
        PlayerPrefs.SetFloat("master", masterVolume);
    }

    //Sets the volume for our music mixer;
    public void SetMusicVolume()
    {
        float musicVolume = musicSlider.value;
        gameAuMixer.SetFloat("Music_Volume", Mathf.Log10(musicVolume) * 20);
        PlayerPrefs.SetFloat("music", musicVolume);
    }

    //Sets the volume for our sound effects mixer;
    public void SetSFXVolume()
    {
        float sfxVolume = sfxSlider.value;
        gameAuMixer.SetFloat("SFX_Volume", Mathf.Log10(sfxVolume) * 20);
        PlayerPrefs.SetFloat("sfx", sfxVolume);
    }

    //Load the volume in case we had some values saved;
    public void LoadVolume()
    {
        masterSlider.value = PlayerPrefs.GetFloat("master");
        musicSlider.value = PlayerPrefs.GetFloat("music");
        sfxSlider.value = PlayerPrefs.GetFloat("sfx");

        SetMasterVolume();
        SetMusicVolume();
        SetSFXVolume();
    }
}
