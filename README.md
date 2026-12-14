# Educational Tools

Classroom tools that run in a web browser. Each one is a single HTML file: open it in Chrome, with nothing to install.

## Educational Resources Tool (`test-builder.html`)

**Use it online:** https://sjames91.github.io/educational-tools/test-builder.html

Build exams, worksheets and project documents, then print them or give them to students online. (It was called Test Builder; the file name stays the same so links keep working.)

- **Question types:** multiple choice, select all, true or false, short answer, written response, matching, ordering, labeling a diagram, two-part, number answers, sorting, dropdowns, selecting words, graphing, clicking on a picture, drawing, spoken answers
- **Printing:** PDF test and answer key, a large-print layout, and a braille-ready file for BrailleBlaster
- **Accommodations:** read aloud, speech to text, spell check on or off, word prediction, translations, word bank, reading guide, text size and color settings, and extra versions with their own accommodations
- **Word prediction:** suggests the word being typed and the next word, using your own word list and the test's own words first (never the answer key), and finds words spelled by sound ("fotosinthesis" finds "photosynthesis")
- **Exam types:** exam, practice exam and study guide, made from the same questions
- **Giving it to students:** a page for your website, a single file to upload, or proctored on one computer. Students turn in by downloading a submission file.
- **Checking:** automatic scoring where possible, hand grading for the rest, a zip of submissions (such as a Google Classroom folder), and a spreadsheet of grades
- **Privacy:** turned-in work is encrypted so only your teacher copy can open it, and exam copies don't contain the answer key
- **Building:** forms (versions) with their own options, sections as tabs, collapsible questions, paper and digital previews, a word bank that can fill itself from matching questions, a dictionary or Chrome's built-in AI, undo and redo (Ctrl+Z, Ctrl+Y), and a recycle bin
- **Writing tool:** a simple writing page to hand to students, with read aloud, speech to text, word prediction, spell check, a reading guide, translation and reading each letter as it's typed. It saves a Word file that opens in Google Docs.

Status: V0.1, still being refined.

## License

The code is MIT. See [LICENSE](LICENSE).

`test-builder.html` also carries three blocks with their own terms. Each one is a separate `<script>` block with its notice inside, and a copy is kept in this repo:

| Block in the HTML | Copy in the repo | What it is | License |
|---|---|---|---|
| `tbDM` | (inlined code) | Double Metaphone, by Titus Wormer | MIT |
| `tbWords` | [words/common-words.txt](words/common-words.txt) | Common-words list: Dolch sight words and SCOWL by Kevin Atkinson | Dolch: public domain. SCOWL: permissive, its notice ([words/SCOWL-LICENSE.txt](words/SCOWL-LICENSE.txt)) must stay with it |
| `tbNext` | [words/next-words.txt](words/next-words.txt) | Next-word table counted from Simple English Wikipedia | **CC BY-SA 4.0** (share-alike). If you copy or change it, keep that license and the credit to Wikipedia contributors |

The tool that builds the next-word table, [tools/NextWord.cs](tools/NextWord.cs), is MIT.
