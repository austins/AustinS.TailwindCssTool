# Repository guidance

## Test style

- Prefer `IsEquivalentTo(...)` for collections and whole-object comparisons—for top-level collections, pass `CollectionOrdering.Matching` when order matters (`IsEquivalentTo` ignores order by default; whole-object `IsEquivalentTo` compares nested collections in order). Keep direct property assertions when checking a subset of an object's fields.
