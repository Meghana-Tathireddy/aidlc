# Performance Test Instructions

## Purpose
This is a small-team tool with a single instance and no stated performance requirement, so a light sanity check is enough. Full load testing is out of scope.

## Targets (sanity level)
- **Response time**: under 300 ms for 95% of requests
- **Concurrency**: 20 concurrent users
- **Error rate**: under 1%

## Run
With the integration environment running and a JWT in `$TOKEN` for Alice:
```bash
# k6 (preferred)
k6 run --vus 20 --duration 30s script.js   # GET /api/expenses and the monthly summary with the bearer token
# Fallback without k6
hey -z 30s -c 20 -H "Authorization: Bearer $TOKEN" http://localhost:5080/api/expenses
```

## Analyze
Check p95 latency, error rate and API CPU. If the targets are missed, check the summary query (grouping by month, category and currency) and add an index on `(UserId, Date)`.
