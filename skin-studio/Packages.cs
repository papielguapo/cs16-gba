using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

// GoldSrc Studio v10. El ZIP se lee en memoria. Sus nombres nunca se usan
// como rutas del sistema de archivos ni se ejecutan instaladores del paquete.
public sealed class ModelFile
{
    public string Name;
    public int Slot;
    public byte[] Bytes;
    public byte[] Textures; // null si están dentro del modelo principal

    const int MiB = 1024 * 1024, Header = 244;
    static readonly string[] Weapons = (
        "ak47 m4a1 glock18 usp deagle p228 elite fiveseven m3 xm1014 mp5 tmp p90 mac10 ump45 " +
        "galil famas sg552 aug scout awp g3sg1 sg550 m249 knife hegrenade flashbang smokegrenade c4 shield_usp"
    ).Split(' ');

    static string Leaf(string name) { return name.Substring(name.LastIndexOf('/') + 1); }
    static string Stem(string name)
    {
        string file = Leaf(name).ToLowerInvariant();
        return file.EndsWith(".mdl", StringComparison.Ordinal) ? file.Substring(0, file.Length - 4) : file;
    }

    static bool OtherView(string stem)
    {
        return stem.StartsWith("p_", StringComparison.Ordinal) || stem.StartsWith("w_", StringComparison.Ordinal);
    }

    static int Guess(string name)
    {
        string s = Stem(name);
        if (s.StartsWith("v_", StringComparison.Ordinal))
        {
            if (s.EndsWith("_r", StringComparison.Ordinal)) s = s.Substring(0, s.Length - 2);
            return Array.IndexOf(Weapons, s.Substring(2));
        }
        switch (s)
        {
            case "arctic": case "guerilla": case "guerrilla": case "leet": case "terror":
            case "militia": case "terrorist": case "t": return 30;
            case "gign": case "gsg9": case "sas": case "urban": case "vip": case "spetsnaz":
            case "ct": return 31;
            default: return -1;
        }
    }

    static int I(byte[] b, int p) { return BitConverter.ToInt32(b, p); }
    static void Check(bool ok, string error)
    {
        if (!ok) throw new InvalidDataException(error);
    }

    static void HeaderCheck(byte[] b)
    {
        Check(b.Length >= Header && I(b, 0) == 0x54534449 && I(b, 4) == 10,
              "Se necesita un modelo GoldSrc de CS 1.6 (IDST v10).");
        Check(I(b, 72) == b.Length, "La longitud declarada por el MDL no coincide con el archivo.");
    }

    static void Table(byte[] b, int field, int size, int max, string what)
    {
        int n = I(b, field), pos = I(b, field + 4);
        Check(n > 0 && n <= max && pos >= Header && pos <= b.Length - n * size,
              "Tabla de " + what + " incompleta o fuera de los límites del MDL.");
    }

    static void CheckTextures(byte[] b)
    {
        Table(b, 180, 80, 512, "texturas");
        int count = I(b, 180), refs = I(b, 192), families = I(b, 196), skins = I(b, 200);
        Check(refs > 0 && refs <= 1024 && families > 0 && families <= 256 &&
              skins >= Header && skins <= b.Length - refs * families * 2, "Tabla de materiales no válida.");
        for (int i = 0; i < refs * families; i++)
            Check(BitConverter.ToUInt16(b, skins + i * 2) < count, "Un material apunta a una textura inexistente.");
        long pixels = 0;
        for (int i = 0, t = I(b, 184); i < count; i++, t += 80)
        {
            int w = I(b, t + 68), h = I(b, t + 72), start = I(b, t + 76);
            Check(w > 0 && h > 0 && w <= 4096 && h <= 4096 && start >= Header &&
                  start <= b.Length - w * h - 768, "Textura o paleta del MDL incompleta o demasiado grande.");
            pixels += w * h;
            Check(pixels <= 16 * MiB, "Las texturas superan los 16.777.216 píxeles.");
        }
    }

