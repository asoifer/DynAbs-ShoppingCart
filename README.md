# DynAbs – ShoppingCart Example

This repository contains the running example used in the DynAbs tool paper (ICTAC 2026).
It demonstrates how method annotations improve the precision of abstract dynamic slicing
when the analysis is applied to a C# ASP.NET Core application that uses Entity Framework.

DynAbs is available at <https://github.com/asoifer/DynAbs>.

---

## Repository layout

```
ShoppingCart/       Original source project (the Code Under Analysis)
Compilation/        Instrumented copy produced by DynAbs (pre-built)
Config/             Analysis configuration files and method annotations
Traces/             Pre-recorded execution trace
Output/             Slicing results for both configurations
```

---

## The example application

`ShoppingCart` is a minimal ASP.NET Core REST API backed by a SQLite database via
Entity Framework. It manages four tables: **User**, **Product**, **Stock**, and **CartEntry**.

The relevant endpoint for the analysis is `AddToCart` in
`ShoppingCart/Controllers/CartController.cs`:

```csharp
[HttpPost("add")]
public IActionResult AddToCart(int userId, int productId, int quantity)
{
    var user    = _db.Users.FirstOrDefault(u => u.Id == userId);
    if (user == null) return NotFound(...);

    var product = _db.Products.Find(productId);
    if (product == null) return NotFound(...);

    var available = _db.Stock.GetAvailable(product);
    if (available < quantity) return BadRequest(...);

    var entry = _db.CartEntries.FirstOrDefault(
        e => e.UserId == userId && e.ProductId == productId);

    if (entry == null)
    {
        entry = new CartEntry { UserId = userId, ProductId = productId, Quantity = 0 };
        _db.CartEntries.Add(entry);
    }

    entry.Quantity += quantity;   // <-- slicing criterion (line 43)
    _db.SaveChanges();

    return Ok(...);
}
```

**Slicing criterion:** `entry.Quantity` at line 43 (`entry.Quantity += quantity`).

The execution analyzed is `AddToCart(1, 42, 3)` with the product already in the cart
(`entry != null`), so the `if (entry == null)` block is not entered. The pre-recorded
trace for this execution is in `Traces/DynAbsTrace.txt`.

All Entity Framework calls (`FirstOrDefault`, `Find`, `GetAvailable`, `Add`,
`SaveChanges`) are uninstrumented library code; only `AddToCart` forms the CUA.

---

## Configuration

### `Config/config.slc` — with annotations

Runs the slice using the method annotations in `Config/Summaries.xml`.
Results are written to `Output/ShoppingCart-WithSummaries/`.

### `Config/config-no-summaries.slc` — without annotations

Runs the slice with no summaries; all uninstrumented calls are handled by
conservative havoc. Results are written to `Output/ShoppingCart-WithoutSummaries/`.

### `Config/instrument.slc`

Instrumentation-only configuration used to produce the `Compilation/` folder.
Run this first if you want to re-instrument the project from scratch.

---

## Method annotations (`Config/Summaries.xml`)

Only two Entity Framework methods are annotated:

| Method | Annotation |
|--------|-----------|
| `DbSet<T>.Find(...)` | `Fresh.{}.{R;R.?;R.*.?;P;P.?;P.*.?}.{RV;RV.?}.{}` |
| `Queryable.FirstOrDefault(...)` | `Fresh.{}.{R;R.?;R.*.?;P;P.?;P.*.?}.{RV;RV.?}.{}` |

The `Fresh` annotation tells DynAbs that the call returns a **newly allocated abstract
node**. The call site is recorded as the last writer of the returned object and all its
fields (`Writes: RV; RV.?`). It reads all locations reachable from the receiver and the
query predicate (`Reads: R; R.?; R.*.?; P; P.?; P.*.?`), and creates no new references
(`Connects: {}`).

The remaining EF calls (`GetAvailable`, `Add`, `SaveChanges`) are unannotated and
handled by havoc.

---

## Results

| Configuration | Slice |
|---------------|-------|
| Without annotations | lines 2, 3, 7, 10, 13, 43 — 6 statements, 3 spurious (50% precision) |
| With annotations | lines 2, 13, 43 — 3 statements, 0 spurious (100% precision) |

**Why the improvement?**
Without annotations, havoc applied to `GetAvailable` (which receives `product` as its
argument) conservatively assumes the call may have written to any location reachable
from `product`. In the abstract memory model this overlaps with the abstract location
of `entry.Quantity`, so `GetAvailable` is recorded as a potential last writer and is
pulled into the slice along with `Products.Find`, which defines `product`.

With the `Fresh` annotation on `CartEntries.FirstOrDefault`, `entry` is a newly
allocated abstract node not reachable from any prior havoc. `GetAvailable`'s havoc
touches only the shared abstract pool, not the fresh node, so it is no longer
recorded as a potential last writer of `entry.Quantity`. Both `GetAvailable` and
`Products.Find` are correctly excluded from the slice.

Full output files are in `Output/ShoppingCart-WithSummaries/` and
`Output/ShoppingCart-WithoutSummaries/`.

---

## How to run

```
path\to\DynAbs.exe -f .\Config\config.slc
```

To run without annotations:

```
path\to\DynAbs.exe -f .\Config\config-no-summaries.slc
```

The configuration files reference paths relative to the repository root, so run
the command from the repository root directory.

The `Compilation/` folder contains the pre-instrumented project and `Traces/` contains
the pre-recorded trace, so re-instrumentation and re-execution of the application are
not required. To re-instrument from scratch, run:

```
path\to\DynAbs.exe -f .\Config\instrument.slc
```
