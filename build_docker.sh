#!/bin/bash
NAMESPACE="${1:-codebase_b203_app}"
docker build -t "$NAMESPACE" .