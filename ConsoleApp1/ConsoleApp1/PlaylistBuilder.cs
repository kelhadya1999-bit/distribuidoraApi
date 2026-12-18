using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Text;

//ar listenedGenres = new List<string> { "Rock", "Jazz" };
//var listenedGenreScore = new List<int> { 50, 80 };
//var songTitles = new List<string> { "Blue", "Anthem", "Smooth", "Zen", "Riff", "Calm" };
//var songGenres = new List<string> { "Jazz", "Rock", "Jazz", "Pop", "Rock", "Folk" };

//var result = PlaylistBuilder.BuildPlaylist(listenedGenres, listenedGenreScore, songTitles, songGenres);
//Console.WriteLine(string.Join(", ", result));
namespace ConsoleApp1
{
    internal class PlaylistBuilder
    {
        public static List<string> BuildPlaylist(List<string> listenedGenres,
        List<int> listenedGenreScore,
        List<string> songTitles,
        List<string> songGenres)
        {
            // diccionario para almacenar los géneros escuchados y sus puntajes
            var scores = new Dictionary<string, int>();
            for (int i =0; i< listenedGenres.Count(); i++)
            {
                scores[listenedGenres[i]] = listenedGenreScore[i];
            }

            //Canciones agrupadas por género
            var songsByGenre = new Dictionary<string, List<string>>();
            for (int i = 0; i < songTitles.Count(); i++)
            {
                if(!songsByGenre.ContainsKey(songGenres[i]))
                {
                   songsByGenre[songGenres[i]] = new List<string>();
                }
                songsByGenre[songGenres[i]].Add(songTitles[i]);

            }
            //ordena los generos del diccionario.
            var orderedGenres = songsByGenre.Keys
                .OrderBy(g => scores.ContainsKey(g) ? 0 : 1)
                .ThenByDescending(g => scores.ContainsKey(g) ? scores[g] : 0)
                .ThenBy(g => g, StringComparer.OrdinalIgnoreCase);

            var result = new List<string>();
            foreach (var genre in orderedGenres)
            {
                var songs = new List<string>(songsByGenre[genre]);
                songs.Sort(StringComparer.OrdinalIgnoreCase);
                result.AddRange(songs);
            }

            return result;
        }

    }
}
