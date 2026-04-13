# Remove single-line VB comments (') from .vb form files (excluding *.Designer.vb)
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\remove_vb_comments.ps1

$root = Get-Location
$targetDir = Join-Path $root 'form'
if (-not (Test-Path $targetDir)) {
    Write-Error "Target directory 'form' not found. Run this script from the repository root."
    exit 1
}

$files = Get-ChildItem -Path $targetDir -Filter *.vb -Recurse | Where-Object { $_.Name -notmatch '\.Designer\.vb$' }
if ($files.Count -eq 0) {
    Write-Host "No form .vb files found to process."
    exit 0
}

foreach ($f in $files) {
    Write-Host "Processing $($f.FullName)"
    try {
        $content = Get-Content -Path $f.FullName -Raw -Encoding UTF8 -ErrorAction Stop
    } catch {
        Write-Warning "Failed to read $($f.FullName): $_"
        continue
    }

    $lines = $content -split "`r?`n"
    $out = New-Object System.Collections.Generic.List[string]

    foreach ($line in $lines) {
        $sb = New-Object System.Text.StringBuilder
        $inString = $false
        $i = 0
        while ($i -lt $line.Length) {
            $ch = $line[$i]
            if ($ch -eq '"') {
                [void]$sb.Append($ch)
                $i++
                if ($inString) {
                    # Handle double double-quotes inside VB string (escaped quote)
                    if ($i -lt $line.Length -and $line[$i] -eq '"') {
                        [void]$sb.Append('"')
                        $i++
                    } else {
                        $inString = $false
                    }
                } else {
                    $inString = $true
                }
            } elseif ($ch -eq "'" -and -not $inString) {
                # start of comment outside string: stop processing rest of line
                break
            } else {
                [void]$sb.Append($ch)
                $i++
            }
        }
        $newLine = $sb.ToString().TrimEnd()
        $out.Add($newLine)
    }

    $newContent = $out -join [Environment]::NewLine
    try {
        Set-Content -Path $f.FullName -Value $newContent -Encoding UTF8 -ErrorAction Stop
    } catch {
        Write-Warning "Failed to write $($f.FullName): $_"
    }
}

Write-Host "Done."