// ============================================================
// Exercise 2: E-commerce Platform Search Function
// Project   : EcommercePlatformSearch
// File      : exercise2.java
// ============================================================

// ---------------------------------------------------------------
// Step 1: Big O Notation -- explained via comments
// ---------------------------------------------------------------
/*
 * ==============================================================
 * BIG O NOTATION -- OVERVIEW
 * ==============================================================
 *
 * Big O notation describes HOW the runtime (or memory) of an
 * algorithm GROWS relative to the size of its input (n).
 * It focuses on the dominant term and ignores constants, giving
 * a machine-independent upper bound on performance.
 *
 * Common complexities (best to worst):
 *   O(1)       - Constant    : HashMap lookup
 *   O(log n)   - Logarithmic : Binary Search
 *   O(n)       - Linear      : Linear Search
 *   O(n log n) - Log-linear  : Merge Sort
 *   O(n^2)     - Quadratic   : Bubble Sort
 *
 * ==============================================================
 * SEARCH SCENARIOS
 * ==============================================================
 *
 * LINEAR SEARCH
 *   Best case    O(1)   -- target is the very first element.
 *   Average case O(n/2) approx O(n) -- target is in the middle.
 *   Worst case   O(n)   -- target is last or not present.
 *
 * BINARY SEARCH  (requires sorted input)
 *   Best case    O(1)     -- target is the middle element on first probe.
 *   Average case O(log n) -- each probe halves the remaining range.
 *   Worst case   O(log n) -- target at a leaf of the decision tree.
 *
 * ==============================================================
 */


// ---------------------------------------------------------------
// Step 2: Product class
// ---------------------------------------------------------------

/**
 * Product -- represents an e-commerce catalog item.
 *
 * Attributes used for searching:
 *   productId   - unique integer identifier (used by binary search)
 *   productName - human-readable name       (used by linear search)
 *   category    - product category
 */
class Product {

    private final int    productId;
    private final String productName;
    private final String category;

    public Product(int productId, String productName, String category) {
        this.productId   = productId;
        this.productName = productName;
        this.category    = category;
    }

    // -- Getters --------------------------------------------------
    public int    getProductId()   { return productId;   }
    public String getProductName() { return productName; }
    public String getCategory()    { return category;    }

    @Override
    public String toString() {
        return String.format("Product{id=%-4d  name=%-25s  category=%s}",
                             productId, productName, category);
    }
}


// ---------------------------------------------------------------
// Step 3: Search algorithms
// ---------------------------------------------------------------

/**
 * SearchAlgorithms -- static utility class containing both
 * linear search and binary search implementations.
 */
class SearchAlgorithms {

    // -- Linear Search --------------------------------------------
    /**
     * Linear Search by product name (case-insensitive).
     *
     * Time  Complexity : O(n)  -- scans every element in the worst case.
     * Space Complexity : O(1)  -- no additional data structures used.
     *
     * Works on any array, sorted or unsorted.
     *
     * @param products  the product array to search
     * @param name      the product name to find
     * @return the matching Product, or null if not found
     */
    public static Product linearSearchByName(Product[] products, String name) {
        System.out.println("  [LinearSearch] Searching for name: \"" + name + "\"");
        int comparisons = 0;

        for (Product p : products) {
            comparisons++;
            if (p.getProductName().equalsIgnoreCase(name)) {
                System.out.println("  [LinearSearch] Found after " + comparisons + " comparison(s).");
                return p;
            }
        }

        System.out.println("  [LinearSearch] Not found after " + comparisons + " comparison(s).");
        return null;
    }

    // -- Binary Search --------------------------------------------
    /**
     * Binary Search by productId on a SORTED array.
     *
     * Time  Complexity : O(log n) -- halves the search space each step.
     * Space Complexity : O(1)     -- iterative, no recursion stack.
     *
     * PRE-CONDITION: the products array must be sorted by productId
     * in ascending order.
     *
     * @param products  sorted product array (by productId ascending)
     * @param targetId  the product ID to find
     * @return the matching Product, or null if not found
     */
    public static Product binarySearchById(Product[] products, int targetId) {
        System.out.println("  [BinarySearch] Searching for id: " + targetId);
        int low  = 0;
        int high = products.length - 1;
        int comparisons = 0;

        while (low <= high) {
            int mid   = low + (high - low) / 2;   // avoids integer overflow
            int midId = products[mid].getProductId();
            comparisons++;

            if (midId == targetId) {
                System.out.println("  [BinarySearch] Found after " + comparisons + " comparison(s).");
                return products[mid];
            } else if (midId < targetId) {
                low = mid + 1;      // target is in the right half
            } else {
                high = mid - 1;     // target is in the left half
            }
        }

        System.out.println("  [BinarySearch] Not found after " + comparisons + " comparison(s).");
        return null;
    }
}


// ---------------------------------------------------------------
// Step 4 + Test class
// ---------------------------------------------------------------

/**
 * EcommerceSearchTest
 *
 * Demonstrates and compares linear search vs binary search in the
 * context of an e-commerce product catalog.
 */
class EcommerceSearchTest {

