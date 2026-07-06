#!/usr/bin/env bash
# Quick smoke test using curl. Start the API first: dotnet run --project src/AiDocumentProcessor.Api
set -e

BASE="http://localhost:5080"

echo "== Health =="
curl -s "$BASE/health"; echo

echo "== Process sample invoice =="
curl -s -X POST "$BASE/api/documents/process" \
  -F "file=@samples/sample-invoice.txt" | python3 -m json.tool
