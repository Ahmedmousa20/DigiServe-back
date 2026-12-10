# Querying Extensions Suite

This library organizes .NET/EF Core querying logic into modular units:
- Includes
- Global Search
- Filters & Range Filters
- Sorting
- Paging
- Projection (Select)
- Pipeline
- Utils

> Goals: security (whitelists), performance (projection), and maintainability.

---

## 1) GlobalSearchSpec

**Idea:** Search a text value across multiple columns with `LIKE %value%` (OR condition).

**Props:**
- `Value`: search keyword.
- `Columns`: target text columns.

**Example JSON:**
```json
{ "Value": "mohamed", "Columns": ["FullName", "Email"] }
```

**Notes:**
- Escapes special LIKE chars.
- Non-string columns are ignored.
- Always enforce whitelists.

---

## 2) FilterRule

**Idea:** A single-field filter condition.

**Operators:**
- Equality: `"="`, `"=="`
- Inequality: `"!="`, `"<>"`
- Comparison: `">"`, `">="`, `"<"`, `"<="`
- String: `"contains"`, `"startsWith"`, `"endsWith"`
- Set: `"in"`, `"notIn"`
- Null: `"isNull"`, `"isNotNull"`

**Example JSON:**
```json
{ "Field": "Status", "Operator": "=", "Value": "Active" }
```

**Notes:**
- Auto-converts value to target property type.
- Supports int, decimal, DateOnly, DateTime, bool, enum.
- Use whitelists to secure fields.
