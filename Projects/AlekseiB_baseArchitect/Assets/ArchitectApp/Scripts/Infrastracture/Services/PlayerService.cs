using ArchitectApp.Core;

namespace ArchitectApp.Infrastracture
{
    public class PlayerService
    {
        private PlayerProfileData _defaultData;
        public PlayerProfileData CurrentPlayerData { get; private set; }

        public PlayerService(PlayerProfileData defaultData)
        {
            _defaultData = defaultData;
            CurrentPlayerData = defaultData;
        }
    }
}