using ArchitectApp.Ui.Menu;
using UnityEngine;

namespace ArchitectApp.Infrastracture
{
    public class MainMenuContext : MonoBehaviour
    {
        [field: SerializeField] public MainMenuView MenuView { get; }
    }
}