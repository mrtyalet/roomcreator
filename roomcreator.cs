using UnityEngine;
using ExitGames.Client.Photon;
using GorillaGameModes;
using GorillaNetworking;
using GorillaTagScripts;

namespace roomcreator
{
    public static class roomcreator
    {
        static bool show;
        static string roomname = "";
        static Rect window = new Rect(20, 20, 200, 110);

        public static void newroom()
        {
            GorillaNetworkJoinTrigger g = PhotonNetworkController.Instance.currentJoinTrigger;
            RoomConfig roomConfig = new RoomConfig
            {
                createIfMissing = true,
                isJoinable = true,
                isPublic = true,
                MaxPlayers = 10,
                CustomProps = new Hashtable
                {
                    {
                        "gameMode",
                        PhotonNetworkController.Instance.currentJoinTrigger.GetFullDesiredGameModeString() ?? "forest|DEFAULT|Casual"
                    },
                    {
                        "platform",
                        PhotonNetworkController.Instance.platformTag
                    },
                    {
                        "queueName",
                        GorillaComputer.instance.currentQueue
                    },
                    {
                        "language",
                        LocalisationManager.CurrentLanguage.ToString()
                    },
                    {
                        "fan_club",
                        GorillaTagScripts.SubscriptionManager.IsLocalSubscribed().ToString().ToLower()
                    },
                }
            };
            PhotonNetworkController.Instance.currentJoinType = JoinType.Solo;
            NetworkSystem.Instance.ConnectToRoom(roomcreator.roomname, roomConfig, -1);
        }

        public static void roomgui()
        {
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.F8)
                show = !show;

            if (!show) return;

            window = GUI.Window(0, window, drawwindow, "roomcreator 1.0.0");
        }

        static void drawwindow(int id)
        {
            roomname = GUI.TextField(new Rect(20, 30, 160, 25), roomname);

            if (GUI.Button(new Rect(20, 70, 160, 30), "create room") && roomname.Length > 0)
                newroom();

            GUI.DragWindow();
        }
    }
}