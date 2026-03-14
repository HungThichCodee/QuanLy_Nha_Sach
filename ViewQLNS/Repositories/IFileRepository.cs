namespace ViewQLNS.Repositories
{
    public interface IFileRepository
    {
        Task<string> AddFile(IFormFile file, string wwwRootPath);
        bool DeleteFile(string fileName, string wwwRootPath);
    }
}
