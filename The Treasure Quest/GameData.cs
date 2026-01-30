using System;

namespace The_Treasure_Quest
{
    public static class GameData
    {
        public static string CurrentPlayerName = "";
        public static int CurrentLives = 5;
        public static DateTime GameStartTime;
        public static DateTime GameEndTime;
        public static int GetElapsedSeconds()
        {
            TimeSpan span = DateTime.Now - GameStartTime;
            return (int)span.TotalSeconds;
        }
    }
}