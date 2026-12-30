namespace MakeGenericAgain;

internal class Program
{
    private static Options _options;

    private static int Main(string[] args)
    {
        _options = CommandLineArgs.Parse<Options>(args);
        return (int)Handle();
    }

    private static ExitCode Handle()
    {
        try
        {
            if (string.IsNullOrEmpty(_options.FileName) || !File.Exists(_options.FileName))
                return Return(ExitCode.InvalidFilename, $"Error Filename '{_options.FileName}' is invalid or not existing");

            string[] lines = File.ReadAllLines(_options.FileName);
            for (int index = 0; index < lines.Length; index++)
                lines[index] = NameReplacer.ReplaceToGeneric(lines[index], _options.TypesToIgnore);

            File.WriteAllLines(_options.OutputFileName ?? _options.FileName, lines);

            return Return(ExitCode.Success, $"Filename {_options.FileName} has successfully been updated");
        }
        catch (Exception e)
        {
            return Return(ExitCode.UnknownError, e.Message);
        }
    }

    private static ExitCode Return(ExitCode code, string message)
    {
        ConsoleColor color = Console.ForegroundColor;

        Console.ForegroundColor = code == ExitCode.Success
            ? ConsoleColor.Green
            : ConsoleColor.Red;

        Console.WriteLine(message);
        Console.ForegroundColor = color;

        return code;
    }
}

internal enum ExitCode
{
    Success = 0,
    InvalidFilename = 1,
    UnknownError = 2
}