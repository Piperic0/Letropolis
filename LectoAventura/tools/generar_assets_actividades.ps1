$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.Drawing

$root = Join-Path (Get-Location) "Assets\Resources\Actividades"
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

    return @{
        Bitmap = $bitmap
        Graphics = $graphics
    }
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
    param(
        [System.Drawing.Bitmap]$Bitmap,
        [string]$Path
    )

    $Bitmap.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    $Bitmap.Dispose()
}

function Draw-ActivityButton {
    param(
        [string]$OutputPath,
        [string]$BaseColor,
        [string]$TopColor
    )

    $canvas = New-Canvas -Width 700 -Height 210
    $bitmap = $canvas.Bitmap
    $graphics = $canvas.Graphics

    $shadowBrush = New-SolidBrush "#4A290E00"
    $shadowPath = Fill-RoundedRect -Graphics $graphics -Brush $shadowBrush -X 28 -Y 34 -Width 644 -Height 118 -Radius 40
    $shadowBrush.Dispose()
    $shadowPath.Dispose()

    $outlineBrush = New-SolidBrush "#FFF5E6"
    $outlinePath = Fill-RoundedRect -Graphics $graphics -Brush $outlineBrush -X 18 -Y 18 -Width 648 -Height 122 -Radius 42
    $outlineBrush.Dispose()
    $outlinePath.Dispose()

    $buttonRect = New-Object System.Drawing.Rectangle 28, 24, 628, 108
    $gradient = New-Object System.Drawing.Drawing2D.LinearGradientBrush $buttonRect, ([System.Drawing.ColorTranslator]::FromHtml($TopColor)), ([System.Drawing.ColorTranslator]::FromHtml($BaseColor)), 90
    $buttonPath = Fill-RoundedRect -Graphics $graphics -Brush $gradient -X 28 -Y 24 -Width 628 -Height 108 -Radius 36
    $gradient.Dispose()

    $borderPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#FFFFFF")), 3
    $graphics.DrawPath($borderPen, $buttonPath)
    $borderPen.Dispose()
    $buttonPath.Dispose()

    $shineBrush = New-SolidBrush "#64FFFFFF"
    $shinePath = Fill-RoundedRect -Graphics $graphics -Brush $shineBrush -X 56 -Y 30 -Width 572 -Height 28 -Radius 18
    $shineBrush.Dispose()
    $shinePath.Dispose()

    $graphics.Dispose()
    Save-Bitmap -Bitmap $bitmap -Path $OutputPath
}

$canvas = New-Canvas -Width 1600 -Height 900
$bitmap = $canvas.Bitmap
$graphics = $canvas.Graphics

$wallRect = New-Object System.Drawing.Rectangle 0, 0, 1600, 900
$wallGradient = New-Object System.Drawing.Drawing2D.LinearGradientBrush $wallRect, ([System.Drawing.ColorTranslator]::FromHtml("#89D9FF")), ([System.Drawing.ColorTranslator]::FromHtml("#63BFF3")), 90
$graphics.FillRectangle($wallGradient, 0, 0, 1600, 900)
$wallGradient.Dispose()

$floorBrush = New-SolidBrush "#E7B86A"
$graphics.FillRectangle($floorBrush, 0, 760, 1600, 140)
$floorBrush.Dispose()

$floorShade = New-SolidBrush "#D9A85D"
foreach ($x in 0..10) {
    $graphics.FillRectangle($floorShade, $x * 155, 762, 5, 136)
}
$floorShade.Dispose()

$windowFrame = New-SolidBrush "#FFF4E8"
$graphics.FillRectangle($windowFrame, 16, 66, 160, 460)
$graphics.FillRectangle($windowFrame, 74, 66, 10, 460)
$graphics.FillRectangle($windowFrame, 16, 284, 160, 10)
$windowFrame.Dispose()

$windowSky = New-SolidBrush "#C9F2FF"
$graphics.FillRectangle($windowSky, 28, 78, 136, 436)
$windowSky.Dispose()

$windowHill = New-SolidBrush "#92DA6A"
$graphics.FillEllipse($windowHill, -4, 360, 210, 160)
$windowHill.Dispose()

$shelfBrush = New-SolidBrush "#A36227"
$graphics.FillRectangle($shelfBrush, 212, 154, 190, 22)
$graphics.FillRectangle($shelfBrush, 1308, 526, 242, 22)
$shelfBrush.Dispose()