    static ModelFile Parse(string name, byte[] b, Func<string, byte[]> sibling)
    {
        HeaderCheck(b);
        string internalName = Encoding.ASCII.GetString(b, 8, 64).Split('\0')[0].Replace('\\', '/');
        if (OtherView(Stem(name)) || OtherView(Stem(internalName)))
            throw new InvalidDataException("Usa el modelo de primera persona v_*.mdl en lugar del modelo p_ o w_.");
        Check(I(b, 204) > 0, "Este MDL solo contiene texturas o secuencias. Abre el modelo principal.");
        Table(b, 140, 112, 256, "huesos");
        Table(b, 164, 176, 4096, "animaciones");
        Table(b, 204, 76, 256, "partes del cuerpo");
        byte[] textures = null;
        if (I(b, 180) == 0)
        {
            string other = name.Substring(0, name.Length - 4) + "T.mdl";
            textures = sibling(other);
            Check(textures != null, "Falta el archivo de texturas " + Leaf(other) + " junto al modelo.");
            HeaderCheck(textures);
        }
        CheckTextures(textures ?? b);
        int slot = Guess(name);
        if (slot < 0) slot = Guess(internalName);
        if (slot < 0 && name.Contains("/")) slot = Guess(name.Substring(0, name.LastIndexOf('/')));
        return new ModelFile { Name = name, Slot = slot, Bytes = b, Textures = textures };
    }

    // Comprobar el tamaño anunciado y el real, incluso con entradas comprimidas.
    static byte[] Load(Stream stream, long length)
    {
        Check(length >= Header && length <= 16 * MiB, "Cada MDL debe tener entre 244 bytes y 16 MiB.");
        byte[] b = new byte[(int)length];
        int pos = 0;
        while (pos < b.Length)
        {
            int n = stream.Read(b, pos, b.Length - pos);
            Check(n > 0, "El MDL está incompleto.");
            pos += n;
        }
        Check(stream.ReadByte() == -1, "El MDL supera el tamaño declarado.");
        return b;
    }

    static byte[] Loose(string path)
    {
        using (FileStream f = File.OpenRead(path)) return Load(f, f.Length);
    }

    static List<ModelFile> Archive(Stream f)
    {
        Check(f.Length <= 128 * MiB, "El ZIP supera los 128 MiB.");
        using (ZipArchive zip = new ZipArchive(f, ZipArchiveMode.Read))
        {
            Check(zip.Entries.Count <= 4096, "El ZIP contiene más de 4096 entradas.");
            Dictionary<string, byte[]> files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            long total = 0;
            string problem = null;
            foreach (ZipArchiveEntry entry in zip.Entries)
            {
                string key = entry.FullName.Replace('\\', '/');
                if (!key.EndsWith(".mdl", StringComparison.OrdinalIgnoreCase) || OtherView(Stem(key)) ||
                    key.Length > 512 || Regex.IsMatch(key, @"(^|/)(\.\.|__MACOSX)(/|$)|[\p{Cc}\p{Cf}]|^/|:") ||
                    Leaf(key).StartsWith("._", StringComparison.Ordinal)) continue;
                Check(files.Count < 128 && entry.Length >= 0 && entry.Length <= 16 * MiB,
                      "El ZIP admite hasta 128 modelos, de 16 MiB como máximo cada uno.");
                total += entry.Length;
                Check(total <= 96 * MiB, "Los MDL descomprimidos superan los 96 MiB en total.");
                Check(!files.ContainsKey(key), "El ZIP contiene nombres de modelo duplicados.");
                if (entry.Length < Header) { problem = "El MDL está incompleto."; continue; }
                using (Stream input = entry.Open()) files.Add(key, Load(input, entry.Length));
            }
            List<ModelFile> result = new List<ModelFile>();
            foreach (KeyValuePair<string, byte[]> pair in files)
            {
                byte[] b = pair.Value;
                // Algunos compiladores copian la cabecera completa al archivo T.
                // No basta con descartar nombres acabados en T (p. ej. v_scout).
                byte[] owner;
                if (pair.Key.EndsWith("T.mdl", StringComparison.OrdinalIgnoreCase) &&
                    files.TryGetValue(pair.Key.Remove(pair.Key.Length - 5, 1), out owner) &&
                    I(owner, 0) == 0x54534449 && I(owner, 180) == 0) continue;
                if (I(b, 0) == 0x51534449 || (I(b, 0) == 0x54534449 && I(b, 204) == 0 && I(b, 180) > 0))
                    continue; // IDSQ y archivos de texturas no se ofrecen por separado.
                try
                {
                    result.Add(Parse(pair.Key, b, delegate(string key) {
                        byte[] tex;
                        return files.TryGetValue(key, out tex) ? tex : null;
                    }));
                }
                catch (InvalidDataException ex) { if (problem == null) problem = Leaf(pair.Key) + ". " + ex.Message; }
            }
            Check(result.Count > 0, problem ?? "El ZIP no contiene modelos v_*.mdl o de personaje de GoldSrc v10.");
            return result;
        }
    }

