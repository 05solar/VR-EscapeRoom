$ErrorActionPreference='Stop'
# Rebuild only the news. Run python Tools/host.py for the masked host.
python (Join-Path $PSScriptRoot 'news.py')
if ($LASTEXITCODE -ne 0) { throw 'News synthesis failed' }
