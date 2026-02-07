using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public Slider music;
    public Slider sfx;
    public Toggle option;

    void Start()
    {
        if (music != null) music.value = PlayerPrefs.GetFloat("Music", 1);
        if (sfx != null) sfx.value = PlayerPrefs.GetFloat("SFX", 1);
        if (option != null) option.isOn = PlayerPrefs.GetInt("Option", 1) == 1;
    }

    public void SaveMusic(float v)
    {
        PlayerPrefs.SetFloat("Music", v);
    }

    public void SaveSFX(float v)
    {
        PlayerPrefs.SetFloat("SFX", v);
    }

    public void SaveOption(bool v)
    {
        PlayerPrefs.SetInt("Option", v ? 1 : 0);
    }
}
