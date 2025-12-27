# Git Workflow — FreelanceOS (Clean Architecture + ADR) — 1 page

> Objectif : simple, pro, sans prise de tête.  
> Règle : 1 branche = 1 objectif. Petits commits cohérents. PR pour merger.

---

## 0) Pré-requis rapides (une fois)
- Branche principale : `main`
- Convention branches : `feat/...` `fix/...` `refactor/...` `docs/...` `chore/...`
- Convention commits : `feat:` `fix:` `docs:` `test:` `refactor:` `chore:`

Exemples commits :
- `docs(adr): add decision about boundaries`
- `feat(missions): add mission creation`
- `fix(import): handle empty rows`

---

## 1) Début de journée (2 min)
```bash
git switch main
git pull
git switch -c feat/<sujet>
