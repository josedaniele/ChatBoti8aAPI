namespace ChatBoti8aAPI.Helpers
{
    public static class SecretHelper
    {
        public static string? GetSecret(string envVar, string secretFile)
        {
            string? value = Environment.GetEnvironmentVariable(envVar);
            if (!string.IsNullOrEmpty(value)) return value;

            if (File.Exists(secretFile))
                return File.ReadAllText(secretFile).Trim();

            return null;
        }
    }
}
