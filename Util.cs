using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Custom_Developer_Menu_BZ
{
    internal static class Util
    {
        public static List<Transform> FindAllChildren(this Transform parent, string name, bool recursive = false)
        {
            List<Transform> results = new List<Transform>();
            //Main.logger.LogDebug($"{parent.name} FindAllChildren childCount {parent.childCount}");
            foreach (Transform child in parent)
            {
                //Main.logger.LogDebug($"{parent.name} child {child.name}");
                if (child.name == name)
                    results.Add(child);

                if (recursive && child.childCount > 0)
                    results.AddRange(child.FindAllChildren(name, true));
            }
            return results;
        }

        public static bool IsSecondToLastCharUnderscore(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length < 2)
            {
                return false;
            }
            return input[input.Length - 2] == '_';
        }


    }
}
