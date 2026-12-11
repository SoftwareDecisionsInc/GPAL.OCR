# GPAL.OCR

Text reading for [GPAL](https://gpal.sditx.com/), the Generally Positive Automation Library.

GPAL.OCR reads the text of a picture file, every page of a TIFF scan, a picture GPAL.PDF drew, a browser or
application element, or a part of the screen. The text comes back as plain text, or as a table of rows and
cells when the picture is a table. The reading itself lives in this package, with Tesseract, so GPAL carries
none of its weight unless a workflow needs it.

## Use

Add the package, then register it once at startup, before the first GPAL.OCR:

```csharp
using GenerallyPositive;
using GenerallyPositive.OCR;

GPALOCR.Register();

string text = null;
GPAL.OCR
    .WithInput((GPALFile)@"C:\scans\letter.png")
    .SaveTo(ref text);
```

Without it, GPAL.OCR reads nothing and GPAL publishes an error saying the package is needed.

## Languages

English is included. Spanish, French and German read once Tesseract's trained data for them, such as
spa.traineddata, is in the tessdata folder beside the program. The files are at
https://github.com/tesseract-ocr/tessdata

## Requirements

- Windows, on .NET 10 (target net10.0-windows) or .NET Framework 4.8
- A 32-bit or 64-bit process: Tesseract ships both
- GPAL, installed with this package

Documentation: https://gpal.sditx.com/docs/concepts
