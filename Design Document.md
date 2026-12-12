Design Document — Tower Defence

Core Systems

Enemy System
- Stats: 100 Health, 10 Speed, 1 Base Damage, 10 Coin reward.
- Follows a fixed waypoint path from the spawn point to the player's base.
- Defeated when health reaches 0; reduces player HP by 1 on reaching the base.

Tower System
- Placed only on designated tower spots (`Node`).
- Automatically targets the nearest enemy in range and fires projectiles at its Fire Rate.
- Attributes (Damage / Range / Fire Rate):
  - Crossbow: 25 / 10 / 1
  - Cannon: 30 / 12 / 1.5
  - Turret: 50 / 15 / 3

Wave System
- Enemies spawn across 4 progressive waves.
- Difficulty scales by increasing enemy count per wave (`5 → 7 → 10 → 15`).
- Win: All 4 waves cleared. **Lose:** Base HP reaches 0.

Economy
- Earn 10 Coins per enemy defeated; spend Coins to place towers.

Architecture Notes
- `GameManager` and `PlayerStats` handle match state, HP, and coins, while `WaveSpawner` and `BuildManager` run wave spawning and tower placement.
- Tower, enemy, and wave stats are stored in ScriptableObjects for easy tuning.
- Object pooling and a shared active-enemy list are used to keep gameplay smooth on mobile.

Known Trade-offs
- Single enemy type: Used one enemy type and scaled only enemy count per wave to keep balancing simple.
- No upgrades, shop, or IAP: Skipped tower upgrades, Gems, and store systems to keep the core gameplay loop clean and stable.
- No audio or save system: Left out audio playback and saved progression to focus on core gameplay and UI flow.