using Library.Models;

namespace Library.Storage;

public interface IRepository
{
    LibraryData Load();
    void Save(LibraryData info);
}
