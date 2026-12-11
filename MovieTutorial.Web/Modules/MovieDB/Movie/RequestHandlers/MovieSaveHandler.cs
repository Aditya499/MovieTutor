using MyRow = MovieTutorial.MovieDB.MovieRow;

namespace MovieTutorial.MovieDB;

public interface IMovieSaveHandler : ISaveHandler<MyRow> { }

public class MovieSaveHandler(IRequestContext context)
    : SaveRequestHandler<MyRow>(context), IMovieSaveHandler
{
}
