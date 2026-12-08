namespace Task3
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string Role { get; set; } = "User";
        public byte[] PublicKey { get; set; } = Array.Empty<byte>();
    }
}
