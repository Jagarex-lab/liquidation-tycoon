# Autonomous implementation brief — Alpha 0.1
Work in small reviewed commits on a feature branch. Inspect existing files first; preserve working code. Use Unity 6 LTS URP and C#. No paid assets, credentials, real brands or external services. Do not claim tests passed without logs.
## Milestones
1. Validate editor/package compatibility, create Unity project settings, assembly definitions, .gitignore and reproducible scene generation. Add EditMode tests for existing economy; improve ledger, seeded demand, category inventory, acquisition, daily costs, settlement and save/load. Integer cents; reject invalid inputs; explicit insolvency state.
2. Generate a playable graybox hardware store with shelves, warehouse, office, checkout, first-person movement, collision, raycast interaction, pause and clear controls. Use primitive original geometry initially. Create editor command to regenerate scene and configure build settings.
3. Add 30 fictional products in data-driven categories; stock inspection, pricing, discount UI, simulated demand and visible customer agents with queues and checkout. Ensure simulation is authoritative, visual agents cannot duplicate sales.
4. Add staff assignments, time controls, daily ledger, remaining lease days, liquidation of fixtures, bulk buyers, contract settlement and repeatable acquisition loop. Save/load versioned state atomically.
5. Add readable DE/EN UI, tutorial, settings, audio placeholders, original stylized art direction and accessibility. No mandatory external assets.
6. Add automated core tests, Unity EditMode/PlayMode tests, build scripts for Windows and optional WebGL, CI with documented Unity activation requirements. Never expose secrets. Publish artifacts only after successful builds; do not deploy to Steam or spend money.
## Acceptance
A new player can complete a seven-day contract, observe customers, change prices, hire staff, close and start another contract. Ledger reconciles, stock never negative, settlement cannot duplicate, saves roundtrip, deterministic seeded simulation. Document actual test results, known issues and exact launch instructions. If Unity execution is unavailable, clearly distinguish source completion from tested build.
## Scope controls
One store first. No multiplayer, open world, drivable forklift or complex physics until vertical slice validated. Target 30–45 days and EUR 250 cap are planning constraints, not promises. Keep all public commits free of confidential information.
