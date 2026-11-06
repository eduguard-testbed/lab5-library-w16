namespace Library.Commands;

public interface MyICommand
{
    string Title { get; }

    /// <summary>
    /// Executes the menu command.
    /// </summary>
    void Perform();
}
