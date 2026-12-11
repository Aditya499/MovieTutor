using MyRow = MovieTutorial.MovieDB.MovieGenresRow;

namespace MovieTutorial.MovieDB;

public interface IMovieGenresSaveHandler : ISaveHandler<MyRow> { }

public class MovieGenresSaveHandler(IRequestContext context)
    : SaveRequestHandler<MyRow>(context), IMovieGenresSaveHandler
{
}
