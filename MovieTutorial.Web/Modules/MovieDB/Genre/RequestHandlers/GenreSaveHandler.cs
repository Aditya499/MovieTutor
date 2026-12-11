using MyRow = MovieTutorial.MovieDB.GenreRow;

namespace MovieTutorial.MovieDB;

public interface IGenreSaveHandler : ISaveHandler<MyRow> { }

public class GenreSaveHandler(IRequestContext context)
    : SaveRequestHandler<MyRow>(context), IGenreSaveHandler
{
}
