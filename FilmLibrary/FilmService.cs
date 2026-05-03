using System.Collections.Generic;

namespace FilmLibrary
{
    public class FilmService
    {
        private List<Film> films = new List<Film>
        {
            new Film { Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" }
        };

        public List<Film> GetAll()
        {
            return films;
        }

        public Film GetById(int index)
        {
            if (index < 0 || index >= films.Count)
                return null;

            return films[index];
        }

        public void AddFilm(Film film)
        {
            if (film != null)
                films.Add(film);
        }

        public bool DeleteFilm(int index)
        {
            if (index < 0 || index >= films.Count)
                return false;

            films.RemoveAt(index);
            return true;
        }
    }
}