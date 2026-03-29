Write-Host "Running unit tests..."
dotnet test

Write-Host "--------------------------------------------------------"

Write-Host "Running unit tests with test coverage..."
dotnet test /p:CollectCoverage=true