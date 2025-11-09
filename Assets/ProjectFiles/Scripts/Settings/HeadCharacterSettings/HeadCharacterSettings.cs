using UnityEngine;

namespace ProjectFiles.Scripts.Settings.HeadCharacterSettings
{
    [CreateAssetMenu(menuName = "Head Character Settings")]
    public class HeadCharacterSettings:ScriptableObject
    {
        [SerializeField]private float grogySpring,grogyDumper,minEyesRotationY,maxEyesRotationY;
        public float GrogySpring { get { return grogySpring; } }
        public float GrogyDumper { get { return grogyDumper; } }
        public float MinEyesRotationY { get { return minEyesRotationY; } }
        public float MaxEyesRotationY { get { return maxEyesRotationY; } }
    }
}