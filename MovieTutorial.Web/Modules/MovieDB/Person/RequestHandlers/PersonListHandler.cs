using MyRow = MovieTutorial.MovieDB.PersonRow;

namespace MovieTutorial.MovieDB;

public interface IPersonListHandler : IListHandler<MyRow> { }

public class PersonListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), IPersonListHandler
{
}
