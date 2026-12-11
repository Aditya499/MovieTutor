namespace MovieTutorial.MovieDB;

public partial class GenreListFormatterAttribute : CustomFormatterAttribute
{
    public const string Key = "MovieTutorial.MovieDB.GenreListFormatter";

    public GenreListFormatterAttribute()
        : base(Key)
    {
    }
}