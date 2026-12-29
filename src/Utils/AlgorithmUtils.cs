
using System;
using System.Collections.Generic;
#if Bep
using TMPro;
#endif
#if ML
using Il2CppTMPro;
#endif
using UnityEngine;

namespace BluePrinceArchipelago.Utils
{
	public static class Algorithm
	{

		/// <summary>
		///     Calculate the difference between 2 strings using the Levenshtein distance algorithm
		///     This has been copied from Davidblkx implementation here:
		///     https://gist.github.com/Davidblkx/e12ab0bb2aff7fd8072632b396538560
		/// </summary>
		/// <param name="source1">First string</param>
		/// <param name="source2">Second string</param>
		/// <returns></returns>
		public static int LevenshteinDistance(string source1, string source2) //O(n*m)
		{
			var source1Length = source1.Length;
			var source2Length = source2.Length;

			var matrix = new int[source1Length + 1, source2Length + 1];

			// First calculation, if one entry is empty return full length
			if (source1Length == 0)
				return source2Length;

			if (source2Length == 0)
				return source1Length;

			// Initialization of matrix with row size source1Length and columns size source2Length
			for (var i = 0; i <= source1Length; matrix[i, 0] = i++) { }
			for (var j = 0; j <= source2Length; matrix[0, j] = j++) { }

			// Calculate rows and collumns distances
			for (var i = 1; i <= source1Length; i++)
			{
				for (var j = 1; j <= source2Length; j++)
				{
					var cost = (source2[j - 1] == source1[i - 1]) ? 0 : 1;

					matrix[i, j] = Math.Min(
						Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
						matrix[i - 1, j - 1] + cost);
				}
			}
			// return result
			return matrix[source1Length, source2Length];
		}

		public static string ClosestMatchingString(string source, List<string> availableAnswers)
		{
			if (availableAnswers.Count < 1)
			{
				Logging.LogError($"Not enough elements in available answers list to provide a close match for {source}");
				return "";
			}
			int minimalDistance = LevenshteinDistance(source.ToLower(), availableAnswers[0].ToLower());
			string closestAnswer = availableAnswers[0];
			foreach (string answer in availableAnswers)
            {
                int levenshteinDistance = LevenshteinDistance(source.ToLower(), answer.ToLower());
                if (levenshteinDistance < minimalDistance)
				{
					minimalDistance = levenshteinDistance;
					closestAnswer = answer;
				}
			}
			return closestAnswer;
		}

		/// <summary>
		///		Reads on screen HUD text to return the name of the current room.
		/// </summary>
		/// <returns></returns>
		public static string GetCurrentRoomName()
		{
            return GameObject.Find("__SYSTEM/HUD/Room Text").GetComponent<TextMeshPro>().text;
        }
	}
}