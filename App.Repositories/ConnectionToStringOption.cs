namespace App.Repositories
{
    public class ConnectionToStringOption
    {
        public const string Key = "ConnectionStrings";
        public string SqlServer { get; set; } = default!;

    }
}
