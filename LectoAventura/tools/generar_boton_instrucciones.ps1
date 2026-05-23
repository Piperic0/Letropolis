$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.Drawing

$root = Join-Path (Get-Location) "Assets\Resources\Portada"
New-Item -ItemType Directory -Force -Path $root | Out-Null

function New-SolidBrush([string]$hex) {
    return New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($hex))
}

function Fill-RoundedRect {
    param(
        [System.Drawing.Graphics]$Graphics,
        [System.Drawing.Brush]$Brush,
        [float]$X,
        [float]$Y,
        [float]$Width,
        [float]$Height,
        [float]$Radius
    )

    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $diameter = $Radius * 2
    $path.AddArc($X, $Y, $diameter, $diameter, 180, 90)
    $path.AddArc($X + $Width - $diameter, $Y, $diameter, $diameter, 270, 90)
    $path.AddArc($X + $Width - $diameter, $Y + $Height - $diameter, $diameter, $diameter, 0, 90)
    $path.AddArc($X, $Y + $Height - $diameter, $diameter, $diameter, 90, 90)
    $path.CloseFigure()
    $Graphics.FillPath($Brush, $path)
    return $path
}

function Draw-OutlinedText {
    param(
        [System.Drawing.Graphics]$Graphics,
        [string]$Text,
        [System.Drawing.Font]$Font,
        [string]$MainColorHex,
        [string]$OutlineColorHex,
        [float]$X,
        [float]$Y,
        [System.Drawing.StringFormat]$Format,
        [float]$Width,
        [float]$Height
    )

    $outlineBrush = New-SolidBrush $OutlineColorHex
    foreach ($offsetX in -3..3) {
        foreach ($offsetY in -3..3) {
            if ($offsetX -eq 0 -and $offsetY -eq 0) { continue }
            $Graphics.DrawString($Text, $Font, $outlineBrush, (New-Object System.Drawing.RectangleF ($X + $offsetX), ($Y + $offsetY), $Width, $Height), $Format)
        }
    }

    $mainBrush = New-SolidBrush $MainColorHex
    $Graphics.DrawString($Text, $Font, $mainBrush, (New-Object System.Drawing.RectangleF $X, $Y, $Width, $Height), $Format)
    $outlineBrush.Dispose()
    $mainBrush.Dispose()
}

$bitmap = New-Object System.Drawing.Bitmap 760, 210
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit

$shadowBrush = New-SolidBrush "#55306CB5"
$shadowPath = Fill-RoundedRect -Graphics $graphics -Brush $shadowBrush -X 28 -Y 30 -Width 640 -Height 120 -Radius 34
$shadowBrush.Dispose()
$shadowPath.Dispose()

$borderBrush = New-SolidBrush "#FFF8EC"
$borderPath = Fill-RoundedRect -Graphics $graphics -Brush $borderBrush -X 20 -Y 18 -Width 644 -Height 124 -Radius 36
$borderBrush.Dispose()
$borderPath.Dispose()

$buttonRect = New-Object System.Drawing.Rectangle 30, 24, 624, 110
$gradient = New-Object System.Drawing.Drawing2D.LinearGradientBrush $buttonRect, ([System.Drawing.ColorTranslator]::FromHtml("#2797FF")), ([System.Drawing.ColorTranslator]::FromHtml("#1267D8")), 90
$buttonPath = Fill-RoundedRect -Graphics $graphics -Brush $gradient -X 30 -Y 24 -Width 624 -Height 110 -Radius 32
$gradient.Dispose()

$borderPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#8DDBFF")), 4
$graphics.DrawPath($borderPen, $buttonPath)
$borderPen.Dispose()
$buttonPath.Dispose()

$shineBrush = New-SolidBrush "#5BFFFFFF"
$shinePath = Fill-RoundedRect -Graphics $graphics -Brush $shineBrush -X 58 -Y 30 -Width 568 -Height 24 -Radius 14
$shineBrush.Dispose()
$shinePath.Dispose()

$iconCircleBrush = New-SolidBrush "#FFF5E8"
$iconCirclePath = Fill-RoundedRect -Graphics $graphics -Brush $iconCircleBrush -X 64 -Y 44 -Width 88 -Height 70 -Radius 34
$iconCircleBrush.Dispose()
$iconCirclePath.Dispose()

$houseBrush = New-SolidBrush "#1A69D6"
$roofPoints = @(
    [System.Drawing.Point]::new(84, 82),
    [System.Drawing.Point]::new(108, 60),
    [System.Drawing.Point]::new(132, 82)
)
$graphics.FillPolygon($houseBrush, $roofPoints)
$graphics.FillRectangle($houseBrush, 92, 82, 32, 22)
$doorBrush = New-SolidBrush "#FFF5E8"
$graphics.FillRectangle($doorBrush, 104, 88, 8, 16)
$houseBrush.Dispose()
$doorBrush.Dispose()

$font = New-Object System.Drawing.Font("Arial", 38, [System.Drawing.FontStyle]::Bold)
$format = New-Object System.Drawing.StringFormat
$format.Alignment = [System.Drawing.StringAlignment]::Center
$format.LineAlignment = [System.Drawing.StringAlignment]::Center
Draw-OutlinedText -Graphics $graphics -Text "VOLVER" -Font $font -MainColorHex "#FFFFFF" -OutlineColorHex "#154A93" -X 176 -Y 26 -Format $format -Width 404 -Height 100

$font.Dispose()
$format.Dispose()
$graphics.Dispose()

$path = Join-Path $root "instrucciones_boton_volver.png"
$bitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
$bitmap.Dispose()

Write-Output "Boton de instrucciones generado en $path"