    public static void main(String[] args) {

        System.out.println("=================================================");
        System.out.println("  E-commerce Platform -- Search Function Demo    ");
        System.out.println("=================================================\n");

        // -- Build the unsorted catalog (for linear search) --------
        Product[] catalog = {
            new Product(105,  "Wireless Headphones",   "Electronics"),
            new Product(203,  "Running Shoes",         "Footwear"),
            new Product(312,  "Java Programming Book", "Books"),
            new Product(418,  "Coffee Maker",          "Appliances"),
            new Product(501,  "Yoga Mat",              "Sports"),
            new Product(617,  "Leather Wallet",        "Accessories"),
            new Product(724,  "Mechanical Keyboard",   "Electronics"),
            new Product(836,  "Water Bottle",          "Sports"),
            new Product(949,  "Sunglasses",            "Accessories"),
            new Product(1020, "Desk Lamp",             "Home & Office")
        };

        // -- Sorted catalog by productId (for binary search) -------
        Product[] sortedCatalog = {
            new Product(105,  "Wireless Headphones",   "Electronics"),
            new Product(203,  "Running Shoes",         "Footwear"),
            new Product(312,  "Java Programming Book", "Books"),
            new Product(418,  "Coffee Maker",          "Appliances"),
            new Product(501,  "Yoga Mat",              "Sports"),
            new Product(617,  "Leather Wallet",        "Accessories"),
            new Product(724,  "Mechanical Keyboard",   "Electronics"),
            new Product(836,  "Water Bottle",          "Sports"),
            new Product(949,  "Sunglasses",            "Accessories"),
            new Product(1020, "Desk Lamp",             "Home & Office")
        };

        // ---- Test 1: Linear Search - Best Case (first element) ---
        System.out.println("--- Test 1: Linear Search -- Best Case (first element) ---");
        Product result = SearchAlgorithms.linearSearchByName(catalog, "Wireless Headphones");
        printResult(result);

        // ---- Test 2: Linear Search - Worst Case (last element) ---
        System.out.println("--- Test 2: Linear Search -- Worst Case (last element) ---");
        result = SearchAlgorithms.linearSearchByName(catalog, "Desk Lamp");
        printResult(result);

        // ---- Test 3: Linear Search - Not Found -------------------
        System.out.println("--- Test 3: Linear Search -- Not Found ---");
        result = SearchAlgorithms.linearSearchByName(catalog, "Gaming Chair");
        printResult(result);

        // ---- Test 4: Binary Search - Best Case (middle, id=501) --
        System.out.println("--- Test 4: Binary Search -- Best Case (middle element, id=501) ---");
        result = SearchAlgorithms.binarySearchById(sortedCatalog, 501);
        printResult(result);

        // ---- Test 5: Binary Search - First element (id=105) ------
        System.out.println("--- Test 5: Binary Search -- First Element (id=105) ---");
        result = SearchAlgorithms.binarySearchById(sortedCatalog, 105);
        printResult(result);

        // ---- Test 6: Binary Search - Last element (id=1020) ------
        System.out.println("--- Test 6: Binary Search -- Last Element (id=1020) ---");
        result = SearchAlgorithms.binarySearchById(sortedCatalog, 1020);
        printResult(result);

        // ---- Test 7: Binary Search - Not Found (id=999) ----------
        System.out.println("--- Test 7: Binary Search -- Not Found (id=999) ---");
        result = SearchAlgorithms.binarySearchById(sortedCatalog, 999);
        printResult(result);

        // ---- Step 4: Complexity Analysis -------------------------
        printAnalysis();
    }

    // -- Helper: print a search result ----------------------------
    private static void printResult(Product p) {
        if (p != null) {
            System.out.println("  Result  : " + p);
        } else {
            System.out.println("  Result  : *** Product not found ***");
        }
        System.out.println();
    }

    // -- Step 4: Analysis printout --------------------------------
    private static void printAnalysis() {
        System.out.println("=================================================");
        System.out.println("  STEP 4 -- Time Complexity Analysis             ");
        System.out.println("=================================================\n");

        System.out.println("  Algorithm      | Best  | Average  | Worst  | Sorted Required?");
        System.out.println("  ----------------------------------------------------------------");
        System.out.println("  Linear Search  | O(1)  | O(n)     | O(n)   | NO");
        System.out.println("  Binary Search  | O(1)  | O(log n) | O(log n) | YES");
        System.out.println();
        System.out.println("  PRACTICAL EXAMPLE (n = 1,000,000 products):");
        System.out.println("  Linear Search worst case : ~1,000,000 comparisons");
        System.out.println("  Binary Search worst case : ~20 comparisons  (log2(1,000,000) ~ 20)");
        System.out.println();
        System.out.println("  RECOMMENDATION FOR E-COMMERCE PLATFORM:");
        System.out.println("  ----------------------------------------");
        System.out.println("  >> Binary Search is strongly preferred for ID-based lookups.");
        System.out.println("     Reason: O(log n) scales to millions of products with only");
        System.out.println("     ~20 comparisons, vs up to 1,000,000 for linear search.");
        System.out.println();
        System.out.println("  >> Linear Search is acceptable for:");
        System.out.println("     - Small catalogs (n < 100)");
        System.out.println("     - Unsorted or frequently changing datasets");
        System.out.println("     - Partial/fuzzy name matching (sorting alone is insufficient)");
        System.out.println();
        System.out.println("  >> In production, a search index (e.g., Elasticsearch,");
        System.out.println("     database B-tree index) achieves O(log n) or better for");
        System.out.println("     full-text and multi-field queries.");
        System.out.println();
        System.out.println("=================================================");
        System.out.println("  Analysis complete.                             ");
        System.out.println("=================================================");
    }
}
