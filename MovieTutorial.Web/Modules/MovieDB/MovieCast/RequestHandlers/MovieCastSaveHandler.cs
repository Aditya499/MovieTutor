using MyRow = MovieTutorial.MovieDB.MovieCastRow;

namespace MovieTutorial.MovieDB;

public interface IMovieCastSaveHandler : ISaveHandler<MyRow> { }

public class MovieCastSaveHandler(IRequestContext context)
    : SaveRequestHandler<MyRow>(context), IMovieCastSaveHandler
{
}
