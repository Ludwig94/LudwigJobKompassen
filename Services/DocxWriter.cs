using System.IO.Compression;
using System.Security;
using System.Text;
using LudwigJobHub.Models;

namespace LudwigJobHub.Services;

public sealed class DocxWriter
{
    public byte[] CreateCandidateCv(CandidateProfile profile, JobApplication job)
    {
        var title = job.Title.Contains("test", StringComparison.OrdinalIgnoreCase) ? ".NET-utvecklare | Testautomation" :
            job.Title.Contains("integration", StringComparison.OrdinalIgnoreCase) ? ".NET-utvecklare | Integrationer" :
            job.Title.Contains("backend", StringComparison.OrdinalIgnoreCase) ? ".NET Backend-utvecklare" : ".NET Fullstack-utvecklare";
        var lines = new List<(string, string)> {
            (profile.Name, "Title"), (title, "Subtitle"), ($"{profile.Phone} · {profile.Email} · {profile.Location}", "Normal"),
            ("PROFESSIONELL SAMMANFATTNING", "Heading1"), (profile.Summary, "Normal"),
            ("TEKNISK KOMPETENS", "Heading1"), (profile.Skills, "Normal"),
            ("ERFARENHET", "Heading1"), (profile.Experience, "Normal"),
            ("UTBILDNING", "Heading1"), (profile.Education, "Normal"),
            ("PROJEKT", "Heading1"), (profile.Projects, "Normal"),
            ("SPRÅK", "Heading1"), (profile.Languages, "Normal")
        };
        var document = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>");
        foreach (var (line, style) in lines)
        {
            foreach (var paragraph in line.Split('\n'))
            {
                document.Append("<w:p><w:pPr><w:pStyle w:val=\"").Append(style).Append("\"/></w:pPr><w:r><w:t xml:space=\"preserve\">")
                    .Append(SecurityElement.Escape(paragraph)).Append("</w:t></w:r></w:p>");
            }
        }
        document.Append("<w:sectPr><w:pgSz w:w=\"11906\" w:h=\"16838\"/><w:pgMar w:top=\"850\" w:right=\"850\" w:bottom=\"850\" w:left=\"850\"/></w:sectPr></w:body></w:document>");
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, true))
        {
            Write(zip, "[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/><Override PartName=\"/word/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml\"/></Types>");
            Write(zip, "_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
            Write(zip, "word/document.xml", document.ToString());
            Write(zip, "word/styles.xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><w:styles xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:style w:type=\"paragraph\" w:default=\"1\" w:styleId=\"Normal\"><w:name w:val=\"Normal\"/><w:rPr><w:sz w:val=\"20\"/></w:rPr></w:style><w:style w:type=\"paragraph\" w:styleId=\"Title\"><w:name w:val=\"Title\"/><w:rPr><w:b/><w:sz w:val=\"34\"/></w:rPr></w:style><w:style w:type=\"paragraph\" w:styleId=\"Subtitle\"><w:name w:val=\"Subtitle\"/><w:rPr><w:sz w:val=\"22\"/></w:rPr></w:style><w:style w:type=\"paragraph\" w:styleId=\"Heading1\"><w:name w:val=\"heading 1\"/><w:rPr><w:b/><w:sz w:val=\"24\"/><w:color w:val=\"146B62\"/></w:rPr></w:style></w:styles>");
        }
        return output.ToArray();
    }

    private static void Write(ZipArchive zip, string name, string content)
    {
        using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
        writer.Write(content);
    }
}
