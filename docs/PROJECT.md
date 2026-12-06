# Liquidation Tycoon
Everything must go.

## Product
Stylized 3D first-person single-player business liquidation simulator. Unity 6 LTS, C#, URP, Windows/Steam, German and English. Target price EUR 14.99; budget cap EUR 250; target 30–45 days, not a guarantee.

## Vertical slice
One fictional hardware store, seven simulated trading days. Inspect stock, buy assets, set category discounts, open shop, serve simulated customers, pay operating costs, sell residual assets and close the contract. Start with EUR 10,000. No multiplayer, real brands, real company data or paid assets initially.

## Architecture
Pure C# deterministic economy core, integer cents, seeded demand, explicit day transitions; Unity presentation adapters, input, interaction raycasts, modular shelves, navigation and save/load. Keep simulation independent of frame rate. Use original or commercially licensed assets with provenance records.

## Acceptance
A complete contract from acquisition to settlement; no negative inventory; no duplicate settlement; reproducible simulation; cash ledger reconciles; save/load preserves state; playable Windows build. First validate graybox before expanding scope.

## Delivery
P0 economy and tests; P1 graybox and interaction; P2 customers and staff; P3 polish, localization, builds and playtests. Steam onboarding and payment timing are separate owner tasks. No spending without approval.
