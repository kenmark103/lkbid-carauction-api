-- Development-only catalogue data. Never run this file in production.
INSERT INTO lb.makes (id, name) VALUES (1, 'Toyota'), (2, 'Nissan') ON CONFLICT DO NOTHING;
INSERT INTO lb.models (id, make_id, name, body_type) VALUES
    (1, 1, 'Corolla', 'Sedan'),
    (2, 1, 'Fielder', 'Wagon'),
    (3, 2, 'X-Trail', 'SUV')
ON CONFLICT DO NOTHING;

INSERT INTO lb.yards (id, code, name, address, status)
VALUES ('00000000-0000-0000-0000-000000000101', 'NBI-01', 'LeakeyBid Nairobi Yard', 'Nairobi', 'active')
ON CONFLICT (id) DO NOTHING;

INSERT INTO lb.consignors (id, name, type, status)
VALUES ('00000000-0000-0000-0000-000000000102', 'Demo Finance Ltd', 'bank', 'active')
ON CONFLICT (id) DO NOTHING;

INSERT INTO lb.settings_versions (id, version_no, status, effective_from, lots_per_deposit, mpesa_limit, premium_rate, vat_rate, first_payment_pct, first_payment_hours, balance_days)
VALUES ('00000000-0000-0000-0000-000000000103', 1, 'in_force', current_date, 3, 1000000.00, 5.00, 16.00, 25.00, 24, 7)
ON CONFLICT (id) DO NOTHING;

INSERT INTO lb.deposit_tiers (id, settings_version_id, tier_no, valuation_max, deposit_amount, methods)
VALUES ('00000000-0000-0000-0000-000000000104', '00000000-0000-0000-0000-000000000103', 1, 1000000.00, 50000.00, ARRAY['mpesa', 'bank'])
ON CONFLICT (id) DO NOTHING;

INSERT INTO lb.vehicles (id, chassis_number, registration_number, make_id, model_id, year_of_manufacture, transmission, fuel, drive, steering, colour)
VALUES
 ('00000000-0000-0000-0000-000000000105', 'DEMO-CHASSIS-001', 'KDA 001A', 1, 1, 2018, 'automatic', 'petrol', '2wd', 'right', 'white'),
 ('00000000-0000-0000-0000-000000000106', 'DEMO-CHASSIS-002', 'KDB 002B', 2, 3, 2020, 'automatic', 'diesel', '4wd', 'right', 'silver')
ON CONFLICT (id) DO NOTHING;

INSERT INTO lb.listings (id, vehicle_id, consignor_id, yard_id, status, sale_reason, runs, price_guide_min, price_guide_max, deposit_tier_id, notes_public, published_at)
VALUES
 ('00000000-0000-0000-0000-000000000107', '00000000-0000-0000-0000-000000000105', '00000000-0000-0000-0000-000000000102', '00000000-0000-0000-0000-000000000101', 'published', 'repossession', 'starts_drives', 900000.00, 1050000.00, '00000000-0000-0000-0000-000000000104', 'Demo published listing', now()),
 ('00000000-0000-0000-0000-000000000108', '00000000-0000-0000-0000-000000000106', '00000000-0000-0000-0000-000000000102', '00000000-0000-0000-0000-000000000101', 'published', 'disposal', 'starts_drives', 1200000.00, 1400000.00, '00000000-0000-0000-0000-000000000104', 'Demo second listing', now())
ON CONFLICT (id) DO NOTHING;
