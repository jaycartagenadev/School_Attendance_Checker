-- PostgreSQL initialization script
-- Runs once when the container is first created.
-- EF Core migrations create the actual schema; this just ensures the extension exists.

CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pg_trgm";

-- Full-text search index support
CREATE EXTENSION IF NOT EXISTS "unaccent";
