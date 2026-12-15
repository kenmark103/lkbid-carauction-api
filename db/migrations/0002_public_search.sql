-- NEEDS SENIOR APPROVAL
CREATE OR REPLACE VIEW lb.public_listing_cards AS
SELECT
    l.id AS listing_id,
    v.make_id,
    m.name AS make_name,
    v.model_id,
    mo.name AS model_name,
    v.year_of_manufacture,
    v.body_type,
    v.transmission,
    v.fuel,
    v.drive,
    v.colour,
    l.yard_id,
    y.code AS yard_code,
    y.name AS yard_name,
    l.runs,
    l.keys_count,
    l.logbook_status,
    l.mileage_km AS listing_mileage_km,
    l.notes_public,
    l.price_guide_min,
    l.price_guide_max,
    l.open_for_viewings,
    l.published_at,
    a.id AS auction_id,
    a.name AS auction_name,
    a.status AS auction_status,
    lot.id AS lot_id,
    lot.lot_number,
    lot.current_close_at
FROM lb.listings l
JOIN lb.vehicles v ON v.id = l.vehicle_id
JOIN lb.makes m ON m.id = v.make_id
JOIN lb.models mo ON mo.id = v.model_id
JOIN lb.yards y ON y.id = l.yard_id
LEFT JOIN lb.lots lot ON lot.listing_id = l.id AND lot.status IN ('scheduled', 'open', 'paused')
LEFT JOIN lb.auctions a ON a.id = lot.auction_id AND a.status IN ('published', 'live', 'paused')
WHERE l.status IN ('published', 'in_auction');

GRANT SELECT ON lb.public_listing_cards TO leakeybid_app;
