#!/usr/bin/env bash
set -euo pipefail

url="${1:-http://127.0.0.1:8080/Eligibility}"
concurrency="${2:-50}"
requests="${3:-200}"

python3 - "$url" "$concurrency" "$requests" <<'PY'
import statistics
import sys
import time
import urllib.request
from concurrent.futures import ThreadPoolExecutor

url, concurrency, requests = sys.argv[1], int(sys.argv[2]), int(sys.argv[3])

def fetch(_):
    started = time.perf_counter()
    with urllib.request.urlopen(url, timeout=10) as response:
        response.read()
        return (time.perf_counter() - started) * 1000, response.status

with ThreadPoolExecutor(max_workers=concurrency) as pool:
    results = list(pool.map(fetch, range(requests)))

latencies = sorted(latency for latency, _ in results)
statuses = [status for _, status in results]
p95 = latencies[max(0, int(len(latencies) * 0.95) - 1)]
print(f"url={url}")
print(f"requests={len(results)} concurrency={concurrency}")
print(f"statuses={sorted(set(statuses))}")
print(f"p50={statistics.median(latencies):.1f}ms p95={p95:.1f}ms max={max(latencies):.1f}ms")

if any(status != 200 for status in statuses):
    print("Load test saw a non-200 response.", file=sys.stderr)
    sys.exit(1)
if p95 >= 200:
    print("p95 is above the 200 ms target.", file=sys.stderr)
    sys.exit(1)
PY
