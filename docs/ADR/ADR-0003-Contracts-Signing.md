# ADR-0003 - Contracts: PDF generation + tagging + e-sign

## Goal
Créer automatiquement un contrat par mission et permettre la signature électronique.

## Approach (high level)
- Génération PDF depuis un template (HTML->PDF ou PDF template)
- Ajout de tags/anchors (zones signature, dates, nom, etc.)
- Intégration e-sign (Adobe Sign / DocuSign / autre) via API
- Stockage des versions (Draft/Sent/Signed/Archived)

## Out of scope (Session 1)
Aucune implémentation, seulement préparer la structure et le modèle futur.

