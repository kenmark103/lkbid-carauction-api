DO $$
DECLARE r text;
BEGIN
  FOREACH r IN ARRAY ARRAY['leakeybid_app','leakeybid_backoffice','leakeybid_worker','leakeybid_reporting','leakeybid_auditor']
  LOOP
    EXECUTE format('ALTER ROLE %I LOGIN PASSWORD %L', r, 'dev-' || r || '-password');
  END LOOP;
END $$;
