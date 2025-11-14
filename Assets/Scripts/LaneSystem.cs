using UnityEngine;

namespace EmiGame
{
    public enum LaneType
    {
        Grass = 0,
        Water = 1,
        Pavement = 2
    }

    public class LaneSystem : MonoBehaviour
    {
        [Header("Lane Configuration")]
        [SerializeField] private float laneSpacing = 2f;
        [SerializeField] private LaneType[] laneTypes = new LaneType[] 
        { 
            LaneType.Grass, 
            LaneType.Water, 
            LaneType.Pavement 
        };

        [Header("Audio Clips")]
        [SerializeField] private AudioClip grassStepSound;
        [SerializeField] private AudioClip waterStepSound;
        [SerializeField] private AudioClip pavementStepSound;

        public int LaneCount => laneTypes.Length;

        public Vector3 GetLanePosition(int laneIndex)
        {
            if (laneIndex < 0 || laneIndex >= laneTypes.Length)
            {
                Debug.LogWarning($"Lane index {laneIndex} out of bounds");
                return Vector3.zero;
            }

            float xPosition = (laneIndex - 1) * laneSpacing;
            return new Vector3(xPosition, 0f, 0f);
        }

        public LaneType GetLaneType(int laneIndex)
        {
            if (laneIndex < 0 || laneIndex >= laneTypes.Length)
            {
                return LaneType.Grass;
            }

            return laneTypes[laneIndex];
        }

        public AudioClip GetLaneSound(int laneIndex)
        {
            LaneType laneType = GetLaneType(laneIndex);
            
            return laneType switch
            {
                LaneType.Grass => grassStepSound,
                LaneType.Water => waterStepSound,
                LaneType.Pavement => pavementStepSound,
                _ => null
            };
        }

        private void OnDrawGizmos()
        {
            for (int i = 0; i < laneTypes.Length; i++)
            {
                Vector3 position = GetLanePosition(i);
                
                Gizmos.color = laneTypes[i] switch
                {
                    LaneType.Grass => Color.green,
                    LaneType.Water => Color.blue,
                    LaneType.Pavement => Color.gray,
                    _ => Color.white
                };

                Gizmos.DrawWireCube(position, new Vector3(1.5f, 0.1f, 20f));
            }
        }
    }
}
