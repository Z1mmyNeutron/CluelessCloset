-- ============================================================================
-- Clueless Closet: one-time MySQL setup
-- ============================================================================
-- Run this ONCE in MySQL Workbench while connected as root (or any admin user):
--   1. Open your local connection (root@localhost:3306).
--   2. File > Open SQL Script... > pick this file.
--   3. Replace CHANGE_ME below with a password of your own (keep the quotes).
--   4. Click the lightning-bolt icon (Execute) to run the whole script.
--
-- It creates:
--   * the database `clueless_closet`, using utf8mb4 so emoji and accented
--     characters in item names/notes are stored correctly;
--   * a login `closet_app` that can ONLY touch that database. The app connects
--     as this user, never as root.
--
-- It does NOT create any tables. The app does that itself the first time it
-- starts (EF Core migrations in src/CluelessCloset/Data/Migrations).
--
-- After running it, give the app the same password with user-secrets
-- (see README.md, "Database setup"). Don't commit your real password here.
-- ============================================================================

CREATE DATABASE IF NOT EXISTS clueless_closet
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

CREATE USER IF NOT EXISTS 'closet_app'@'localhost' IDENTIFIED BY 'CHANGE_ME';

GRANT ALL PRIVILEGES ON clueless_closet.* TO 'closet_app'@'localhost';

FLUSH PRIVILEGES;

-- Quick check: should list `clueless_closet`.
SHOW DATABASES LIKE 'clueless_closet';
