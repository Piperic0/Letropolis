$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.Drawing

$root = Join-Path (Get-Location) "Assets\Resources\Portada"
New-Item -ItemType Directory -Force -Path $root | Out-Null

function New-SolidBrush([string]$hex) {
    return New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($hex))
}

function New-Canvas {
    param([int]$Width, [int]$Height)
    $bitmap = New-Object System.Drawing.Bitmap $Width, $Height
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    return @{ Bitmap = $bitmap; Graphics = $graphics }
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

function Save-Bitmap {
    param([System.Drawing.Bitmap]$Bitmap, [string]$Path)
    $Bitmap.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    $Bitmap.Dispose()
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
    foreach ($offsetX in -4..4) {
        foreach ($offsetY in -4..4) {
            if ($offsetX -eq 0 -and $offsetY -eq 0) { continue }
            $Graphics.DrawString($Text, $Font, $outlineBrush, (New-Object System.Drawing.RectangleF ($X + $offsetX), ($Y + $offsetY), $Width, $Height), $Format)
        }
    }
    $mainBrush = New-SolidBrush $MainColorHex
    $Graphics.DrawString($Text, $Font, $mainBrush, (New-Object System.Drawing.RectangleF $X, $Y, $Width, $Height), $Format)
    $outlineBrush.Dispose()
    $mainBrush.Dispose()
}

$canvas = New-Canvas -Width 1600 -Height 900
$bitmap = $canvas.Bitmap
$graphics = $canvas.Graphics

$bgRect = New-Object System.Drawing.Rectangle 0, 0, 1600, 900
$bgGradient = New-Object System.Drawing.Drawing2D.LinearGradientBrush $bgRect, ([System.Drawing.ColorTranslator]::FromHtml("#91D9FF")), ([System.Drawing.ColorTranslator]::FromHtml("#4BA6E8")), 90
$graphics.FillRectangle($bgGradient, 0, 0, 1600, 900)
$bgGradient.Dispose()

$floorBrush = New-SolidBrush "#E7BA73"
$graphics.FillRectangle($floorBrush, 0, 770, 1600, 130)
$floorBrush.Dispose()

$windowFrame = New-SolidBrush "#FFF7EC"
$graphics.FillRectangle($windowFrame, 16, 70, 150, 420)
$graphics.FillRectangle($windowFrame, 68, 70, 10, 420)
$graphics.FillRectangle($windowFrame, 16, 270, 150, 10)
$windowFrame.Dispose()

$windowSky = New-SolidBrush "#D2F3FF"
$graphics.FillRectangle($windowSky, 28, 82, 126, 396)
$windowSky.Dispose()

$cloudBrush = New-SolidBrush "#FFFFFF"
$graphics.FillEllipse($cloudBrush, 1410, 54, 110, 68)
$graphics.Dispose()
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$cloudBrush.Dispose()

$mainPanelBrush = New-SolidBrush "#FFF8EF"
$mainPanelPath = Fill-RoundedRect -Graphics $graphics -Brush $mainPanelBrush -X 460 -Y 354 -Width 680 -Height 300 -Radius 42
$mainPanelBrush.Dispose()
$mainPanelPath.Dispose()

$shelfBrush = New-SolidBrush "#9B5E25"
$graphics.FillRectangle($shelfBrush, 1318, 562, 170, 180)
$shelfBrush.Dispose()

$bookColors = @("#873ED8","#E54D60","#5A8EF2","#59B86C","#F1B12F")
$bookX = 1340
foreach ($bookColor in $bookColors) {
    $b = New-SolidBrush $bookColor
    $graphics.FillRectangle($b, $bookX, 612, 22, 86)
    $b.Dispose()
    $bookX += 28
}

$owlBrush = New-SolidBrush "#2F88F7"
$graphics.FillEllipse($owlBrush, 120, 608, 170, 166)
$owlBrush.Dispose()
$brainBrush = New-SolidBrush "#F88FAF"
$graphics.FillEllipse($brainBrush, 1170, 648, 150, 136)
$brainBrush.Dispose()
$starBrush = New-SolidBrush "#FFD23D"
$starPoints = @(
    [System.Drawing.PointF]::new(800, 586),
    [System.Drawing.PointF]::new(818, 622),
    [System.Drawing.PointF]::new(858, 628),
    [System.Drawing.PointF]::new(828, 652),
    [System.Drawing.PointF]::new(838, 690),
    [System.Drawing.PointF]::new(800, 669),
    [System.Drawing.PointF]::new(762, 690),
    [System.Drawing.PointF]::new(772, 652),
    [System.Drawing.PointF]::new(742, 628),
    [System.Drawing.PointF]::new(782, 622)
)
$graphics.FillPolygon($starBrush, $starPoints)
$starBrush.Dispose()

$logoFont = New-Object System.Drawing.Font("Arial", 78, [System.Drawing.FontStyle]::Bold)
$format = New-Object System.Drawing.StringFormat
$format.Alignment = [System.Drawing.StringAlignment]::Center
$format.LineAlignment = [System.Drawing.StringAlignment]::Center
Draw-OutlinedText -Graphics $graphics -Text "HAS TERMINADO" -Font $logoFont -MainColorHex "#0F4BA1" -OutlineColorHex "#FFF8EF" -X 360 -Y 96 -Format $format -Width 900 -Height 100
Draw-OutlinedText -Graphics $graphics -Text "LA ACTIVIDAD!" -Font $logoFont -MainColorHex "#62C82A" -OutlineColorHex "#FFF8EF" -X 360 -Y 176 -Format $format -Width 900 -Height 100

$textFont = New-Object System.Drawing.Font("Arial", 38, [System.Drawing.FontStyle]::Bold)
Draw-OutlinedText -Graphics $graphics -Text "EXCELENTE TRABAJO!" -Font $textFont -MainColorHex "#1A84E4" -OutlineColorHex "#FFF8EF" -X 470 -Y 412 -Format $format -Width 660 -Height 56
$textFont2 = New-Object System.Drawing.Font("Arial", 28, [System.Drawing.FontStyle]::Bold)
Draw-OutlinedText -Graphics $graphics -Text "Sigue aprendiendo y" -Font $textFont2 -MainColorHex "#174384" -OutlineColorHex "#FFF8EF" -X 520 -Y 490 -Format $format -Width 560 -Height 44
Draw-OutlinedText -Graphics $graphics -Text "descubriendo un mundo increible." -Font $textFont2 -MainColorHex "#174384" -OutlineColorHex "#FFF8EF" -X 470 -Y 542 -Format $format -Width 660 -Height 44

$graphics.Dispose()
Save-Bitmap -Bitmap $bitmap -Path (Join-Path $root "fin_actividad_fondo.png")

$buttonCanvas = New-Canvas -Width 760 -Height 210
$buttonBitmap = $buttonCanvas.Bitmap
$buttonGraphics = $buttonCanvas.Graphics

$shadowBrush = New-SolidBrush "#4A2B1000"
$shadowPath = Fill-RoundedRect -Graphics $buttonGraphics -Brush $shadowBrush -X 28 -Y 28 -Width 644 -Height 118 -Radius 34
$shadowBrush.Dispose()
$shadowPath.Dispose()

$borderBrush = New-SolidBrush "#FFF8ED"
$borderPath = Fill-RoundedRect -Graphics $buttonGraphics -Brush $borderBrush -X 20 -Y 16 -Width 648 -Height 122 -Radius 36
$borderBrush.Dispose()
$borderPath.Dispose()

$fillBrush = New-SolidBrush "#FFF8EE"
$fillPath = Fill-RoundedRect -Graphics $buttonGraphics -Brush $fillBrush -X 30 -Y 24 -Width 628 -Height 108 -Radius 32
$borderPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#EAD8BE")), 4
$buttonGraphics.DrawPath($borderPen, $fillPath)
$borderPen.Dispose()
$fillBrush.Dispose()
$fillPath.Dispose()

$iconBrush = New-SolidBrush "#1F83E2"
$buttonGraphics.FillRectangle($iconBrush, 84, 66, 12, 34)
$buttonGraphics.FillRectangle($iconBrush, 104, 52, 12, 48)
$buttonGraphics.FillRectangle($iconBrush, 124, 38, 12, 62)
$iconBrush.Dispose()

$buttonFont = New-Object System.Drawing.Font("Arial", 38, [System.Drawing.FontStyle]::Bold)
$buttonFormat = New-Object System.Drawing.StringFormat
$buttonFormat.Alignment = [System.Drawing.StringAlignment]::Center
$buttonFormat.LineAlignment = [System.Drawing.StringAlignment]::Center
Draw-OutlinedText -Graphics $buttonGraphics -Text "VER RESULTADOS" -Font $buttonFont -MainColorHex "#134E9E" -OutlineColorHex "#FFF8EE" -X 170 -Y 28 -Format $buttonFormat -Width 400 -Height 96

$buttonFont.Dispose()
$buttonFormat.Dispose()
$buttonGraphics.Dispose()
Save-Bitmap -Bitmap $buttonBitmap -Path (Join-Path $root "fin_actividad_boton_resultados.png")

Write-Output "Assets de FinActividad generados en $root"

