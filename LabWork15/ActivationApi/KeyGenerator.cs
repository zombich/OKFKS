namespace ActivationApi
{
    public static class KeyGenerator
    {
        private static string _letters = "QWERTYYUIOPASDFGHJKL1234567890";
        public static string GenerateKey()
        {
            List<string> key = [];
            for (int i = 0; i < 4; i++)
            {
                string group = "";
                for (int j = 0; j < 4; j++)
                {
                     group += _letters[Random.Shared.Next(0,_letters.Length)];
                }
                key.Add(group);
            }
            return string.Join('-', key);
        }
    }
}
