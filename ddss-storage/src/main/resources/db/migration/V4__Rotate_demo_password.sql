-- Rotate demo user passwords after the credentials scrub.
-- New demo password for all seeded users: dev-demo-2026
-- (hash generated with BCrypt strength 10, matching BCryptPasswordEncoder).
UPDATE catalog_user
SET password = '$2a$10$p11ok70IlE73dSVh7SPky.SOpKmEk/T19/DB9hian2dk6ZjMYIwFa';
