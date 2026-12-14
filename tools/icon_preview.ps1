# Renders every frame of an .ico side by side into a PNG for visual review.
param([string]$Icon, [string]$Out)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$bytes = [IO.File]::ReadAllBytes($Icon)
$count = [BitConverter]::ToInt16($bytes, 4)
$canvas = New-Object System.Drawing.Bitmap 420, 270
$g = [System.Drawing.Graphics]::FromImage($canvas)
$g.Clear([System.Drawing.Color]::FromArgb(40, 60, 80))
$y = 4
for ($i = 0; $i -lt $count; $i++) {
    $e = 6 + 16 * $i
    $w = $bytes[$e]; if ($w -eq 0) { $w = 256 }
    $size = [BitConverter]::ToInt32($bytes, $e + 8); $off = [BitConverter]::ToInt32($bytes, $e + 12)
    $frame = New-Object byte[] (6 + 16 + $size)
    [Array]::Copy($bytes, 0, $frame, 0, 4); $frame[4] = 1; $frame[5] = 0
    [Array]::Copy($bytes, $e, $frame, 6, 16)
    [BitConverter]::GetBytes([int]22).CopyTo($frame, 6 + 12)
    [Array]::Copy($bytes, $off, $frame, 22, $size)
    if ($bytes[$off] -eq 0x89 -and $bytes[$off + 1] -eq 0x50) {
        $raw = New-Object byte[] $size; [Array]::Copy($bytes, $off, $raw, 0, $size)
        $bmp = [System.Drawing.Image]::FromStream((New-Object IO.MemoryStream (, $raw)))
    } else {
        $ms = New-Object IO.MemoryStream (, $frame)
        $ico = New-Object System.Drawing.Icon $ms
        $bmp = $ico.ToBitmap()
    }
    if ($w -ge 256) { $g.DrawImage($bmp, 4, 4, $w, $w) }
    else { $g.DrawImage($bmp, 270, $y, $w, $w); $y += $w + 6 }
}
$canvas.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
Write-Output "Wrote $Out"
