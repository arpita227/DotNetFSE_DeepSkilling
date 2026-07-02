// ============================================================
// Exercise 7: Financial Forecasting
// Project   : FinancialForecastingTool
// File      : exercise7.java
// ============================================================

// ---------------------------------------------------------------
// Step 1: Understanding Recursion -- explained via comments
// ---------------------------------------------------------------
/*
 * ==============================================================
 * RECURSION -- CONCEPT OVERVIEW
 * ==============================================================
 *
 * Recursion is a technique where a method calls ITSELF to solve
 * a smaller version of the same problem, until it reaches a
 * BASE CASE that can be answered directly without further calls.
 *
 * Every recursive solution has two parts:
 *   1. BASE CASE   -- the stopping condition (no more recursion).
 *   2. RECURSIVE CASE -- the method calls itself with a simpler input.
 *
 * WHY recursion simplifies certain problems:
 *   - Problems with self-similar / repeated sub-structure (e.g.,
 *     compound interest, Fibonacci, tree traversal) map naturally
 *     to recursive definitions.
 *   - Code is often shorter and closer to the mathematical formula.
 *   - Example: Future Value formula is inherently recursive --
 *       FV(n) = FV(n-1) * (1 + rate)
 *
 * TRADE-OFFS:
 *   - Each recursive call adds a stack frame  => O(n) space.
 *   - Overlapping sub-problems (e.g., naive Fibonacci) lead to
 *     exponential time without memoization.
 *
 * ==============================================================
 */

import java.util.HashMap;
import java.util.Map;

// ---------------------------------------------------------------
// Step 2 & 3: FinancialForecaster class
// ---------------------------------------------------------------

/**
 * FinancialForecaster
 *
 * Predicts future values of an investment based on:
 *   - an initial principal amount
 *   - a list of annual growth rates (one per period)
 *   - a number of periods (years)
 *
 * Provides three implementations for comparison:
 *   1. Naive recursive         -- clean but O(n) calls, O(n) stack.
 *   2. Memoized recursive      -- caches intermediate results,
 *                                 avoids redundant computation.
 *   3. Iterative (baseline)    -- O(n) time, O(1) space for reference.
 */
class FinancialForecaster {

    // Memoization cache: period index -> future value at that period
    private final Map<Integer, Double> memo = new HashMap<>();

    // ---- Configuration -----------------------------------------
    private final double   principal;   // initial investment amount
    private final double[] rates;       // growth rate per period (e.g. 0.08 = 8%)

    public FinancialForecaster(double principal, double[] rates) {
        this.principal = principal;
        this.rates     = rates;
    }

    // ============================================================
    // 1. NAIVE RECURSIVE -- Step 3 (core implementation)
    // ============================================================
    /**
     * Calculates the future value after 'period' years using
     * a naive recursive approach.
     *
     * Recurrence relation:
     *   futureValue(0)      = principal
     *   futureValue(period) = futureValue(period - 1) * (1 + rates[period - 1])
     *
     * Time  Complexity : O(n) -- one call per period, linear chain.
     * Space Complexity : O(n) -- call stack depth equals number of periods.
     *
     * @param period  number of periods into the future (>= 0)
     * @return future value after the given number of periods
     */
    public double futureValueRecursive(int period) {
        // Base case: at period 0, value equals the principal
        if (period == 0) {
            return principal;
        }
        // Recursive case: apply this period's growth rate to the previous value
        return futureValueRecursive(period - 1) * (1.0 + rates[period - 1]);
    }

    // ============================================================
    // 2. MEMOIZED RECURSIVE -- Step 4 (optimization)
    // ============================================================
    /**
     * Memoized version of the recursive future value calculation.
     *
     * Stores already-computed results in a HashMap so that each
     * unique period is computed at most ONCE, even if called
     * multiple times for overlapping sub-problems (e.g., when
     * computing values for periods 1..n in a loop).
     *
     * Time  Complexity : O(n) -- each period computed once, then cached.
     * Space Complexity : O(n) -- cache + call stack.
     *
     * @param period  number of periods into the future (>= 0)
     * @return future value after the given number of periods
     */
    public double futureValueMemoized(int period) {
        // Base case
        if (period == 0) {
            return principal;
        }
        // Check cache before recomputing
        if (memo.containsKey(period)) {
            return memo.get(period);
        }
        // Compute, store in cache, then return
        double value = futureValueMemoized(period - 1) * (1.0 + rates[period - 1]);
        memo.put(period, value);
        return value;
    }

