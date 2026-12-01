// XML -> GTA binary, exactly like CodeWalker's "Import XML" (ExploreForm.ImportXml)
using System.Xml;
using CodeWalker.GameFiles;

foreach (var fpath in args.Take(args.Length - 1))
{
    var outDir = args[^1];
    var fname = Path.GetFileName(fpath);
    var fnamel = fname.ToLowerInvariant();
    var mformat = XmlMeta.GetXMLFormat(fnamel, out int trimlength);
    var outName = fname.Substring(0, fname.Length - trimlength);
    var fpathin = fpath.Substring(0, fpath.Length - trimlength);
    fpathin = Path.Combine(Path.GetDirectoryName(fpathin), Path.GetFileNameWithoutExtension(fpathin));
    var doc = new XmlDocument();
    doc.LoadXml(File.ReadAllText(fpath));
    var data = XmlMeta.GetData(doc, mformat, fpathin);
    if (data == null) { Console.WriteLine($"FAILED  {fname} ({mformat})"); Environment.ExitCode = 1; continue; }
    File.WriteAllBytes(Path.Combine(outDir, outName), data);
    Console.WriteLine($"OK      {outName}  {data.Length / 1024} KB  ({mformat})");
}