foreach ($book in @(
    @(236, 92, 28, 60, "#3757C8"),
    @(272, 102, 24, 50, "#69B935"),
    @(304, 108, 30, 44, "#F09F2E"),
    @(1340, 560, 28, 80, "#C7A220"),
    @(1374, 575, 30, 65, "#7E55D8"),
    @(1412, 570, 28, 70, "#6BC0FF"),
    @(1448, 582, 24, 58, "#59B86C")
)) {
    $brush = New-SolidBrush $book[4]
    $graphics.FillRectangle($brush, $book[0], $book[1], $book[2], $book[3])
    $brush.Dispose()
}

foreach ($plant in @(
    @(284, 152, 32, 42, "#FDBB2D", "#36B56D"),
    @(1368, 522, 42, 56, "#8E67E8", "#32AF64"),
    @(176, 470, 54, 70, "#8E67E8", "#39B867"),
    @(258, 662, 70, 86, "#F0B534", "#3BAF61")
)) {
    $pot = New-SolidBrush $plant[3]
    $graphics.FillRectangle($pot, $plant[0], $plant[1], $plant[2], $plant[3])
    $pot.Dispose()
    $leaf = New-SolidBrush $plant[4]
    $graphics.FillEllipse($leaf, $plant[0] - 10, $plant[1] - 34, $plant[2] + 20, 40)
    $graphics.FillEllipse($leaf, $plant[0] + 6, $plant[1] - 54, $plant[2] - 12, 44)
    $leaf.Dispose()
}

$chairBrush = New-SolidBrush "#2C67D0"
$chairPath = Fill-RoundedRect -Graphics $graphics -Brush $chairBrush -X 18 -Y 614 -Width 220 -Height 182 -Radius 48
$chairBrush.Dispose()
$chairPath.Dispose()

$starBrush = New-SolidBrush "#FFD553"
$starPoints = @(
    [System.Drawing.PointF]::new(108, 636),
    [System.Drawing.PointF]::new(126, 672),
    [System.Drawing.PointF]::new(166, 678),
    [System.Drawing.PointF]::new(137, 703),
    [System.Drawing.PointF]::new(145, 741),
    [System.Drawing.PointF]::new(108, 720),
    [System.Drawing.PointF]::new(70, 741),
    [System.Drawing.PointF]::new(80, 703),
    [System.Drawing.PointF]::new(50, 678),
    [System.Drawing.PointF]::new(90, 672)
)
$graphics.FillPolygon($starBrush, $starPoints)
$starBrush.Dispose()

$boardShadow = New-SolidBrush "#2F5C8A55"
$boardShadowPath = Fill-RoundedRect -Graphics $graphics -Brush $boardShadow -X 424 -Y 164 -Width 772 -Height 556 -Radius 56
$boardShadow.Dispose()
$boardShadowPath.Dispose()

$boardBrush = New-SolidBrush "#FFF8EE"
$boardPath = Fill-RoundedRect -Graphics $graphics -Brush $boardBrush -X 410 -Y 150 -Width 780 -Height 560 -Radius 56
$boardBrush.Dispose()

$boardPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#A2D0F6")), 4
$graphics.DrawPath($boardPen, $boardPath)
$boardPen.Dispose()
$boardPath.Dispose()

$bubbleBrush = New-SolidBrush "#FFF7EF"
$bubblePath = Fill-RoundedRect -Graphics $graphics -Brush $bubbleBrush -X 276 -Y 252 -Width 96 -Height 74 -Radius 30
$bubbleBrush.Dispose()
$bubblePath.Dispose()

$cloudPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#2A6BD6")), 5
$graphics.DrawArc($cloudPen, 292, 272, 20, 18, 180, 180)
$graphics.DrawArc($cloudPen, 306, 264, 22, 22, 180, 180)
$graphics.DrawArc($cloudPen, 324, 270, 20, 18, 180, 180)
$graphics.DrawLine($cloudPen, 292, 281, 344, 281)
$cloudPen.Dispose()

foreach ($dot in @(
    @(1114, 84, 74, "#9557E5"),
    @(1262, 126, 24, "#F0BA1E"),
    @(1470, 104, 22, "#B760D4"),
    @(1128, 594, 96, "#8A52E1"),
    @(1280, 208, 48, "#6FB935"),
    @(1506, 212, 20, "#7FBF2F"),
    @(1472, 244, 26, "#7F4EDC")
)) {
    $brush = New-SolidBrush $dot[3]
    $graphics.FillEllipse($brush, $dot[0], $dot[1], $dot[2], $dot[2])
    $brush.Dispose()
}

