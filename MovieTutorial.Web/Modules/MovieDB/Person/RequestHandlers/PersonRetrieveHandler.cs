using MyRow = MovieTutorial.MovieDB.PersonRow;

namespace MovieTutorial.MovieDB;

public interface IPersonRetrieveHandler : IRetrieveHandler<MyRow> { }

public class PersonRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IPersonRetrieveHandler
{
}
