using UnityEngine;
using CarRoutePuzzle.Core;

namespace CarRoutePuzzle.Audio
{
    [CreateAssetMenu(fileName = "AudioLibrary", menuName = "Car Route Puzzle/Audio Library", order = 2)]
    public class AudioLibrary : ScriptableObject
    {
        [Header("Music (MP3)")]
        public AudioClip bgmPuzzleTheme;

        [Header("Sound Effects (MP3)")]
        public AudioClip blockMove;
        public AudioClip blockSnap;
        public AudioClip roadConnect;
        public AudioClip invalidMove;
        public AudioClip carEngine;
        public AudioClip carDrive;
        public AudioClip levelComplete;
        public AudioClip starReward;
        public AudioClip buttonClick;
        public AudioClip hint;
        public AudioClip unlock;

        public AudioClip GetSfxClip(SfxType type)
        {
            switch (type)
            {
                case SfxType.BlockMove: return blockMove;
                case SfxType.BlockSnap: return blockSnap;
                case SfxType.RoadConnect: return roadConnect;
                case SfxType.InvalidMove: return invalidMove;
                case SfxType.CarEngine: return carEngine;
                case SfxType.CarDrive: return carDrive;
                case SfxType.LevelComplete: return levelComplete;
                case SfxType.StarReward: return starReward;
                case SfxType.ButtonClick: return buttonClick;
                case SfxType.Hint: return hint;
                case SfxType.Unlock: return unlock;
                default: return null;
            }
        }
    }
}
