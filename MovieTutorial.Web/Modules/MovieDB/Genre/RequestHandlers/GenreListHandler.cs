using MyRow = MovieTutorial.MovieDB.GenreRow;

namespace MovieTutorial.MovieDB;

public interface IGenreListHandler : IListHandler<MyRow> { }

public class GenreListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), IGenreListHandler
{
}
