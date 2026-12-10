using System.Text.Json;

namespace Playground.Core;

public class TemplateLoader {
    public static Template? Load(string path) {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        // try to get file. if doesn't exists - exit
        if (!System.IO.File.Exists(path)) {
            return null;
        }
        // if exists - try to deserialize
        string contents = System.IO.File.ReadAllText(path);
        return JsonSerializer.Deserialize<Template>(contents, options);
    }
}
