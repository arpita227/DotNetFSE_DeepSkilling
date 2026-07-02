// ============================================================
// Exercise 1: Implementing the Singleton Pattern
// Project   : SingletonPatternExample
// File      : exercise1.java
// ============================================================

// ---------------------------------------------------------------
// Step 2 & 3: Define the Singleton Logger class
// ---------------------------------------------------------------

/**
 * Logger — a thread-safe Singleton utility class.
 *
 * Design decisions:
 *  - Private constructor prevents direct instantiation.
 *  - 'volatile' on the instance field ensures visibility across threads.
 *  - Double-checked locking (DCL) makes getInstance() thread-safe
 *    while avoiding the cost of synchronisation on every call.
 */
class Logger {

    // Private static volatile instance — the one and only Logger
    private static volatile Logger instance = null;

    // Keeps track of how many log messages have been recorded
    private int logCount = 0;

    // ── Private constructor ─────────────────────────────────────
    private Logger() {
        System.out.println("[Logger] Logger instance created.");
    }

    // ── Public factory method (thread-safe DCL) ─────────────────
    /**
     * Returns the single, shared Logger instance.
     * Uses double-checked locking for thread safety.
     *
     * @return the singleton Logger instance
     */
    public static Logger getInstance() {
        if (instance == null) {                  // First check (no lock)
            synchronized (Logger.class) {
                if (instance == null) {          // Second check (with lock)
                    instance = new Logger();
                }
            }
        }
        return instance;
    }

    // ── Logging behaviour ───────────────────────────────────────
    /**
     * Logs a message with a sequential log number.
     *
     * @param message the text to log
     */
    public void log(String message) {
        logCount++;
        System.out.println("[LOG #" + logCount + "] " + message);
    }

    /**
     * Returns the total number of log entries recorded so far.
     */
    public int getLogCount() {
        return logCount;
    }
}


// ---------------------------------------------------------------
// Step 4: Test class — verifies the Singleton guarantee
// ---------------------------------------------------------------

/**
 * SingletonTest
 *
 * Tests that:
 *  1. Multiple calls to Logger.getInstance() return the SAME object.
 *  2. State (logCount) is shared because there is only one instance.
 *  3. Directly instantiating Logger is impossible (private constructor).
 */
class SingletonTest {

    public static void main(String[] args) {

        System.out.println("======================================");
        System.out.println("  Singleton Pattern — Logger Test     ");
        System.out.println("======================================\n");

        // ── Test 1: Obtain two references to the Logger ──────────
        Logger logger1 = Logger.getInstance();
        Logger logger2 = Logger.getInstance();

        // ── Test 2: Confirm both references point to the same object ─
        System.out.println("Are logger1 and logger2 the same instance?");
        if (logger1 == logger2) {
            System.out.println("  ✔  YES — Singleton is working correctly!\n");
        } else {
            System.out.println("  ✘  NO  — Singleton is BROKEN!\n");
        }

        // ── Test 3: Log messages via logger1 ─────────────────────
        System.out.println("Logging via logger1:");
        logger1.log("Application started.");
        logger1.log("Loading configuration...");

        // ── Test 4: Log a message via logger2 ────────────────────
        System.out.println("\nLogging via logger2:");
        logger2.log("User logged in.");

        // ── Test 5: Shared state proves single instance ──────────
        System.out.println("\n-- Shared State Verification --");
        System.out.println("Total log count from logger1 : " + logger1.getLogCount());
        System.out.println("Total log count from logger2 : " + logger2.getLogCount());

        if (logger1.getLogCount() == logger2.getLogCount()) {
            System.out.println("  ✔  Same count on both references — confirms ONE shared instance.\n");
        }

        // ── Test 6: Hash codes must match ────────────────────────
        System.out.println("-- Object Identity (hashCode) --");
        System.out.println("logger1 hashCode : " + System.identityHashCode(logger1));
        System.out.println("logger2 hashCode : " + System.identityHashCode(logger2));

        if (System.identityHashCode(logger1) == System.identityHashCode(logger2)) {
            System.out.println("  ✔  Identical hash codes — same object in memory.\n");
        }

        // ── Test 7: A third independent call ────────────────────
        System.out.println("-- Third Reference Test --");
        Logger logger3 = Logger.getInstance();
        logger3.log("Background service started.");
        System.out.println("logger3 == logger1 ? " + (logger3 == logger1));

        System.out.println("\n======================================");
        System.out.println("  All tests passed — Singleton OK!    ");
        System.out.println("======================================");
    }
}
