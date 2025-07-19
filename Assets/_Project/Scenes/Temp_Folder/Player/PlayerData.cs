using System;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static Action<float> OnMouseSensitivityAmount;

        public static float MouseSensitivity => _mouseSensitivity;
        public static float Brightness => _brightness;
        public static float OurVolume => _ourVolume;
        public static float EnvVolume => _envVolume;
        public static float SFXVolume => _sfxVolume;
        public static float MusicVolume => _musicVolume;
        public static float MembotsVolume => _membotsVolume;
        public static int MaxRoundAlive => _maxRoundAlive;
        

        private static float _mouseSensitivity = 0.75f;
        private static float _brightness = 0f;

        private static float _ourVolume = 0.5f; 
        private static float _envVolume = 0.5f; 
        private static float _sfxVolume = 0.5f; 
        private static float _musicVolume = 0.5f; 
        private static float _membotsVolume = 0.5f;
        private static int _maxRoundAlive = 0;
        

        public static void ChangeMouseSensitivity(float newMouseSense)
        {
            _mouseSensitivity = newMouseSense;
            PlayerPrefs.SetFloat("MouseSensitivity", _mouseSensitivity);
            PlayerPrefs.Save();
        }

        public static void ChangeBrightness(float newBrightness)
        {
            _brightness = newBrightness;
            PlayerPrefs.SetFloat("Brightness", _brightness);
            PlayerPrefs.Save();
        }
        

        public static void ChangeEnvVolume(float newEnvVolume)
        {
            _envVolume = newEnvVolume;
            PlayerPrefs.SetFloat("EnvVolume", _envVolume);
            PlayerPrefs.Save();
        }
        public static void ChangeOurVolume(float newOurVolume)
        {
            _ourVolume = newOurVolume;
            PlayerPrefs.SetFloat("OurVolume", _ourVolume);
            PlayerPrefs.Save();
        }
        public static void ChangeSfxVolume(float newSfxVolume)
        {
            _sfxVolume = newSfxVolume;
            PlayerPrefs.SetFloat("SFXVolume", _sfxVolume);
            PlayerPrefs.Save();
        }
        public static void ChangeMusicVolume(float newMusicVolume)
        {
            _musicVolume = newMusicVolume;
            PlayerPrefs.SetFloat("MusicVolume", _musicVolume);
            PlayerPrefs.Save();
        }
        public static void ChangeMembotsVolume(float newMembotsVolume)
        {
            _membotsVolume = newMembotsVolume;
            PlayerPrefs.SetFloat("MembotsVolume", _membotsVolume);
            PlayerPrefs.Save();
        }

        public static void ChangeMaxRoundAlive(int newMaxRoundAlive)
        {
            _maxRoundAlive = newMaxRoundAlive;
            PlayerPrefs.SetInt("MaxRoundAlive", _maxRoundAlive);
            PlayerPrefs.Save();
            //YG2.SetLeaderboard("topPlayers", _maxRoundAlive);
        }

        public static void SaveData()
        {
            PlayerPrefs.SetFloat("MouseSensitivity", _mouseSensitivity);
            PlayerPrefs.SetFloat("Brightness", _brightness);
            PlayerPrefs.SetFloat("OurVolume", _ourVolume);
            PlayerPrefs.SetFloat("EnvVolume", _envVolume);
            PlayerPrefs.SetFloat("SFXVolume", _sfxVolume);
            PlayerPrefs.SetFloat("MusicVolume", _musicVolume);
            PlayerPrefs.SetFloat("MembotsVolume", _membotsVolume);
            PlayerPrefs.SetInt("MaxRoundAlive", _maxRoundAlive);
            PlayerPrefs.Save();
        }

        public static void LoadData()
        {
            _mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 0.75f);
            _brightness = PlayerPrefs.GetFloat("Brightness", 0f);
            _ourVolume = PlayerPrefs.GetFloat("OurVolume", 0.5f);
            _envVolume = PlayerPrefs.GetFloat("EnvVolume", 0.5f);
            _sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
            _musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            _membotsVolume = PlayerPrefs.GetFloat("MembotsVolume", 0.5f);
            _maxRoundAlive = PlayerPrefs.GetInt("MaxRoundAlive", 0);
        }
}