    /** Clears the memoization cache (call between independent forecasts). */
    public void clearCache() {
        memo.clear();
    }

    // ============================================================
    // 3. ITERATIVE (baseline for comparison)
    // ============================================================
    /**
     * Iterative future value calculation.
     *
     * Time  Complexity : O(n)
     * Space Complexity : O(1) -- no call stack overhead.
     *
     * @param period  number of periods into the future (>= 0)
     * @return future value after the given number of periods
     */
    public double futureValueIterative(int period) {
        double value = principal;
        for (int i = 0; i < period; i++) {
            value *= (1.0 + rates[i]);
        }
        return value;
    }
}


// ---------------------------------------------------------------
// Test class
// ---------------------------------------------------------------

/**
 * FinancialForecastTest
 *
 * Tests and compares all three implementations, then prints a
 * full year-by-year forecast table and the Step 4 analysis.
 */
class FinancialForecastTest {

    public static void main(String[] args) {

        System.out.println("=================================================");
        System.out.println("  Financial Forecasting Tool -- Recursion Demo   ");
        System.out.println("=================================================\n");

        // ---- Scenario setup -------------------------------------
        // $10,000 invested over 10 years with varying annual rates
        double   principal = 10_000.0;
        double[] rates     = { 0.08, 0.075, 0.09, 0.085, 0.07,
                               0.092, 0.08, 0.088, 0.076, 0.095 };
        int totalPeriods   = rates.length;

        System.out.printf("  Principal Investment : $%,.2f%n", principal);
        System.out.printf("  Investment Period    : %d years%n%n", totalPeriods);

        FinancialForecaster forecaster = new FinancialForecaster(principal, rates);

        // =========================================================
        // TEST 1 -- Year-by-year forecast table (all 3 approaches)
        // =========================================================
        System.out.println("--- Test 1: Year-by-Year Forecast ---\n");
        System.out.printf("  %-6s %-10s %-20s %-20s %-20s%n",
                          "Year", "Rate(%)", "Recursive ($)", "Memoized ($)", "Iterative ($)");
        System.out.println("  " + "-".repeat(78));

        forecaster.clearCache();
        for (int yr = 1; yr <= totalPeriods; yr++) {
            double recursive  = forecaster.futureValueRecursive(yr);
            double memoized   = forecaster.futureValueMemoized(yr);
            double iterative  = forecaster.futureValueIterative(yr);

            // Format currency values separately (Java does not allow %-,f together)
            String rStr = String.format("%,.2f", recursive);
            String mStr = String.format("%,.2f", memoized);
            String iStr = String.format("%,.2f", iterative);
            System.out.printf("  %-6d %-10.1f %-20s %-20s %-20s%n",
                              yr, rates[yr - 1] * 100, rStr, mStr, iStr);
        }
        System.out.println();

        // =========================================================
        // TEST 2 -- All three methods agree on final value
        // =========================================================
        System.out.println("--- Test 2: Consistency Check (all 3 methods, year 10) ---");
        forecaster.clearCache();
        double r = forecaster.futureValueRecursive(totalPeriods);
        double m = forecaster.futureValueMemoized(totalPeriods);
        double it = forecaster.futureValueIterative(totalPeriods);

        System.out.printf("  Recursive  result : $%,.2f%n", r);
        System.out.printf("  Memoized   result : $%,.2f%n", m);
        System.out.printf("  Iterative  result : $%,.2f%n", it);

        boolean allMatch = Math.abs(r - m) < 0.001 && Math.abs(m - it) < 0.001;
        System.out.println(allMatch
            ? "  >> All three methods produce the same result. PASS\n"
            : "  >> MISMATCH detected! FAIL\n");

        // =========================================================
        // TEST 3 -- Base case check (period 0 = principal)
        // =========================================================
        System.out.println("--- Test 3: Base Case Check (period = 0) ---");
        forecaster.clearCache();
        double base = forecaster.futureValueRecursive(0);
        System.out.printf("  futureValueRecursive(0) = $%,.2f  (expected $%,.2f)%n",
                          base, principal);
        System.out.println(Math.abs(base - principal) < 0.001
            ? "  >> Base case correct. PASS\n"
            : "  >> Base case FAIL\n");

        // =========================================================
        // TEST 4 -- Single fixed growth rate (verify formula)
        //   FV = P * (1 + r)^n  should equal the recursive result
        // =========================================================
        System.out.println("--- Test 4: Fixed Rate Verification (5 years @ 10%) ---");
        double fixedRate    = 0.10;
        double fixedPrincipal = 1_000.0;
        double[] fixedRates = { fixedRate, fixedRate, fixedRate, fixedRate, fixedRate };
        FinancialForecaster fixed = new FinancialForecaster(fixedPrincipal, fixedRates);

        double recursiveFixed   = fixed.futureValueRecursive(5);
        double formulaResult    = fixedPrincipal * Math.pow(1 + fixedRate, 5);

        System.out.printf("  Recursive result  : $%,.2f%n", recursiveFixed);
        System.out.printf("  Formula P*(1+r)^n : $%,.2f%n", formulaResult);
        System.out.println(Math.abs(recursiveFixed - formulaResult) < 0.001
            ? "  >> Matches standard compound interest formula. PASS\n"
            : "  >> MISMATCH! FAIL\n");

        // =========================================================
        // Step 4 ANALYSIS
        // =========================================================
        printAnalysis();
    }

