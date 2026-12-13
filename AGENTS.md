# Repository guidance

## Test style

- Prefer `IsEquivalentTo(...)` for collections and whole-object comparisons—pass `CollectionOrdering.Matching` when order matters (`IsEquivalentTo` ignores order by default). Keep direct property assertions when checking a subset of an object's fields.
