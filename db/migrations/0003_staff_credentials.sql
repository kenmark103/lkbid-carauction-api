-- NEEDS SENIOR APPROVAL
CREATE TABLE IF NOT EXISTS lb.staff_credentials (
    staff_id uuid PRIMARY KEY REFERENCES lb.staff_users(id),
    password_hash text NOT NULL,
    password_changed_at timestamptz NOT NULL DEFAULT now(),
    created_at timestamptz NOT NULL DEFAULT now(),
    created_by uuid,
    updated_at timestamptz NOT NULL DEFAULT now(),
    updated_by uuid
);

GRANT SELECT, INSERT, UPDATE ON lb.staff_credentials TO leakeybid_backoffice;
