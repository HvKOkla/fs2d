param(
	[string]$Message = "chore: add README, LICENSE, .gitignore and NuGet metadata for Fs2D"
)

if (-not (Test-Path .git)) {
	Write-Host "No git repository found in this folder. Initialize one with `git init` first." -ForegroundColor Yellow
	exit 1
}

git add README.md LICENSE .gitignore Fs2d.fsproj

$status = git status --porcelain
if ($status -eq "") {
	Write-Host "No changes to commit." -ForegroundColor Yellow
	exit 0
}

git commit -m $Message
if ($LASTEXITCODE -eq 0) {
	Write-Host "Commit created. Push with: git push -u origin main" -ForegroundColor Green
} else {
	Write-Host "Commit failed." -ForegroundColor Red
}