    public static List<ModelFile> Read(string path)
    {
        Check(!String.IsNullOrWhiteSpace(path), "Elige un archivo MDL o ZIP.");
        if (path.EndsWith(".mdl", StringComparison.OrdinalIgnoreCase))
        {
            string name = Path.GetFileName(path);
            ModelFile file = Parse(name, Loose(path), delegate(string other) {
                string sibling = Path.Combine(Path.GetDirectoryName(path), other);
                return File.Exists(sibling) ? Loose(sibling) : null;
            });
            string parent = Path.GetFileName(Path.GetDirectoryName(path));
            if (!String.IsNullOrEmpty(parent))
            {
                file.Name = parent + "/" + name;
                if (file.Slot < 0) file.Slot = Guess(parent);
            }
            return new List<ModelFile> { file };
        }
        Check(path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)||path.EndsWith(".cspack", StringComparison.OrdinalIgnoreCase), "Elige un modelo .mdl o un paquete .zip.");
        try { using (FileStream f = File.OpenRead(path)) return Archive(f); }
        catch (InvalidDataException e) { throw new InvalidDataException("No se pudo importar el ZIP. " + e.Message, e); }
    }

    public static string SuggestedName(string path, ModelFile file)
    {
        string[] parts = file.Name.Split('/');
        string model = Stem(file.Name);
        List<string> options = new List<string>();
        if (Guess(model) < 0) options.Add(model);
        for (int i = parts.Length - 2; i >= 0; i--) options.Add(parts[i]);
        if (path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) options.Add(Path.GetFileNameWithoutExtension(path));
        options.Add(model);
        foreach (string option in options)
        {
            string raw = Regex.Replace(option.Normalize(NormalizationForm.FormD), @"\p{Mn}", "");
            raw = Regex.Replace(raw.ToLowerInvariant(), @"^v_|[-_ ](by |cs16forge).*|\s*\(\d+\)$", "");
            string label = Regex.Replace(raw, "[^a-z0-9]+", " ").Trim();
            if (label.Length == 0) continue;
            if (option != model && (Guess(option) >= 0 || Array.IndexOf(Weapons, option.ToLowerInvariant()) >= 0 ||
                Regex.IsMatch(label, "^(models?|players?|skins?|cstrike|cs 1 6|valve|weapons?|downloads|work|pack|zip)$"))) continue;
            if (label == "butterfly vanilla") return "Butterfly Van.";
            if (label.Length > 15) label = label.Substring(0, 15).TrimEnd();
            return Char.ToUpperInvariant(label[0]) + label.Substring(1);
        }
        return "Skin";
    }
}
