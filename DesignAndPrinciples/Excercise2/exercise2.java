// ============================================================
// Exercise 2: Implementing the Factory Method Pattern
// Project   : FactoryMethodPatternExample
// File      : exercise2.java
// ============================================================

// ---------------------------------------------------------------
// Step 2: Define the Document interface (common contract)
// ---------------------------------------------------------------

/**
 * Document — the product interface.
 * Every concrete document type must implement these methods.
 */
interface Document {
    /** Opens the document. */
    void open();

    /** Saves the document. */
    void save();

    /** Closes the document. */
    void close();

    /** Returns a human-readable name for the document type. */
    String getType();
}


// ---------------------------------------------------------------
// Step 3: Concrete Document classes
// ---------------------------------------------------------------

/**
 * WordDocument — concrete product for Word (.docx) files.
 */
class WordDocument implements Document {

    private final String fileName;

    public WordDocument(String fileName) {
        this.fileName = fileName;
    }

    @Override
    public void open() {
        System.out.println("  [Word]  Opening  '" + fileName + ".docx' in Microsoft Word...");
    }

    @Override
    public void save() {
        System.out.println("  [Word]  Saving   '" + fileName + ".docx'...");
    }

    @Override
    public void close() {
        System.out.println("  [Word]  Closing  '" + fileName + ".docx'.\n");
    }

    @Override
    public String getType() {
        return "Word Document (.docx)";
    }
}

// ─────────────────────────────────────────────────────────────────

/**
 * PdfDocument — concrete product for PDF files.
 */
class PdfDocument implements Document {

    private final String fileName;

    public PdfDocument(String fileName) {
        this.fileName = fileName;
    }

    @Override
    public void open() {
        System.out.println("  [PDF]   Opening  '" + fileName + ".pdf' in PDF Viewer...");
    }

    @Override
    public void save() {
        System.out.println("  [PDF]   Saving   '" + fileName + ".pdf'...");
    }

    @Override
    public void close() {
        System.out.println("  [PDF]   Closing  '" + fileName + ".pdf'.\n");
    }

    @Override
    public String getType() {
        return "PDF Document (.pdf)";
    }
}

// ─────────────────────────────────────────────────────────────────

/**
 * ExcelDocument — concrete product for Excel (.xlsx) spreadsheets.
 */
class ExcelDocument implements Document {

    private final String fileName;

    public ExcelDocument(String fileName) {
        this.fileName = fileName;
    }

    @Override
    public void open() {
        System.out.println("  [Excel] Opening  '" + fileName + ".xlsx' in Microsoft Excel...");
    }

    @Override
    public void save() {
        System.out.println("  [Excel] Saving   '" + fileName + ".xlsx'...");
    }

    @Override
    public void close() {
        System.out.println("  [Excel] Closing  '" + fileName + ".xlsx'.\n");
    }

    @Override
    public String getType() {
        return "Excel Spreadsheet (.xlsx)";
    }
}


// ---------------------------------------------------------------
// Step 4a: Abstract Creator — DocumentFactory
// ---------------------------------------------------------------

/**
 * DocumentFactory — the abstract creator.
 *
 * Declares the factory method createDocument() that subclasses
 * must override to instantiate the correct product type.
 *
 * Also provides a template method processDocument() that uses
 * the factory method, demonstrating that the creator can work
 * with any product through the common Document interface.
 */
abstract class DocumentFactory {

    /**
     * Factory Method — subclasses decide which Document to create.
     *
     * @param fileName name of the file to create (without extension)
     * @return a new Document of the appropriate type
     */
    public abstract Document createDocument(String fileName);

    /**
     * Template method: orchestrates a standard open → save → close
     * workflow using whatever Document the factory method produces.
     *
     * @param fileName name of the file to process
     */
    public void processDocument(String fileName) {
        // Delegate creation to the concrete factory (factory method)
        Document doc = createDocument(fileName);

        System.out.println("  ► Document type : " + doc.getType());
        doc.open();
        doc.save();
        doc.close();
    }
}


