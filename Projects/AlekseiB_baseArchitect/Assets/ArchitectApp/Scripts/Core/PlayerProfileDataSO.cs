using UnityEngine;

namespace ArchitectApp.Core
{
    [CreateAssetMenu(fileName = "PlayerProfileData", menuName = "ArchitectApp/PlayerProfileData", order = 0)]
    public class PlayerProfileDataSO : ScriptableObject
    {
        [SerializeField] private PlayerProfileData _profileData;
        public PlayerProfileData ProfileData => _profileData;
    }
}