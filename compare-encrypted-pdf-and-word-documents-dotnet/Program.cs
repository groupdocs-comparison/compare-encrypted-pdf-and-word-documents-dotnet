// Topic: comparing password-protected documents with GroupDocs.Comparison for .NET -
// LoadOptions.Password on both the source and every target, PasswordSaveOption deciding
// which password the result carries, and the format-specific PdfCompareOptions and
// WordCompareOptions display modes, run against encrypted PDF and DOCX pairs.

using System.Text;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;

namespace Demo.PasswordProtectedComparison;

internal static class Program
{
    /// <summary>Password protecting both source documents in documents/.</summary>
    private const string SourcePassword = "1234";

    /// <summary>
    /// Password protecting both target documents. Deliberately different from
    /// <see cref="SourcePassword"/>: a single shared password hides the fact that each
    /// document is unlocked by its own <see cref="LoadOptions"/> instance.
    /// </summary>
    private const string TargetPassword = "4321";

    private static int Main()
    {
        Console.OutputEncoding = Encoding.ASCII;
        ApplyLicense();

        string projectRoot = ResolveProjectRoot();
        string documentsDir = Path.Combine(projectRoot, "documents");
        string resultDir = Path.Combine(projectRoot, "Result");
        Directory.CreateDirectory(resultDir);

        string sourcePdf = Path.Combine(documentsDir, "source.pdf");
        string targetPdf = Path.Combine(documentsDir, "target.pdf");
        string sourceDocx = Path.Combine(documentsDir, "source.docx");
        string targetDocx = Path.Combine(documentsDir, "target.docx");

        foreach (string required in new[] { sourcePdf, targetPdf, sourceDocx, targetDocx })
        {
            if (!File.Exists(required))
            {
                Console.WriteLine($"[error] missing demo document: {required}");
                return 1;
            }
        }

        ComparePasswordProtectedPdf(sourcePdf, targetPdf,
            Path.Combine(resultDir, "1-pdf-inline.pdf"));
        ComparePasswordProtectedPdfSideBySide(sourcePdf, targetPdf,
            Path.Combine(resultDir, "2-pdf-side-by-side.pdf"));
        ComparePasswordProtectedWord(sourceDocx, targetDocx,
            Path.Combine(resultDir, "3-word-revisions.docx"));
        CompareAndProtectResultWithNewPassword(sourcePdf, targetPdf,
            Path.Combine(resultDir, "4-pdf-own-password.pdf"));
        ShowWhenAMissingPasswordFails(sourcePdf, targetPdf);

        Console.WriteLine();
        Console.WriteLine("Done. Four comparison results are in Result/:");
        Console.WriteLine("  1-pdf-inline.pdf         changes inline, opens with 1234");
        Console.WriteLine("  2-pdf-side-by-side.pdf   source and target side by side");
        Console.WriteLine("  3-word-revisions.docx    changes as Word revisions");
        Console.WriteLine("  4-pdf-own-password.pdf   opens with its own password, 5678");
        return 0;
    }

    private static void ApplyLicense()
    {
        // Point this at your .lic file to remove evaluation limits.
        // Get a free temporary licence: https://purchase.groupdocs.com/temporary-license
        const string licensePath = "REPLACE_WITH_YOUR_LICENSE_PATH";
        if (File.Exists(licensePath))
        {
            new License().SetLicense(licensePath);
            Console.WriteLine("[license] applied");
        }
        else
        {
            Console.WriteLine("[license] no licence set - running in evaluation mode");
        }
    }

