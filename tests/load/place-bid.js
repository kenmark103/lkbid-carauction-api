import http from 'k6/http';
import { check } from 'k6';

export const options = { vus: 50, duration: '30s' };
export default function () {
  const lot = __ENV.LOT_ID || '00000000-0000-0000-0000-000000000301';
  const bidder = __ENV.BIDDER_ID || '00000000-0000-0000-0000-000000000001';
  const response = http.post(`http://localhost:5101/api/v1/lots/${lot}/bids`, JSON.stringify({ bidderId: bidder, amount: 900000, fast: true }), { headers: { 'Content-Type': 'application/json', 'Idempotency-Key': `load-${__VU}-${__ITER}` } });
  check(response, { 'request completed': (r) => r.status === 200 || r.status === 409 || r.status === 422 });
}
