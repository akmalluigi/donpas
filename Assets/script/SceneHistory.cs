using System.Collections.Generic;

namespace DontPass
{
    /// <summary>Remembers where Settings/Credit were opened from so Back returns there.</summary>
    public static class SceneHistory
    {
        private static readonly Stack<string> stack = new Stack<string>();

        public static void Push(string sceneName)
        {
            if (!string.IsNullOrEmpty(sceneName)) stack.Push(sceneName);
        }

        public static string PopOr(string fallback) => stack.Count > 0 ? stack.Pop() : fallback;

        public static void Clear() => stack.Clear();
    }
}
