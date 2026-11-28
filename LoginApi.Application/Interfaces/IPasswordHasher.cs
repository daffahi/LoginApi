namespace LoginApi.Application.Interfaces
{
    public interface IPasswordHasher
    {
        string Hash(string password);
    }
}
