using BepInEx;

namespace roomcreator
{
    [BepInPlugin("mrtyalet.roomcreator", "roomcreator", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void OnGUI()
        {
            roomcreator.roomgui();
        }
    }
}