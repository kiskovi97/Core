using System;

namespace Kiskovi.Core
{
    public class SettingsData : ICopyableData<SettingsData>
    {
        public float musicVolume = 1f;
        public float soundVolume = 1f;
        public bool isMultiPlayer = false;

        public SettingsData Copy()
        {
            return new SettingsData()
            {
                musicVolume = musicVolume,
                soundVolume = soundVolume,
                isMultiPlayer = isMultiPlayer,
            };
        }
    }

    public interface ISettingsTable
    {
        float MusicVolume { get; set; }
        float SoundVolume { get; set; }
        bool IsMultiplayer { get; set; }
        event Action onValuesChanged;
    }

    internal class SettingsTable : LocalDatabaseTable<SettingsData>, ISettingsTable
    {
        public float MusicVolume
        {
            get => Data.musicVolume;
            set
            {
                Data.musicVolume = value;
                onValuesChanged?.Invoke();
            }
        }
        public float SoundVolume
        {
            get => Data.soundVolume;
            set
            {
                Data.soundVolume = value;
                onValuesChanged?.Invoke();
            }
        }
        public bool IsMultiplayer
        {
            get => Data.isMultiPlayer;
            set
            {
                Data.isMultiPlayer = value;
                onValuesChanged?.Invoke();
            }
        }
        public event Action onValuesChanged;

        public SettingsTable(ISaveSystem saveSystem)
            : base(saveSystem) { }
    }
}
