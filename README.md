# Compare Encrypted PDF and Word Documents in C#

[![Product Page](https://img.shields.io/badge/Product%20Page-2865E0?style=for-the-badge&logo=appveyor&logoColor=white)](https://products.groupdocs.com/comparison/net)
[![Docs](https://img.shields.io/badge/Docs-2865E0?style=for-the-badge&logo=Hugo&logoColor=white)](https://docs.groupdocs.com/comparison/net/)
[![Blog](https://img.shields.io/badge/Blog-2865E0?style=for-the-badge&logo=WordPress&logoColor=white)](https://blog.groupdocs.com/categories/groupdocs.comparison-product-family/)
[![Free Support](https://img.shields.io/badge/Free%20Support-2865E0?style=for-the-badge&logo=Discourse&logoColor=white)](https://forum.groupdocs.com/c/comparison/12)
[![Temporary License](https://img.shields.io/badge/Temporary%20License-2865E0?style=for-the-badge&logo=rocket&logoColor=white)](https://purchase.groupdocs.com/temp-license/100078)

## Introduction

`compare-encrypted-pdf-and-word-documents-dotnet` is a runnable .NET 8 console
demo that opens two differently-encrypted documents, diffs them, and decides what
password the comparison result carries. It covers an encrypted PDF pair and an
encrypted DOCX pair with GroupDocs.Comparison for .NET, and ships the four
protected files it runs against, so `dotnet run` works on a fresh clone.

The four documents in `documents/` are a mock supply agreement. The source files
open with `1234`, the targets with `4321` — two different passwords on purpose,
because a single shared password hides the detail that each document is unlocked
by its own `LoadOptions` instance.

## Use Case Scenarios

This repository addresses the following use cases:

- Contract review: Two revisions of an agreement arrive encrypted from
  opposing counsel, each with its own password, and a reviewer needs one
  marked-up file showing what moved.
- Audit trails on locked exports: A reporting system emits password-protected
  PDFs per period; a diff of consecutive periods has to stay encrypted at rest.
- Reviewer hand-off without password disclosure: The comparison result goes
  to a wider group, so it needs a new password rather than either original.
- Diagnosing a failure that arrives late: An encrypted file is loaded without
  a password and the exception surfaces somewhere unexpected.

## The Problem

Document comparison examples almost always start from plaintext files. Real
documents are frequently encrypted — exported from a DMS, received from a
counterparty, or protected to satisfy a retention rule — and the moment a
password is involved, three separate questions appear that the plaintext path
never raises.

The first is *where* the password goes. A `Comparer` holds one source and any
number of targets, and each document carries its own protection, so one password
field somewhere global cannot express the real situation. The second is what
happens to the output: two encrypted inputs do not imply an encrypted result, and
GroupDocs.Comparison will write a completely unprotected comparison of two locked
files unless it is told otherwise. The third is timing. The failure for a missing
password does not arrive where most developers put their `try`.

### Common Challenges

- ❌ Passing one `LoadOptions` to the constructor and assuming it covers the targets
- ❌ Comparing two encrypted files and shipping an unencrypted result by accident
- ❌ Wrapping `new Comparer(...)` in a `try/catch` that never fires
- ❌ Writing `ComparisonDisplayMode.Inline` unqualified and hitting a compile error

## The Solution

GroupDocs.Comparison for .NET keeps protection entirely in the loading layer.
`LoadOptions.Password` is a plain `string` property that behaves the same for
PDF, DOCX, XLSX and PPTX, so the comparison options stay fully available on
encrypted input. Key capabilities include:

✅ **Per-document passwords** – a separate `LoadOptions` for the source and for
every target, passed to the constructor and to each `Add` call

✅ **Format-agnostic unlocking** – identical loading code for the PDF pair and
the DOCX pair; only the options class differs

✅ **Result protection you choose** – `PasswordSaveOption` selects `None`,
`Source`, `Target` or `User` for the output file

✅ **A reviewer password** – `PasswordSaveOption.User` plus
`SaveOptions.Password` protects the result without revealing either input password

✅ **Format-specific display modes** – `PdfCompareOptions` offers Inline,
SideBySide and Interleaved; `WordCompareOptions` writes real Word revisions

## When should I use this demo?

Use it when the documents you compare are encrypted and you need the result to be
predictable rather than surprising. It answers three questions directly: which
object carries each password, what protects the output file, and when a missing
password actually throws. If your inputs are plaintext, the standard comparison
examples are a better starting point — nothing here applies.

## Implementation Workflow

Here's a typical workflow for comparing protected documents:

1. **Create the source `LoadOptions`**: set `Password` to the source document's
   password and pass it to the `Comparer` constructor.
2. **Create one `LoadOptions` per target**: pass each to its own `Add` call —
   constructor options do not reach the targets.
3. **Pick the options class for the format**: `PdfCompareOptions` or
   `WordCompareOptions`, both deriving from `CompareOptions`.
4. **Decide what protects the result**: set `PasswordSaveOption`; add
   `SaveOptions.Password` when choosing `User`.
5. **Call `Compare` inside the `try`**: this is where documents are actually
   opened, and where a missing or wrong password throws.

## Requirements

To use these examples, you'll need:

- `.NET 8.0 SDK`: the project targets `net8.0`; `dotnet --version` should
  report 8.0 or later
- `GroupDocs.Comparison 26.9.0`: restored automatically from NuGet on first
  build, no manual download
- A licence (optional): unlicensed runs work but watermark the output —
  request a [free temporary licence](https://purchase.groupdocs.com/temp-license/100078)
  and point `licensePath` at the `.lic` file

## Project Structure

```
compare-encrypted-pdf-and-word-documents-dotnet/
│
├── PasswordProtectedComparisonDemo.csproj
├── Program.cs
├── README.md
└── documents/
    ├── source.pdf
    ├── target.pdf
    ├── source.docx
    └── target.docx
```

**File Organization:**
- `PasswordProtectedComparisonDemo.csproj` – targets `net8.0`, references
  GroupDocs.Comparison 26.9.0, copies `documents/` to the output folder
- `Program.cs` – all five demonstrations, one documented method each
- `documents/source.pdf`, `documents/source.docx` – the "before" revision,
  encrypted with `1234`
- `documents/target.pdf`, `documents/target.docx` – the "after" revision,
  encrypted with `4321`

Running the demo creates a `Result/` folder holding the four comparison outputs.

## Practical Examples

### Use Case: Comparing an encrypted PDF pair inline

**When to Use:** The reviewer wants one file with the changes merged into the
text, and the result may stay as protected as the originals were.

Each document gets its own `LoadOptions`. `PasswordSaveOption.Source` reuses the
source password on the output, so the result opens with `1234` instead of being
written unprotected.

```csharp
var options = new PdfCompareOptions
{
    DisplayMode = PdfCompareOptions.ComparisonDisplayMode.Inline,
    PasswordSaveOption = PasswordSaveOption.Source
};

using var comparer = new Comparer(sourcePath,
    new LoadOptions { Password = SourcePassword });
comparer.Add(targetPath, new LoadOptions { Password = TargetPassword });
comparer.Compare(outputPath, options);
```

**What This Solves:** Two documents with different passwords produce a single
encrypted diff. The default `PasswordSaveOption` is `None`, which silently turns
two encrypted inputs into one unprotected output — naming `Source` prevents that.

**Real-World Application:** Contract revisions exchanged between firms, where the
marked-up copy must not be less protected than the documents it came from.

### Use Case: The same pair rendered side by side

**When to Use:** Reviewers want to read the original and the revision in parallel
columns rather than following inline markup.

Only `DisplayMode` changes. The loading code is identical, which is the point —
protection is handled by `LoadOptions`, so every comparison option remains
available on encrypted input.

```csharp
var options = new PdfCompareOptions
{
    DisplayMode = PdfCompareOptions.ComparisonDisplayMode.SideBySide,
    PasswordSaveOption = PasswordSaveOption.Source
};

using var comparer = new Comparer(sourcePath,
    new LoadOptions { Password = SourcePassword });
comparer.Add(targetPath, new LoadOptions { Password = TargetPassword });
comparer.Compare(outputPath, options);
```

**What This Solves:** `ComparisonDisplayMode` is nested inside
`PdfCompareOptions`, and `WordCompareOptions` declares an enum of the same name
with different values. The qualified form compiles; the bare name does not.

**Real-World Application:** Side-by-side output suits print review and
page-by-page sign-off, where inline markup is hard to read on a long table.

### Use Case: Encrypted Word documents as tracked revisions

**When to Use:** The reviewer works in Word and wants to accept or reject each
change individually.

The loading code here is character-for-character what the PDF methods use,
because `LoadOptions.Password` is format-agnostic. `WordCompareOptions` adds
`ComparisonDisplayMode.Revisions`, which records differences as Word revisions
rather than baking markup into the text.

```csharp
var options = new WordCompareOptions
{
    DisplayMode = WordCompareOptions.ComparisonDisplayMode.Revisions,
    PasswordSaveOption = PasswordSaveOption.Source
};

using var comparer = new Comparer(sourcePath,
    new LoadOptions { Password = SourcePassword });
comparer.Add(targetPath, new LoadOptions { Password = TargetPassword });
comparer.Compare(outputPath, options);
```

**What This Solves:** One unlocking pattern covers every supported format, so
adding encrypted DOCX support to code that already handles encrypted PDFs needs
no new loading logic.

**Real-World Application:** Legal and HR workflows where the reviewed document
continues through Word's own revision tooling after the comparison.

### Use Case: Giving the result its own password

**When to Use:** The comparison goes to people who should not receive either
original password.

`PasswordSaveOption.User` tells GroupDocs.Comparison to ignore both input
passwords and take the one from `SaveOptions.Password`. Both option objects go
into the three-argument `Compare` overload.

```csharp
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
```

**What This Solves:** Setting `SaveOptions.Password` on its own changes nothing —
the `PasswordSaveOption` enum is what activates the save-side password. The
result from this method opens with `5678` and rejects `1234`.

**Real-World Application:** Distributing a diff to an audit team or a client
contact while the source documents keep their original protection.

### Use Case: Finding out when a missing password really fails

**When to Use:** Read this one before writing error handling, because the timing
is not where most people expect it.

Constructing a `Comparer` over an encrypted file with no `LoadOptions` succeeds.
So does `Add`. Both merely record paths. Only `Compare` opens the documents, and
that is where `PasswordProtectedFileException` is thrown.

```csharp
try
{
    using var comparer = new Comparer(sourcePath);
    Console.WriteLine("    constructor:  accepted the encrypted source");

    comparer.Add(targetPath);
    Console.WriteLine("    Add(target):  accepted the encrypted target");

    comparer.Compare(Path.Combine(Path.GetTempPath(), "unreachable.pdf"));
}
catch (Exception ex)
{
    Console.WriteLine($"    Compare():    threw {ex.GetType().Name}");
    Console.WriteLine($"                  {FirstLine(ex.Message)}");
}
```

**What This Solves:** A `try/catch` wrapped around construction alone never sees
the problem. The same deferral hides a *wrong* password: an incorrect string is
accepted by the constructor without complaint and fails identically at `Compare`.

**Real-World Application:** Validating user-supplied passwords in a batch
pipeline, where "did this password work?" has to be answered at the comparison
call rather than at load time.

## Benefits

By using GroupDocs.Comparison for .NET to compare protected documents, you gain:

- One pattern for every format. The same `LoadOptions.Password` unlocks PDF,
  DOCX, XLSX and PPTX, so format support costs no extra loading code.
- Explicit control of result protection. Four `PasswordSaveOption` values
  cover leaving the output open, reusing an input password, or issuing a new one.
- No decryption step. Files are opened in place; nothing writes a plaintext
  intermediate copy to disk.
- Full comparison features on encrypted input. Display modes, summary pages
  and style detection behave exactly as they do for plaintext documents.
- A reproducible starting point. The four protected files are committed, so
  the demo runs identically for anyone who clones it.

## Related Use Cases and Resources

If you're comparing encrypted documents or hardening a comparison pipeline,
these resources will help you:

* **Load Password-Protected Documents with LoadOptions.Password** – The reference
  page for per-document passwords, covering both path and stream overloads:
  [Read the article →](https://docs.groupdocs.com/comparison/net/load-password-protected-documents/)

* **Compare More Than Two Password-Protected Documents** – Extends the pattern to
  multiple encrypted targets, available for Word and presentation formats:
  [Read the article →](https://docs.groupdocs.com/comparison/net/compare-multiple-documents-protected-by-password/)

* **Set a Password on the Comparison Result Document** – How `PasswordSaveOption`
  and `SaveOptions.Password` work together to protect the output:
  [Read the article →](https://docs.groupdocs.com/comparison/net/set-password-for-output-document/)

* **Compare Password Protected PDF Documents in Java** – The same scenario on the
  Java binding, useful when a team runs both stacks:
  [Read the article →](https://blog.groupdocs.com/comparison/compare-protected-pdf-documents-using-java/)

* **Compare PDF Documents in C#: Inline, Side-by-Side, and Interleaved Modes** – A
  closer look at the three PDF display modes used above:
  [Read the article →](https://blog.groupdocs.com/comparison/compare-pdf-documents/)

* **Control External Resource Loading During Comparison** – Another
  `LoadOptions`-driven safeguard, for documents that reference remote content:
  [Read the article →](https://blog.groupdocs.com/comparison/configuring-external-resource-loading-net/)

## Keywords

`groupdocs comparison`, `compare password protected pdf`, `compare encrypted
documents`, `LoadOptions.Password`, `PasswordSaveOption`, `SaveOptions.Password`,
`PdfCompareOptions`, `WordCompareOptions`, `PasswordProtectedFileException`,
`encrypted docx comparison`, `protected document comparison`, `compare locked
files`, `document comparison c#`, `dotnet document diff`, `pdf diff csharp`,
`word revisions comparison`, `inline comparison mode`, `side by side comparison`,
`encrypted pdf diff`, `document review workflow`, `net8 console demo`

**Ready to get started?** [View Documentation](https://docs.groupdocs.com/comparison/net/) | [Get Support](https://forum.groupdocs.com/c/comparison/12) | [Request License](https://purchase.groupdocs.com/temp-license/100078)
