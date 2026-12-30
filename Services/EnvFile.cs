namespace LudwigJobHub.Services;

public static class EnvFile
{
    public static void Load(string path)
    {
        if (!File.Exists(path)) return;
        foreach (var raw in File.ReadLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var split = line.IndexOf('=');
            if (split <= 0) continue;
            var name = line[..split].Trim();
            if (name != "OPENAI_API_KEY" && name != "OPENAI_MODEL") continue;
            var value = line[(split + 1)..].Trim().Trim('"', '\'');
            if (!string.IsNullOrWhiteSpace(value)) Environment.SetEnvironmentVariable(name, value);
        }
    }
}
