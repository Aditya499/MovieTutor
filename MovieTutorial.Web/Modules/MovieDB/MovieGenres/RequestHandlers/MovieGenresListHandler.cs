using MyRow = MovieTutorial.MovieDB.MovieGenresRow;

namespace MovieTutorial.MovieDB;

public interface IMovieGenresListHandler : IListHandler<MyRow> { }

public class MovieGenresListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), IMovieGenresListHandler
{
}