$lampBrush = New-SolidBrush "#FFD638"
$graphics.FillEllipse($lampBrush, 1398, 322, 72, 72)
$lampBrush.Dispose()
$lampBase = New-SolidBrush "#2B7BE4"
$graphics.FillEllipse($lampBase, 1422, 382, 26, 54)
$lampBase.Dispose()

$booksBrush = New-SolidBrush "#E35D89"
$graphics.FillRectangle($booksBrush, 96, 846, 88, 20)
$booksBrush.Dispose()
$booksBrush2 = New-SolidBrush "#74C22E"
$graphics.FillRectangle($booksBrush2, 112, 870, 98, 18)
$booksBrush2.Dispose()

foreach ($cube in @(
    @(332, 748, 68, 68, "#FFFFFF"),
    @(402, 748, 68, 68, "#FFF6E8")
)) {
    $brush = New-SolidBrush $cube[3]
    $graphics.FillRectangle($brush, $cube[0], $cube[1], $cube[2], $cube[2])
    $brush.Dispose()
}

$fontCube = New-Object System.Drawing.Font("Arial", 54, [System.Drawing.FontStyle]::Bold)
$graphics.DrawString("A", $fontCube, (New-SolidBrush "#F28C1C"), 340, 748)
$graphics.DrawString("C", $fontCube, (New-SolidBrush "#5AAA37"), 410, 748)
$fontCube.Dispose()

$mascotBrush = New-SolidBrush "#F88FAF"
$graphics.FillEllipse($mascotBrush, 1188, 638, 142, 126)
$mascotBrush.Dispose()
$eyeBrush = New-SolidBrush "#FFFFFF"
$graphics.FillEllipse($eyeBrush, 1230, 680, 26, 36)
$graphics.FillEllipse($eyeBrush, 1270, 680, 26, 36)
$eyeBrush.Dispose()
$pupilBrush = New-SolidBrush "#2A1B30"
$graphics.FillEllipse($pupilBrush, 1238, 693, 10, 14)
$graphics.FillEllipse($pupilBrush, 1278, 693, 10, 14)
$pupilBrush.Dispose()
$armPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#7E4EDB"), 10)
$graphics.DrawLine($armPen, 1208, 726, 1168, 682)
$graphics.DrawLine($armPen, 1310, 726, 1346, 674)
$graphics.DrawLine($armPen, 1230, 760, 1216, 818)
$graphics.DrawLine($armPen, 1288, 760, 1300, 818)
$armPen.Dispose()
$mouthPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#AE4369")), 5
$graphics.DrawArc($mouthPen, 1244, 714, 36, 18, 0, 180)
$mouthPen.Dispose()

$chalkBoard = New-SolidBrush "#3B2A22"
$chalkPath = Fill-RoundedRect -Graphics $graphics -Brush $chalkBoard -X 1356 -Y 606 -Width 176 -Height 204 -Radius 18
$chalkBoard.Dispose()
$framePen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#9D5B26")), 10
$graphics.DrawPath($framePen, $chalkPath)
$framePen.Dispose()
$chalkPath.Dispose()

$fontText = New-Object System.Drawing.Font("Arial", 26, [System.Drawing.FontStyle]::Bold)
$graphics.DrawString("Aprender", $fontText, (New-SolidBrush "#FFFFFF"), 1392, 648)
$graphics.DrawString("es descubrir", $fontText, (New-SolidBrush "#FFFFFF"), 1378, 686)
$graphics.DrawString("algo", $fontText, (New-SolidBrush "#FFFFFF"), 1410, 724)
$graphics.DrawString("increible", $fontText, (New-SolidBrush "#FFE14A"), 1394, 760)
$fontText.Dispose()

$graphics.Dispose()
Save-Bitmap -Bitmap $bitmap -Path (Join-Path $root "actividad_fondo.png")

Draw-ActivityButton -OutputPath (Join-Path $root "actividad_boton_respuesta.png") -BaseColor "#FDBE55" -TopColor "#FFE08E"
Draw-ActivityButton -OutputPath (Join-Path $root "actividad_boton_accion.png") -BaseColor "#78CA20" -TopColor "#AEEE41"
Draw-ActivityButton -OutputPath (Join-Path $root "actividad_boton_volver.png") -BaseColor "#8E63E3" -TopColor "#B18AFA"

Write-Output "Assets de actividades generados en $root"
