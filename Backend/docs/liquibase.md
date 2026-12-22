# Liquibase Migration Guidelines

## 1. Directory & File Naming
- Store the root changelog at `db/changelog/db.changelog-master.xml` (or `.yaml`).
- Place individual migration files in `db/changelog/changes/` using sequential prefixes:
  - `001-initial-schema.xml`
  - `002-add-student-promotion-history.xml`
- Register every new migration file in `db.changelog-master.xml` in exact execution order using `<include file="changes/..." relativeToChangelogFile="true"/>`.

## 2. Core Rules (Strict)
- **Immutable history:** Never modify, rename, or delete a changeset that has already been committed or applied. Always append a new changeset to fix or alter schema objects.
- **One logical change per changeset:** Keep each changeset focused (e.g., creating one table or adding one index) so rollbacks stay clean and predictable.
- **Explicit rollbacks:** Every changeset must include a `<rollback>` block (or `--rollback` SQL statement) unless the change is strictly non-reversible (in which case add `<rollback/>` with a comment explaining why).
- **PostgreSQL conventions:** Use `snake_case` for all table, column, index, and constraint names. Explicitly name primary keys (`pk_<table>`), foreign keys (`fk_<table_from>_<table_to>`), and indexes (`ix_<table>_<column>`).

## 3. Changeset Templates

### XML Format (Recommended for Rollback Support)
```xml
<?xml version="1.0" encoding="UTF-8"?>
<databaseChangeLog
    xmlns="http://liquibase.org"
    xmlns:xsi="http://w3.org"
    xsi:schemaLocation="http://liquibase.org
        http://liquibase.org">

    <changeSet id="002-create-instructors" author="dev">
        <createTable tableName="instructors">
            <column name="id" type="uuid">
                <constraints primaryKey="true" primaryKeyName="pk_instructors" nullable="false"/>
            </column>
            <column name="full_name" type="varchar(150)">
                <constraints nullable="false"/>
            </column>
            <column name="created_at" type="timestamptz" defaultValueComputed="CURRENT_TIMESTAMP">
                <constraints nullable="false"/>
            </column>
        </createTable>

        <rollback>
            <dropTable tableName="instructors"/>
        </rollback>
    </changeSet>

</databaseChangeLog>
