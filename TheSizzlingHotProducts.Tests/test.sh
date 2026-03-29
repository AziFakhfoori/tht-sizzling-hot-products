#!/bin/bash

echo "Running unit tests..."
dotnet test

echo "--------------------------------------------------------"

echo "Running unit tests with test coverage..."
dotnet test /p:CollectCoverage=true