param(
    [string]$OutputDir = "WindowsFormsApp1\Resources\WaterTank",
    [int]$Size = 256
)

$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.Drawing

if ([string]::IsNullOrWhiteSpace($PSScriptRoot)) {
    $root = (Get-Location).Path
} else {
    $root = Split-Path -Parent $PSScriptRoot
}
$outPath = Join-Path $root $OutputDir
New-Item -ItemType Directory -Force -Path $outPath | Out-Null

function New-RoundedRectPath {
    param(
        [System.Drawing.RectangleF]$Rect,
        [float]$Radius
    )

    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $diameter = $Radius * 2
    $arc = New-Object System.Drawing.RectangleF($Rect.X, $Rect.Y, $diameter, $diameter)

    $path.AddArc($arc, 180, 90)
    $arc.X = $Rect.Right - $diameter
    $path.AddArc($arc, 270, 90)
    $arc.Y = $Rect.Bottom - $diameter
    $path.AddArc($arc, 0, 90)
    $arc.X = $Rect.X
    $path.AddArc($arc, 90, 90)
    $path.CloseFigure()
    return $path
}

function New-WavePath {
    param(
        [float]$Left,
        [float]$Top,
        [float]$Width,
        [float]$Bottom,
        [float]$Amplitude,
        [float]$Phase
    )

    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $points = New-Object System.Collections.Generic.List[System.Drawing.PointF]

    for ($i = 0; $i -le 96; $i++) {
        $x = $Left + ($Width * $i / 96.0)
        $y = $Top + [Math]::Sin(($i / 96.0 * [Math]::PI * 2) + $Phase) * $Amplitude
        $points.Add((New-Object System.Drawing.PointF([float]$x, [float]$y)))
    }

    $path.AddCurve($points.ToArray(), 0.35)
    $path.AddLine($Left + $Width, $Top, $Left + $Width, $Bottom)
    $path.AddLine($Left + $Width, $Bottom, $Left, $Bottom)
    $path.AddLine($Left, $Bottom, $Left, $Top)
    $path.CloseFigure()
    return $path
}

$fontFamily = "Segoe UI"

foreach ($percent in 10,20,30,40,50,60,70,80,90,100) {
    $bitmap = New-Object System.Drawing.Bitmap($Size, $Size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit
    $graphics.Clear([System.Drawing.Color]::Transparent)

    $scale = $Size / 256.0
    $tankRect = New-Object System.Drawing.RectangleF(
        [float](58 * $scale),
        [float](18 * $scale),
        [float](140 * $scale),
        [float](194 * $scale)
    )
    $innerRect = New-Object System.Drawing.RectangleF(
        [float](72 * $scale),
        [float](35 * $scale),
        [float](112 * $scale),
        [float](160 * $scale)
    )

    $tankPath = New-RoundedRectPath -Rect $tankRect -Radius ([float](22 * $scale))
    $innerPath = New-RoundedRectPath -Rect $innerRect -Radius ([float](15 * $scale))

    $shadowBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(45, 0, 0, 0))
    $shadowRect = New-Object System.Drawing.RectangleF(
        [float]($tankRect.X + 5 * $scale),
        [float]($tankRect.Y + 7 * $scale),
        [float]$tankRect.Width,
        [float]$tankRect.Height
    )
    $shadowPath = New-RoundedRectPath -Rect $shadowRect -Radius ([float](22 * $scale))
    $graphics.FillPath($shadowBrush, $shadowPath)

    $bodyBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        $tankRect,
        [System.Drawing.Color]::FromArgb(242, 252, 255, 255),
        [System.Drawing.Color]::FromArgb(242, 215, 225, 232),
        [System.Drawing.Drawing2D.LinearGradientMode]::Horizontal
    )
    $graphics.FillPath($bodyBrush, $tankPath)

    $rimPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 65, 84, 96), [float](5 * $scale))
    $rimPen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    $graphics.DrawPath($rimPen, $tankPath)

    $glassBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(72, 255, 255, 255))
    $graphics.FillPath($glassBrush, $innerPath)

    $fillHeight = $innerRect.Height * ($percent / 100.0)
    $waterTop = $innerRect.Bottom - $fillHeight
    $wavePath = New-WavePath `
        -Left $innerRect.X `
        -Top ([float]$waterTop) `
        -Width $innerRect.Width `
        -Bottom $innerRect.Bottom `
        -Amplitude ([float](4 * $scale)) `
        -Phase ($percent / 100.0 * [Math]::PI)

    $graphics.SetClip($innerPath)
    $waterBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        $innerRect,
        [System.Drawing.Color]::FromArgb(235, 39, 189, 238),
        [System.Drawing.Color]::FromArgb(245, 0, 101, 214),
        [System.Drawing.Drawing2D.LinearGradientMode]::Vertical
    )
    $graphics.FillPath($waterBrush, $wavePath)

    $highlightBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(55, 255, 255, 255))
    $highlightRect = New-Object System.Drawing.RectangleF(
        [float]($innerRect.X + 12 * $scale),
        [float]($innerRect.Y + 8 * $scale),
        [float](18 * $scale),
        [float]($innerRect.Height - 18 * $scale)
    )
    $graphics.FillEllipse($highlightBrush, $highlightRect)
    $graphics.ResetClip()

    $innerPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(180, 88, 111, 126), [float](2 * $scale))
    $graphics.DrawPath($innerPen, $innerPath)

    $baseBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 73, 86, 96))
    $baseRect = New-Object System.Drawing.RectangleF([float](77 * $scale), [float](214 * $scale), [float](102 * $scale), [float](12 * $scale))
    $basePath = New-RoundedRectPath -Rect $baseRect -Radius ([float](6 * $scale))
    $graphics.FillPath($baseBrush, $basePath)

    $label = "$percent%"
    $font = New-Object System.Drawing.Font($fontFamily, [float](24 * $scale), [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
    $labelBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 36, 46, 54))
    $format = New-Object System.Drawing.StringFormat
    $format.Alignment = [System.Drawing.StringAlignment]::Center
    $format.LineAlignment = [System.Drawing.StringAlignment]::Center
    $labelRect = New-Object System.Drawing.RectangleF([float](0), [float](226 * $scale), [float]$Size, [float](28 * $scale))
    $graphics.DrawString($label, $font, $labelBrush, $labelRect, $format)

    $fileName = "water_tank_{0:D3}.png" -f $percent
    $filePath = Join-Path $outPath $fileName
    $bitmap.Save($filePath, [System.Drawing.Imaging.ImageFormat]::Png)

    $format.Dispose()
    $font.Dispose()
    $labelBrush.Dispose()
    $baseBrush.Dispose()
    $innerPen.Dispose()
    $highlightBrush.Dispose()
    $waterBrush.Dispose()
    $wavePath.Dispose()
    $glassBrush.Dispose()
    $rimPen.Dispose()
    $bodyBrush.Dispose()
    $shadowPath.Dispose()
    $shadowBrush.Dispose()
    $innerPath.Dispose()
    $tankPath.Dispose()
    $graphics.Dispose()
    $bitmap.Dispose()
}

Write-Host "Generated 10 water tank PNG files in $outPath"