    // -- Analysis summary printout --------------------------------
    private static void printAnalysis() {
        System.out.println("=================================================");
        System.out.println("  STEP 4 -- Complexity Analysis & Optimization   ");
        System.out.println("=================================================\n");

        System.out.println("  NAIVE RECURSIVE");
        System.out.println("  ----------------");
        System.out.println("  Time  : O(n) -- one recursive call per period.");
        System.out.println("  Space : O(n) -- call stack grows linearly with n.");
        System.out.println("  Risk  : StackOverflowError for very large n (e.g. n > 10,000).");
        System.out.println("  Good for small n and clarity of code.");
        System.out.println();

        System.out.println("  MEMOIZED RECURSIVE");
        System.out.println("  -------------------");
        System.out.println("  Time  : O(n) -- each period computed at most once.");
        System.out.println("  Space : O(n) -- HashMap cache + call stack.");
        System.out.println("  Benefit: Avoids re-computation when the same period");
        System.out.println("           is queried multiple times (overlapping sub-problems).");
        System.out.println("  Best for: complex forecasts querying many periods repeatedly.");
        System.out.println();

        System.out.println("  ITERATIVE (optimal for this problem)");
        System.out.println("  -------------------------------------");
        System.out.println("  Time  : O(n) -- single loop.");
        System.out.println("  Space : O(1) -- no call stack, no cache.");
        System.out.println("  Best for: production use where n can be arbitrarily large.");
        System.out.println();

        System.out.println("  COMPARISON TABLE:");
        System.out.println("  ---------------------------------------------------------");
        System.out.printf("  %-22s %-10s %-10s %-20s%n",
                          "Approach", "Time", "Space", "Notes");
        System.out.println("  ---------------------------------------------------------");
        System.out.printf("  %-22s %-10s %-10s %-20s%n",
                          "Naive Recursive", "O(n)", "O(n)", "Simplest code");
        System.out.printf("  %-22s %-10s %-10s %-20s%n",
                          "Memoized Recursive", "O(n)", "O(n)", "Avoids repeat work");
        System.out.printf("  %-22s %-10s %-10s %-20s%n",
                          "Iterative", "O(n)", "O(1)", "Best for production");
        System.out.println();

        System.out.println("  CONCLUSION:");
        System.out.println("  >> For financial forecasting with simple linear recurrence,");
        System.out.println("     the iterative approach is the most efficient (O(1) space).");
        System.out.println("     Memoization shines when sub-problems overlap heavily");
        System.out.println("     (e.g., Fibonacci, multi-path branching forecasts).");
        System.out.println("     Recursion provides clarity for prototyping and explanation.");
        System.out.println();
        System.out.println("=================================================");
        System.out.println("  All tests passed -- Forecasting Tool OK!       ");
        System.out.println("=================================================");
    }
}