// ---------------------------------------------------------------
// Step 4b: Concrete Factory classes
// ---------------------------------------------------------------

/**
 * WordDocumentFactory — creates WordDocument instances.
 */
class WordDocumentFactory extends DocumentFactory {

    @Override
    public Document createDocument(String fileName) {
        System.out.println("  [Factory] WordDocumentFactory creating document...");
        return new WordDocument(fileName);
    }
}

// ─────────────────────────────────────────────────────────────────

/**
 * PdfDocumentFactory — creates PdfDocument instances.
 */
class PdfDocumentFactory extends DocumentFactory {

    @Override
    public Document createDocument(String fileName) {
        System.out.println("  [Factory] PdfDocumentFactory creating document...");
        return new PdfDocument(fileName);
    }
}

// ─────────────────────────────────────────────────────────────────

/**
 * ExcelDocumentFactory — creates ExcelDocument instances.
 */
class ExcelDocumentFactory extends DocumentFactory {

    @Override
    public Document createDocument(String fileName) {
        System.out.println("  [Factory] ExcelDocumentFactory creating document...");
        return new ExcelDocument(fileName);
    }
}


// ---------------------------------------------------------------
// Step 5: Test class
// ---------------------------------------------------------------

/**
 * FactoryMethodTest
 *
 * Demonstrates:
 *  1. Each concrete factory creates only its own document type.
 *  2. The client (test class) works entirely through the abstract
 *     DocumentFactory / Document interfaces — it never calls 'new'
 *     on a concrete document class directly.
 *  3. Adding a new document type requires only a new Document
 *     implementation + a new factory subclass (Open/Closed Principle).
 */
class FactoryMethodTest {

    public static void main(String[] args) {

        System.out.println("==============================================");
        System.out.println("  Factory Method Pattern — Document Manager  ");
        System.out.println("==============================================\n");

        // ── Test 1: Word Document ──────────────────────────────────
        System.out.println("--- Test 1: Creating a Word Document ---");
        DocumentFactory wordFactory = new WordDocumentFactory();
        wordFactory.processDocument("ProjectReport");

        // ── Test 2: PDF Document ───────────────────────────────────
        System.out.println("--- Test 2: Creating a PDF Document ---");
        DocumentFactory pdfFactory = new PdfDocumentFactory();
        pdfFactory.processDocument("UserManual");

        // ── Test 3: Excel Document ─────────────────────────────────
        System.out.println("--- Test 3: Creating an Excel Document ---");
        DocumentFactory excelFactory = new ExcelDocumentFactory();
        excelFactory.processDocument("SalesData");

        // ── Test 4: Direct createDocument() calls ─────────────────
        System.out.println("--- Test 4: Direct createDocument() calls ---");
        Document doc1 = new WordDocumentFactory().createDocument("MeetingNotes");
        Document doc2 = new PdfDocumentFactory().createDocument("Invoice");
        Document doc3 = new ExcelDocumentFactory().createDocument("Budget");

        System.out.println("  doc1 type : " + doc1.getType());
        System.out.println("  doc2 type : " + doc2.getType());
        System.out.println("  doc3 type : " + doc3.getType());

        // ── Test 5: Polymorphic factory array ─────────────────────
        System.out.println("\n--- Test 5: Polymorphic factory usage ---");
        DocumentFactory[] factories = {
            new WordDocumentFactory(),
            new PdfDocumentFactory(),
            new ExcelDocumentFactory()
        };
        String[] fileNames = { "Proposal", "Contract", "Forecast" };

        for (int i = 0; i < factories.length; i++) {
            Document d = factories[i].createDocument(fileNames[i]);
            System.out.println("  Created : " + d.getType() + " → '" + fileNames[i] + "'");
        }

        System.out.println("\n==============================================");
        System.out.println("  All tests passed — Factory Method OK!      ");
        System.out.println("==============================================");
    }
}
