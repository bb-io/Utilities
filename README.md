# Utilities

Blackbird is the automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

The Utilities provide generic utility Actions and Events that can come in useful in any Bird. It includes Utilities for text, dates, files, Actions for specific file formats, and you can even use it to scrape web pages.
You do not need to create a connection to use Utilities. Instead, you can find Utilities at the top level menu when adding a new item in your Bird.

## Actions

### Dates

- **Generate date** generates the date and time at the moment of _execution_. Optionally, you can add or subtract days, hours and minutes. Useful for setting deadlines in the future or for generating time intervals for querying data. Optionally, you can also add your own value for date. The new generated date will be relative to this date. When a timezone is selected, the current day, business days/hours and 'Set time' are calculated in that timezone (including daylight saving time); otherwise UTC is used. The result is always returned in UTC.
- **Format date** takes a date and formats it into a human readable string. The selectable format documentation can be found [here](https://ss64.com/ps/syntax-dateformats.html). Optionally a culture (locale) can be added as well.
- **Get date difference** returns the difference between the two inputted days in total seconds, minutes, hours and days.
- **Convert text to date** Converts text input to date. Optionally a culture (locale) can be specified. If timezone is not specified, UTC is used.
- **Get first day of previous month** Generates a date corresponding to the first day of the previous month.
- **Get last day of previous month** Generates a date corresponding to the last day of the previous month.

### Files

- **Pseudolocalize files** converts files supported by Blackbird Filters to XLIFF 2.2, generating bracketed, accented targets from source text and replacing digits with `9`. **States to pseudolocalize** defaults to Initial or empty; existing states and unselected targets are preserved. Inline codes, non-translatable content, brace placeholders (including nested expressions), and supported printf placeholders are preserved; the printf space flag is excluded so text such as `50% off` is pseudolocalized. Optional **Expansion percentage** accepts integers from 0 to 1000 and adds `~` padding based on translatable source character count, excluding placeholders and codes; defaults to 0. Each file is downloaded, processed, uploaded, and released before the next file is downloaded. Output contains one file reference per input in the same order. Processing stops at the first error; earlier uploads remain.
- **Get file character count** returns number of characters in the file (supported file types: doc, docx, txt, pdf).
- **Get file word count** returns number of words in the file (supported file types include doc, docx, txt, pdf, html, and XLIFF). For XLIFF files, source text is counted, inline placeholders are excluded, and segments can optionally be filtered by status.
- **Get files word count** returns number of words in the files. For XLIFF files, source text is counted, inline placeholders are excluded, and segments can optionally be filtered by status.
- **Get file name information** returns the name of a file, with or without extension, and the extension.
- **Change file name** takes a file and a text input. The filename (without extension) is renamed and the file is returned as output.
- **Sanitize file name** removes any defined characters from a file name (without extension).
- **Get file size** returns the size of a file in bytes.
- **Change file encoding** changes a text file to UTF-8 without BOM, UTF-8 with BOM, or UTF-16LE with BOM, preserving its text, line endings, name, and extension. Target encoding is required. Source encoding is optional: when omitted, encoding is detected from BOM or defaults to UTF-8. Invalid input bytes and conflicting source encoding/BOM produce an error. Use only with text files; embedded encoding declarations in XML, HTML, or PO content are not updated.
- **Replace using Regex in document** works only with text based files (txt, html, etc.). This action is similar to 'Replace using Regex' but works with files.
- **Replace multiple Regex patterns in document** works only with text based files (txt, html, etc.). This action is similar to 'Replace multiple Regex patterns' but works with files.
- **Extract using Regex from document** extract text from a document using Regex. This works only with text based files (txt, html, etc.) and is similar to 'Extract using Regex' but works with files.
- **Extract many using Regex from document** Extract multiple text matches from a document using regular expressiosn. Works only with text-based files (txt, html, etc).
- **Unzip files** takes a ZIP archive and extracts the files inside into multiple files in Blackbird.
- **Parse COTI file** reads every project manifest in a COTI package and returns its source and target languages, translation files, packaged reference files, and parallel archive-path lists. The flat file and path outputs can be mapped directly into Assemble COTI file; detailed project, language, and manifest metadata is returned separately.
- **Assemble COTI file** replaces translation files in an original COTI package using a positionally matched list of original archive paths, and returns a partial-delivery package containing only the projects for which every declared translation file was supplied. Manifests, reference files, and other project content are preserved.
- **Compare file contents** returns whether the content of the given files are equal or not.
- **Concatenate text files** concatenates multiple text files into one file.
- **Convert docx to html** converts docx file into html
- **Zip files** takes multiple files and compresses them into a ZIP archive.
- **Count file pages** Counts pages in PDF and DOCX files and returns total page count.
- **Convert HTML file to DOCX**

### PO files

- **Copy PO keys to translations** Copy source keys into their translations while preserving the rest of the file. For plural entries, the first translation uses the singular source and subsequent translations use the plural source.
- **Get PO header** Output the value of a named header from a PO file. Header names are matched without case; a missing header causes an error.
- **Set PO header** Update a named header or append it after the existing headers if it is missing. Output the modified PO file and all headers as name and value pairs. Header names are matched without case, and the value must be a single line. For example, copy the value of `Plural-Forms` into `Blackbird-Target-Plural-Forms-fr` to set a French target plural rule.

### TBX files
- **Reduce multilingual glossary to bilingual** Convert a multilingual TBX file to bilingual by keeping only the specified language pair.

### XLIFF files

- **Get locales** Gets the source and target locales from an XLIFF file.
- **Replace XLIFF source with target** Swap `source` and `target` contents, exchange language attributes, and optionally remove target elements or set a new target language.
- **Convert HTML to XLIFF** Convert HTML file to XLIFF 1.2 format
- **Convert XLIFF to HTML** Convert XLIFF file (version 1.2) to HTML file
- **Add context notes to XLIFF** Add final segments as notes to translated segments in an XLIFF file. When only translated segments are imported into a CAT tool, the source of each segment remains available to reviewers.
- **Move XLIFF content to notes** Move selected element text or attribute values into XLIFF notes.
- **Copy source to target in XLIFF** Copy source text to target text for all segments in an XLIFF file.
- **Convert XLIFF to CSV** Convert XLIFF file to CSV file.
- **Extract context notes from XLIFF** Get notes for each segment.
- **Check character limits** Checks target text against XLIFF character limits using Unicode grapheme length.
- **Remove segments from XLIFF** Remove segments unless they match all enabled state, empty-target, quality-score, and changed-after filters. By default, all segments and the file skeleton are removed; empty unit containers are also removed. The resulting XLIFF cannot be merged back into a target file.
- **Apply XLIFF target translations** Apply target translations from one XLIFF file to another by matching unit and segment IDs. Segments without IDs are matched by exact source content. When a translation segment ID has no match, anonymous target segments can also match by exact source content. The updated target file and warnings for skipped translations are provided as output.
    Advanced settings:
  - **Segment states**: Only copy translations in one or more selected states from the translations XLIFF file: Initial or empty, Translated, Reviewed, or Final. Leave empty to copy all states. Segments without a state are treated as initial; destination segment states are preserved.
  - **Copy provenance metadata**: Copy unit-level translation and review provenance from matched units. Disabled by default.
  - **Copy quality data**: Copy unit-level quality ratings from matched units. Disabled by default.
- **Translate XLIFF file from translation memory** Apply exact source matches from a TMX translation memory to XLIFF targets. Source and target languages default to the XLIFF locales, compatible inline tags are preserved, and ambiguous or incompatible matches are reported as warnings.
    Advanced settings:
  - **Ignore source case**: Match XLIFF and TMX sources without considering letter case. Disabled by default.
- **Set XLIFF locales** Set source or target locales in an XLIFF file. Other file types supported by Blackbird Filters are converted to XLIFF 2.2. Existing XLIFF versions are preserved.
- **Replace in targets via regex** Replace visible text in targets, sources, or both while preserving inline codes. Defaults to targets only. Optionally restrict replacement by segment state or a regular expression matched against the complete visible target.
    Advanced settings:
  - **Replace in**: Choose **Target only (default)**, **Source only**, or **Both target and source**.
  - **Replacement**: Replacement text. Leave empty to remove matching text.
  - **Target match pattern**: Process only segments whose complete visible target text matches this regular expression, including when replacing source text.
  - **Segment states**: Process only segments in selected interoperable states.
  - **Output file format**: Output the original format by default, or output XLIFF 1.2 or XLIFF 2.2.

### XML files

- **Bump version string** Bump version string.
- **Get XML file property** Get XML file property.
- **Change XML file property** Change XML file property.
- **Replace XLIFF source with target** Replace XLIFF source with target.

### CSV files

- **Remove CSV rows** Remove the selected rows from a CSV file. The first row is indexed 0.
- **Filter CSV rows** Remove the rows from a CSV file that don't meet a column condition.
- **Remove CSV columns** Remove the selected columns from a CSV file. The first column is indexed 0.
- **Redefine CSV columns** Rearrange the columns of a CSV file according to the specified order. 0 being the first column. A value of [1, 1, 2] would indicate that there are 3 columns in the new CSV file. The first two columns would have the value of the original column 1, the third column would have original column 2.
- **Apply regex to CSV column** Apply a regex pattern to a specified column in the CSV file.
- **Apply regex to CSV row** Apply a regex pattern to a specified row in the CSV file.
- **Add CSV row** Add a new row at the specified row index to the CSV file. If no index is specified, the new row will be added after the last one.
- **Get CSV rows** Read a CSV file and return its rows, where each row is a list of cell values.
- **Get CSV column values** Retrieve all values from a specified column in the CSV file.

### XLSX files (spreadsheets)

- **Redefine spreadsheet columns** Rearrange the columns of a spreadsheet file according to the specified order.
- **Remove spreadsheet rows by indexes** Remove the selected rows from a spreadsheet file.
- **Remove spreadsheet columns by indexes** Remove the selected columns from a spreadsheet file.
- **Remove spreadsheet rows by condition** Remove the rows that meet the condition in the specfied column index.
- **Replace using Regex in a spreadsheet row** Apply a regular expression and replace patternt to a spreadsheet row.
- **Replace using Regex in a spreadsheet column** Apply a regular expression and replace patternt to a spreadsheet column.
- **Replace multiple using Regex in spreadsheet columns** Apply multiple regular expressions and their corresponding replacements to multiple spreadsheet columns
- **Insert row to a spreadsheet** Insert a new row at the given index in a spreadsheet.
- **Insert empty rows to a spreadsheet** Insert empty rows at the given indexes in a spreadsheet.
- **Group rows by column value in spreadsheet** Reads a spreadsheet and groups its rows based on a specific column's value.
- **Get column values from spreadsheet** Returns all values from a specific column in a spreadsheet.

### Texts

- **Remove HTML tags** Converts HTML text or an HTML document to plain text while preserving readable spacing and line breaks.
- **Count characters in text** returns number of chracters in text.
- **Count words in text** returns number of words in text.
- **Sanitize text** removes any defined characters from a text.
- **Extract using Regex** returns the first match from the provided text using a Regular Expression as input.
- **Extract many using Regex** returns all matches from the provided text using a Regular Expression as input.
- **Replace using Regex** use Regular Expressions to search and replace within text.
- **Replace multiple Regex patterns** use Regular Expressions to search and replace multiple patterns within text.
- **Convert text to document** Convert text to txt, html, json, csv, doc or docx document.
- **Convert document to text** Extracts document's text. Document must be in docx/doc, pdf or txt format.
- **Calculate BLEU Score** Metric used to evaluate the quality of machine-translated text by comparing it to a referenced text.
- **Split string into array** Splits a string into an array using the specified delimiter.
- **Split string by newlines into array** Splits a string into an array using newlines as delimiters. Removes any empty or whitespace only lines from the resulting array.
- **Split text into chunks of specific length** Returns an array of pieces from the original text based on the max length and without breaking words.
- **Count words in texts** Returns number of words in text from array. 
- **Convert text to lower case** Returns the lower case version of the input text
- **Convert text to upper case** Returns the upper case version of the input text
- **Generate random text** Returns a random text of variable length and characters used. Default length is 10 and default characters are A-Z, a-z and 0-9.
- **Compare texts** compares texts
- **Convert text to boolean** converts text to boolean
- **Convert boolean to text** converts boolean to text


### JSON

- **Get JSON property value** Get JSON property value.
- **Change JSON property value** Changes the JSON property value.
- **Get JSON array property values** Returns all elements under a JSON array property as text list


### Arrays

- **Array contains** checks if an array contains a certain entry.
- **Deduplicate Array** Returns only unique elements.
- **Array count** counts the number of elements in an array.
- **Remove entry from array** returns the array without the specified entry.
- **Get first entry from array** returns the first element in the array.
- **Get last entry from array** returns the last element in the array.
- **Get entry by position** returns the element in the specified position within the array. Initial position is 1, positions outside the array bounds (less than 1 or greater than the array length) return an empty string.
- **Find element position in array** Returns the 1-based position of the first matching element in the array, or empty if not found. Case sensitive by default.
- **Retain specified entries in array** returns the original array without the entries that were not present in the provided control group (entries to keep). The input can only be an array
- **Array intersection** returns the intersection of two input arrays (returns the elements contained in both arrays).
- **Combine two arrays** Combines two arrays of the same length into an array of objects, pairing elements by position into First value and Second value properties. Throws an error if the arrays have different lengths.
- **Extract matches from array using Regex** Extracts all matches from each string in the input array using the provided Regular Expression and returns them as a single array of matches.
- **Find maximum value** Returns the maximum value in the array.
- **Find matching text value in array** Returns the entire first array element containing a regex match. Partial matches are accepted: for example, `\d+` matches `abc123` and returns `abc123`. Use `\A(?:pattern)\z` when the entire element must match. Supports optional regex flags and returns empty text when no element matches.


### Numbers

- **Generate Range** Generate a range by providing start and end numbers.
- **Convert text to number** Change the type of data
- **Convert text to numbers** Converts a list of numeric strings into a list of numbers. Throws an exception if any value is not a valid number.

### Scraping

- **Extract web page content** Get raw and unformatted content from a URL as text.
- **Extract HTML content** Get raw and unformatted content from an HTML file.

### Context

- **Get flight context** allows you to get context data from the flight. This includes Flight ID and URL, Bird ID and name and Nest ID and name.

## Events

### Rss

- **On time interval passed** triggers consistently when the configured time interval elapses. Can be used as an alternative to a scheduled trigger.
- **On RSS feed changed** triggers when specified RSS feed received new updates.

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