    /// <summary>
    /// Finds the project folder so documents and results sit next to the source files.
    /// </summary>
    /// <remarks>
    /// A built binary runs from bin/Release/net8.0, so writing beside the executable
    /// would bury the output three folders deep and hide it from anyone who just cloned
    /// the sample. Walking up to the folder holding the .csproj puts documents/ and
    /// Result/ where they are expected, and falls back to the binary's own folder if the
    /// project file cannot be found (a published single-file build, for instance).
    /// </remarks>
    private static string ResolveProjectRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        return AppContext.BaseDirectory;
    }

    /// <summary>
    /// Compares two encrypted PDFs and writes the changes inline into one result file.
    /// </summary>
    /// <remarks>
    /// The password travels in <see cref="LoadOptions.Password"/>, and each document
    /// needs its own instance: the one passed to the <see cref="Comparer"/> constructor
    /// unlocks the source, and the one passed to
    /// <see cref="Comparer.Add(string, LoadOptions)"/> unlocks that target. Passing only
    /// the constructor's options is the usual mistake, and it fails late rather than
    /// loudly - see <see cref="ShowWhenAMissingPasswordFails"/>.
    /// <para>
    /// <see cref="PdfCompareOptions.PasswordSaveOption"/> decides what protects the
    /// result. <c>Source</c> reuses the source document's password, so the output here
    /// opens with <see cref="SourcePassword"/> rather than being left unprotected -
    /// worth knowing, because the default is <c>None</c> and silently produces an
    /// unencrypted file from two encrypted inputs.
    /// </para>
    /// </remarks>
    private static void ComparePasswordProtectedPdf(
        string sourcePath, string targetPath, string outputPath)
    {
        Console.WriteLine();
        Console.WriteLine("[1] protected PDF pair, changes shown inline");

        var options = new PdfCompareOptions
        {
            DisplayMode = PdfCompareOptions.ComparisonDisplayMode.Inline,
            PasswordSaveOption = PasswordSaveOption.Source
        };

        using var comparer = new Comparer(sourcePath,
            new LoadOptions { Password = SourcePassword });
        comparer.Add(targetPath, new LoadOptions { Password = TargetPassword });
        comparer.Compare(outputPath, options);

        Report(outputPath, $"opens with the source password ({SourcePassword})");
    }

    /// <summary>
    /// Compares the same encrypted PDFs, rendering source and target in parallel columns.
    /// </summary>
    /// <remarks>
    /// Only the display mode changes from
    /// <see cref="ComparePasswordProtectedPdf"/> - the loading side is identical, which
    /// is the point: protection is handled entirely by <see cref="LoadOptions"/>, so
    /// every comparison option stays available on encrypted input.
    /// <see cref="PdfCompareOptions.ComparisonDisplayMode"/> is nested inside
    /// <see cref="PdfCompareOptions"/> and must be qualified; the identically named enum
    /// on <see cref="WordCompareOptions"/> carries different values, so an unqualified
    /// <c>ComparisonDisplayMode</c> will not compile.
    /// </remarks>
    private static void ComparePasswordProtectedPdfSideBySide(
        string sourcePath, string targetPath, string outputPath)
    {
        Console.WriteLine();
        Console.WriteLine("[2] protected PDF pair, side-by-side layout");

        var options = new PdfCompareOptions
        {
            DisplayMode = PdfCompareOptions.ComparisonDisplayMode.SideBySide,
            PasswordSaveOption = PasswordSaveOption.Source
        };

        using var comparer = new Comparer(sourcePath,
            new LoadOptions { Password = SourcePassword });
        comparer.Add(targetPath, new LoadOptions { Password = TargetPassword });
        comparer.Compare(outputPath, options);

        Report(outputPath, $"opens with the source password ({SourcePassword})");
    }

    /// <summary>
    /// Compares two encrypted Word documents and records the changes as tracked revisions.
    /// </summary>
    /// <remarks>
    /// The loading code is byte-for-byte what the PDF methods use, because
    /// <see cref="LoadOptions.Password"/> is format-agnostic - the same property unlocks
    /// DOCX, XLSX, PPTX and PDF alike. What changes is the options class:
    /// <see cref="WordCompareOptions"/> exposes
    /// <see cref="WordCompareOptions.ComparisonDisplayMode.Revisions"/>, which writes
    /// each difference as a Word revision that a reviewer can accept or reject in Word
    /// itself, instead of baking the markup into the text.
    /// </remarks>
    private static void ComparePasswordProtectedWord(
        string sourcePath, string targetPath, string outputPath)
    {
        Console.WriteLine();
        Console.WriteLine("[3] protected DOCX pair, changes as Word revisions");

        var options = new WordCompareOptions
        {
            DisplayMode = WordCompareOptions.ComparisonDisplayMode.Revisions,
            PasswordSaveOption = PasswordSaveOption.Source
        };

        using var comparer = new Comparer(sourcePath,
            new LoadOptions { Password = SourcePassword });
        comparer.Add(targetPath, new LoadOptions { Password = TargetPassword });
        comparer.Compare(outputPath, options);

        Report(outputPath, $"opens with the source password ({SourcePassword})");
    }

    /// <summary>
    /// Compares protected PDFs and protects the result with a brand-new password.
    /// </summary>
    /// <remarks>
    /// <see cref="PasswordSaveOption.User"/> tells Comparison to ignore both input
    /// passwords and take the one from <see cref="SaveOptions.Password"/> instead. That
    /// combination is what a review workflow usually wants: the inputs keep whatever
    /// protection they arrived with, while the comparison result gets a password that can
    /// be handed to reviewers without disclosing either original.
    /// <para>
    /// Both option objects go into the three-argument
    /// <see cref="Comparer.Compare(string, SaveOptions, CompareOptions)"/> overload.
    /// Setting <see cref="SaveOptions.Password"/> while leaving
    /// <see cref="CompareOptions.PasswordSaveOption"/> at its default has no effect - the
    /// enum is what activates the save-side password.
    /// </para>
    /// </remarks>
    private static void CompareAndProtectResultWithNewPassword(
        string sourcePath, string targetPath, string outputPath)
    {
        Console.WriteLine();
        Console.WriteLine("[4] protected PDF pair, result gets its own password");

        const string resultPassword = "5678";

        var compareOptions = new PdfCompareOptions
        {
            DisplayMode = PdfCompareOptions.ComparisonDisplayMode.Inline,
            PasswordSaveOption = PasswordSaveOption.User
        };
        var saveOptions = new SaveOptions { Password = resultPassword };

        using var comparer = new Comparer(sourcePath,
            new LoadOptions { Password = SourcePassword });
        comparer.Add(targetPath, new LoadOptions { Password = TargetPassword });
        comparer.Compare(outputPath, saveOptions, compareOptions);

        Report(outputPath, $"opens with a new password ({resultPassword})");
    }

    /// <summary>
    /// Shows when a missing password actually fails - at comparison time, not on load.
    /// </summary>
    /// <remarks>
    /// Worth running once, because the timing is counter-intuitive and sends people
    /// looking in the wrong place. Constructing the <see cref="Comparer"/> over an
    /// encrypted file with no <see cref="LoadOptions"/> succeeds, and so does
    /// <see cref="Comparer.Add(string)"/>; both merely record the path. Only
    /// <see cref="Comparer.Compare(string)"/> opens the documents, and that is where
    /// <c>PasswordProtectedFileException: Password is missing</c> is thrown.
    /// <para>
    /// The same deferral hides a wrong password: a <see cref="LoadOptions"/> carrying
    /// the wrong string is accepted by the constructor without complaint and fails later
    /// in exactly the same way. So a try/catch wrapped around construction alone will
    /// never see either problem - guard the <c>Compare</c> call instead.
    /// </para>
    /// </remarks>
    private static void ShowWhenAMissingPasswordFails(string sourcePath, string targetPath)
    {
        Console.WriteLine();
        Console.WriteLine("[5] the same protected pair, with no passwords supplied");

        try
        {
            using var comparer = new Comparer(sourcePath);
            Console.WriteLine("    constructor:  accepted the encrypted source");

            comparer.Add(targetPath);
            Console.WriteLine("    Add(target):  accepted the encrypted target");

            comparer.Compare(Path.Combine(Path.GetTempPath(), "unreachable.pdf"));
            Console.WriteLine("    unexpected: the comparison ran without passwords");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"    Compare():    threw {ex.GetType().Name}");
            Console.WriteLine($"                  {FirstLine(ex.Message)}");
        }
    }

    /// <summary>
    /// Prints one result file's name, size and the password needed to open it.
    /// </summary>
    /// <remarks>
    /// Reading the size back from disk is a cheap assertion that the comparison really
    /// produced a document: a run that silently wrote nothing would otherwise look
    /// identical to a successful one in the console output.
    /// </remarks>
    private static void Report(string outputPath, string note)
    {
        var info = new FileInfo(outputPath);
        Console.WriteLine(info.Exists
            ? $"    wrote {info.Name} ({info.Length:N0} bytes) - {note}"
            : $"    expected output is missing: {outputPath}");
    }

    /// <summary>Reduces an exception message to its first line for tidy console output.</summary>
    /// <remarks>
    /// Comparison's messages sometimes carry a second diagnostic line; the demo only
    /// needs enough to recognise the error, and a one-line form keeps the console
    /// readable under the default Windows codepage.
    /// </remarks>
    private static string FirstLine(string message)
    {
        int breakAt = message.IndexOfAny(new[] { '\r', '\n' });
        return breakAt < 0 ? message : message[..breakAt];
    }
}
