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

function Save-Bitmap {
    param(
        [System.Drawing.Bitmap]$Bitmap,
        [string]$Path
    )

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
        [float]$Width = 1200,
        [float]$Height = 220
    )

    $outlineBrush = New-SolidBrush $OutlineColorHex
    foreach ($offsetX in -4..4) {
        foreach ($offsetY in -4..4) {
            if ($offsetX -eq 0 -and $offsetY -eq 0) {
                continue
            }

            $outlineRect = New-Object System.Drawing.RectangleF ($X + $offsetX), ($Y + $offsetY), $Width, $Height
            $Graphics.DrawString($Text, $Font, $outlineBrush, $outlineRect, $Format)
        }
    }

    $mainBrush = New-SolidBrush $MainColorHex
    $mainRect = New-Object System.Drawing.RectangleF $X, $Y, $Width, $Height
    $Graphics.DrawString($Text, $Font, $mainBrush, $mainRect, $Format)

    $outlineBrush.Dispose()
    $mainBrush.Dispose()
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

function Draw-Cloud {
    param(
        [System.Drawing.Graphics]$Graphics,
        [float]$X,
        [float]$Y,
        [float]$Scale
    )

    $cloudBrush = New-SolidBrush "#F3FDFF"
    $Graphics.FillEllipse($cloudBrush, $X, $Y + (16 * $Scale), 110 * $Scale, 54 * $Scale)
    $Graphics.FillEllipse($cloudBrush, $X + (48 * $Scale), $Y, 92 * $Scale, 78 * $Scale)
    $Graphics.FillEllipse($cloudBrush, $X + (105 * $Scale), $Y + (14 * $Scale), 100 * $Scale, 58 * $Scale)
    $cloudBrush.Dispose()
}

function Draw-ButtonAsset {
    param(
        [string]$OutputPath,
        [string]$BaseColor,
        [string]$TopColor,
        [string]$Label,
        [string]$Icon
    )

    $canvas = New-Canvas -Width 860 -Height 170
    $bitmap = $canvas.Bitmap
    $graphics = $canvas.Graphics

    $shadowBrush = New-SolidBrush "#4F2A1200"
    $shadowPath = Fill-RoundedRect -Graphics $graphics -Brush $shadowBrush -X 26 -Y 24 -Width 800 -Height 116 -Radius 52
    $shadowBrush.Dispose()
    $shadowPath.Dispose()

    $outerBrush = New-SolidBrush "#FFF7E7"
    $outerPath = Fill-RoundedRect -Graphics $graphics -Brush $outerBrush -X 18 -Y 10 -Width 804 -Height 118 -Radius 54
    $outerBrush.Dispose()
    $outerPath.Dispose()

    $buttonRect = New-Object System.Drawing.Rectangle 28, 18, 784, 102
    $gradient = New-Object System.Drawing.Drawing2D.LinearGradientBrush $buttonRect, ([System.Drawing.ColorTranslator]::FromHtml($TopColor)), ([System.Drawing.ColorTranslator]::FromHtml($BaseColor)), 90
    $buttonPath = Fill-RoundedRect -Graphics $graphics -Brush $gradient -X 28 -Y 18 -Width 784 -Height 102 -Radius 48
    $gradient.Dispose()

    $borderPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#FFFFFF")), 3
    $graphics.DrawPath($borderPen, $buttonPath)
    $borderPen.Dispose()
    $buttonPath.Dispose()

    $shineBrush = New-SolidBrush "#5EFFFFFF"
    $shinePath = Fill-RoundedRect -Graphics $graphics -Brush $shineBrush -X 56 -Y 24 -Width 714 -Height 28 -Radius 18
    $shineBrush.Dispose()
    $shinePath.Dispose()

    $iconCircleBrush = New-SolidBrush "#FFF9EF"
    $iconCirclePath = Fill-RoundedRect -Graphics $graphics -Brush $iconCircleBrush -X 52 -Y 34 -Width 84 -Height 70 -Radius 34
    $iconCircleBrush.Dispose()
    $iconCirclePath.Dispose()

    $iconPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#7A4B1A")), 6
    switch ($Icon) {
        "play" {
            $iconBrush = New-SolidBrush "#78B913"
            $triangle = @(
                [System.Drawing.Point]::new(78, 48),
                [System.Drawing.Point]::new(78, 90),
                [System.Drawing.Point]::new(113, 69)
            )
            $graphics.FillPolygon($iconBrush, $triangle)
            $iconBrush.Dispose()
        }
        "book" {
            $graphics.DrawArc($iconPen, 60, 46, 30, 38, 270, 180)
            $graphics.DrawArc($iconPen, 92, 46, 30, 38, 90, 180)
            $graphics.DrawLine($iconPen, 91, 47, 91, 92)
            $graphics.DrawLine($iconPen, 68, 53, 87, 53)
            $graphics.DrawLine($iconPen, 95, 53, 114, 53)
        }
        "exit" {
            $graphics.DrawRectangle($iconPen, 64, 48, 22, 40)
            $graphics.DrawLine($iconPen, 88, 68, 118, 68)
            $graphics.DrawLine($iconPen, 103, 54, 118, 68)
            $graphics.DrawLine($iconPen, 103, 82, 118, 68)
        }
    }
    $iconPen.Dispose()

    $font = New-Object System.Drawing.Font("Arial", 40, [System.Drawing.FontStyle]::Bold)
    $format = New-Object System.Drawing.StringFormat
    $format.Alignment = [System.Drawing.StringAlignment]::Center
    $format.LineAlignment = [System.Drawing.StringAlignment]::Center
    Draw-OutlinedText -Graphics $graphics -Text $Label -Font $font -MainColorHex "#FFFFFF" -OutlineColorHex "#7C4D1A" -X 150 -Y 18 -Format $format -Width 610 -Height 100

    $font.Dispose()
    $format.Dispose()
    $graphics.Dispose()
    Save-Bitmap -Bitmap $bitmap -Path $OutputPath
}

function Draw-MenuButtonAsset {
    param(
        [string]$OutputPath,
        [string]$BaseColor,
        [string]$TopColor,
        [string]$Label,
        [string]$Icon
    )

    $canvas = New-Canvas -Width 900 -Height 182
    $bitmap = $canvas.Bitmap
    $graphics = $canvas.Graphics

    $shadowBrush = New-SolidBrush "#4B260E00"
    $shadowPath = Fill-RoundedRect -Graphics $graphics -Brush $shadowBrush -X 26 -Y 24 -Width 848 -Height 126 -Radius 56
    $shadowBrush.Dispose()
    $shadowPath.Dispose()

    $outerBrush = New-SolidBrush "#FFF7E7"
    $outerPath = Fill-RoundedRect -Graphics $graphics -Brush $outerBrush -X 18 -Y 10 -Width 852 -Height 128 -Radius 58
    $outerBrush.Dispose()
    $outerPath.Dispose()

    $buttonRect = New-Object System.Drawing.Rectangle 28, 18, 832, 112
    $gradient = New-Object System.Drawing.Drawing2D.LinearGradientBrush $buttonRect, ([System.Drawing.ColorTranslator]::FromHtml($TopColor)), ([System.Drawing.ColorTranslator]::FromHtml($BaseColor)), 90
    $buttonPath = Fill-RoundedRect -Graphics $graphics -Brush $gradient -X 28 -Y 18 -Width 832 -Height 112 -Radius 50
    $gradient.Dispose()

    $borderPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#FFFFFF")), 3
    $graphics.DrawPath($borderPen, $buttonPath)
    $borderPen.Dispose()
    $buttonPath.Dispose()

    $shineBrush = New-SolidBrush "#56FFFFFF"
    $shinePath = Fill-RoundedRect -Graphics $graphics -Brush $shineBrush -X 64 -Y 26 -Width 748 -Height 24 -Radius 16
    $shineBrush.Dispose()
    $shinePath.Dispose()

    $iconCircleBrush = New-SolidBrush "#FFF9EF"
    $iconCirclePath = Fill-RoundedRect -Graphics $graphics -Brush $iconCircleBrush -X 58 -Y 38 -Width 88 -Height 72 -Radius 36
    $iconCircleBrush.Dispose()
    $iconCirclePath.Dispose()

    switch ($Icon) {
        "eye" {
            $outlinePen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#6C451B")), 5
            $graphics.DrawArc($outlinePen, 72, 57, 60, 34, 0, 180)
            $graphics.DrawArc($outlinePen, 72, 57, 60, 34, 180, 180)
            $outlinePen.Dispose()
            $irisBrush = New-SolidBrush "#2487E8"
            $graphics.FillEllipse($irisBrush, 91, 59, 22, 28)
            $irisBrush.Dispose()
            $pupilBrush = New-SolidBrush "#12223F"
            $graphics.FillEllipse($pupilBrush, 98, 67, 8, 12)
            $pupilBrush.Dispose()
            $lightBrush = New-SolidBrush "#FFFFFF"
            $graphics.FillEllipse($lightBrush, 102, 66, 3, 3)
            $lightBrush.Dispose()
        }
        "ear" {
            $earPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#8D57D7")), 6
            $graphics.DrawArc($earPen, 86, 46, 28, 44, 240, 300)
            $graphics.DrawArc($earPen, 94, 58, 12, 18, 240, 290)
            $graphics.DrawArc($earPen, 118, 58, 14, 18, 300, 120)
            $graphics.DrawArc($earPen, 126, 52, 22, 30, 300, 100)
            $earPen.Dispose()
        }
        "home" {
            $houseBrush = New-SolidBrush "#F48D2A"
            $roofPoints = @(
                [System.Drawing.Point]::new(76, 74),
                [System.Drawing.Point]::new(102, 52),
                [System.Drawing.Point]::new(128, 74)
            )
            $graphics.FillPolygon($houseBrush, $roofPoints)
            $graphics.FillRectangle($houseBrush, 84, 74, 36, 24)
            $houseBrush.Dispose()
            $doorBrush = New-SolidBrush "#7B4920"
            $graphics.FillRectangle($doorBrush, 98, 80, 10, 18)
            $doorBrush.Dispose()
            $windowBrush = New-SolidBrush "#6BC9FF"
            $graphics.FillRectangle($windowBrush, 88, 80, 7, 7)
            $graphics.FillRectangle($windowBrush, 112, 80, 7, 7)
            $windowBrush.Dispose()
        }
    }

    $font = New-Object System.Drawing.Font("Arial", 40, [System.Drawing.FontStyle]::Bold)
    $format = New-Object System.Drawing.StringFormat
    $format.Alignment = [System.Drawing.StringAlignment]::Center
    $format.LineAlignment = [System.Drawing.StringAlignment]::Center
    Draw-OutlinedText -Graphics $graphics -Text $Label -Font $font -MainColorHex "#FFFDF5" -OutlineColorHex "#6B451A" -X 168 -Y 20 -Format $format -Width 620 -Height 106

    $font.Dispose()
    $format.Dispose()
    $graphics.Dispose()
    Save-Bitmap -Bitmap $bitmap -Path $OutputPath
}

$canvas = New-Canvas -Width 1600 -Height 900
$bitmap = $canvas.Bitmap
$graphics = $canvas.Graphics

$skyRect = New-Object System.Drawing.Rectangle 0, 0, 1600, 900
$skyGradient = New-Object System.Drawing.Drawing2D.LinearGradientBrush $skyRect, ([System.Drawing.ColorTranslator]::FromHtml("#8DE8FF")), ([System.Drawing.ColorTranslator]::FromHtml("#1AA8F7")), 90
$graphics.FillRectangle($skyGradient, 0, 0, 1600, 900)
$skyGradient.Dispose()

$farBrush = New-SolidBrush "#96E6DA"
$graphics.FillEllipse($farBrush, 40, 620, 500, 180)
$graphics.FillEllipse($farBrush, 1220, 600, 360, 160)
$graphics.FillEllipse($farBrush, 340, 640, 560, 160)
$farBrush.Dispose()

$waterBrush = New-SolidBrush "#71D6FF"
$graphics.FillEllipse($waterBrush, 440, 680, 430, 70)
$waterBrush.Dispose()

$hillBrush = New-SolidBrush "#8CE64A"
$graphics.FillEllipse($hillBrush, -80, 650, 920, 340)
$graphics.FillEllipse($hillBrush, 860, 630, 900, 360)
$hillBrush.Dispose()

$hillBrush2 = New-SolidBrush "#69C63B"
$graphics.FillEllipse($hillBrush2, -40, 730, 920, 260)
$graphics.FillEllipse($hillBrush2, 900, 720, 820, 260)
$hillBrush2.Dispose()

$path = New-Object System.Drawing.Drawing2D.GraphicsPath
$path.AddBezier([System.Drawing.Point]::new(620, 900), [System.Drawing.Point]::new(690, 770), [System.Drawing.Point]::new(760, 730), [System.Drawing.Point]::new(742, 600))
$path.AddBezier([System.Drawing.Point]::new(742, 600), [System.Drawing.Point]::new(735, 690), [System.Drawing.Point]::new(390, 760), [System.Drawing.Point]::new(180, 900))
$path.CloseFigure()
$pathBrush = New-Object System.Drawing.Drawing2D.PathGradientBrush $path
$pathBrush.CenterColor = [System.Drawing.ColorTranslator]::FromHtml("#FFD977")
$pathBrush.SurroundColors = @([System.Drawing.ColorTranslator]::FromHtml("#E6B957"))
$graphics.FillPath($pathBrush, $path)
$pathBrush.Dispose()
$path.Dispose()

$trunkBrush = New-SolidBrush "#8B521C"
$graphics.FillRectangle($trunkBrush, 40, 250, 95, 380)
$trunkBrush.Dispose()
$trunkShade = New-SolidBrush "#6B3E14"
$graphics.FillRectangle($trunkShade, 106, 250, 20, 380)
$trunkShade.Dispose()

foreach ($leaf in @(
    @(0, 20, 250, 180, "#56C718"),
    @(80, 10, 230, 170, "#68D61C"),
    @(10, 90, 270, 180, "#85E32C"),
    @(110, 90, 200, 160, "#55BC19")
)) {
    $brush = New-SolidBrush $leaf[4]
    $graphics.FillEllipse($brush, $leaf[0], $leaf[1], $leaf[2], $leaf[3])
    $brush.Dispose()
}

$ropePen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#6C441C")), 4
$graphics.DrawLine($ropePen, 64, 260, 64, 360)
$graphics.DrawLine($ropePen, 150, 260, 150, 360)
$ropePen.Dispose()

$signBrush = New-SolidBrush "#F6C056"
$signPath = Fill-RoundedRect -Graphics $graphics -Brush $signBrush -X 28 -Y 360 -Width 178 -Height 96 -Radius 16
$signBrush.Dispose()
$signPath.Dispose()

$abcFont = New-Object System.Drawing.Font("Arial", 32, [System.Drawing.FontStyle]::Bold)
$abcFormat = New-Object System.Drawing.StringFormat
$abcFormat.Alignment = [System.Drawing.StringAlignment]::Center
$abcFormat.LineAlignment = [System.Drawing.StringAlignment]::Center
$graphics.DrawString("A", $abcFont, (New-SolidBrush "#F5543B"), (New-Object System.Drawing.RectangleF 46, 372, 40, 70), $abcFormat)
$graphics.DrawString("B", $abcFont, (New-SolidBrush "#2A7DFF"), (New-Object System.Drawing.RectangleF 78, 372, 40, 70), $abcFormat)
$graphics.DrawString("C", $abcFont, (New-SolidBrush "#FFD22A"), (New-Object System.Drawing.RectangleF 112, 372, 40, 70), $abcFormat)

foreach ($book in @(
    @(88, 776, 140, 40, "#2670D5"),
    @(70, 818, 155, 40, "#D9445C"),
    @(52, 860, 165, 42, "#6EB52A")
)) {
    $brush = New-SolidBrush $book[4]
    $bookPath = Fill-RoundedRect -Graphics $graphics -Brush $brush -X $book[0] -Y $book[1] -Width $book[2] -Height $book[3] -Radius 10
    $brush.Dispose()
    $bookPath.Dispose()
    $paperBrush = New-SolidBrush "#FFF6DD"
    $graphics.FillRectangle($paperBrush, $book[0] + 78, $book[1] + 6, 54, $book[3] - 12)
    $paperBrush.Dispose()
}

Draw-Cloud -Graphics $graphics -X 1320 -Y 220 -Scale 1
Draw-Cloud -Graphics $graphics -X 250 -Y 550 -Scale 0.75

$starBrush = New-SolidBrush "#FFD55A"
$starPoints = @(
    [System.Drawing.PointF]::new(1260, 120),
    [System.Drawing.PointF]::new(1278, 155),
    [System.Drawing.PointF]::new(1318, 160),
    [System.Drawing.PointF]::new(1288, 185),
    [System.Drawing.PointF]::new(1298, 224),
    [System.Drawing.PointF]::new(1260, 202),
    [System.Drawing.PointF]::new(1222, 224),
    [System.Drawing.PointF]::new(1233, 185),
    [System.Drawing.PointF]::new(1202, 160),
    [System.Drawing.PointF]::new(1242, 155)
)
$graphics.FillPolygon($starBrush, $starPoints)
$starBrush.Dispose()

$roofBrush = New-SolidBrush "#EA6025"
$roofPoints = @(
    [System.Drawing.Point]::new(1130, 510),
    [System.Drawing.Point]::new(1320, 360),
    [System.Drawing.Point]::new(1495, 510)
)
$graphics.FillPolygon($roofBrush, $roofPoints)
$roofBrush.Dispose()

$topRoofBrush = New-SolidBrush "#D74D17"
$graphics.FillRectangle($topRoofBrush, 1180, 360, 280, 54)
$topRoofBrush.Dispose()

$houseBrush = New-SolidBrush "#F5C56D"
$graphics.FillRectangle($houseBrush, 1195, 480, 248, 210)
$houseBrush.Dispose()

$doorBrush = New-SolidBrush "#91531D"
$doorPath = Fill-RoundedRect -Graphics $graphics -Brush $doorBrush -X 1280 -Y 555 -Width 68 -Height 120 -Radius 18
$doorBrush.Dispose()
$doorPath.Dispose()

$windowBrush = New-SolidBrush "#3DA9F2"
$graphics.FillEllipse($windowBrush, 1288, 430, 58, 58)
$graphics.FillRectangle($windowBrush, 1388, 540, 42, 66)
$windowBrush.Dispose()

$trimBrush = New-SolidBrush "#7B4519"
$graphics.FillRectangle($trimBrush, 1418, 380, 18, 130)
$trimBrush.Dispose()

$mascotBrush = New-SolidBrush "#8A41E8"
$mascotPoints = @(
    [System.Drawing.Point]::new(1308, 890),
    [System.Drawing.Point]::new(1376, 680),
    [System.Drawing.Point]::new(1450, 890),
    [System.Drawing.Point]::new(1398, 890),
    [System.Drawing.Point]::new(1388, 838),
    [System.Drawing.Point]::new(1360, 838),
    [System.Drawing.Point]::new(1348, 890)
)
$graphics.FillPolygon($mascotBrush, $mascotPoints)
$mascotBrush.Dispose()

$eyeBrush = New-SolidBrush "#FFFFFF"
$graphics.FillEllipse($eyeBrush, 1360, 730, 28, 38)
$graphics.FillEllipse($eyeBrush, 1400, 730, 28, 38)
$eyeBrush.Dispose()
$pupilBrush = New-SolidBrush "#26163A"
$graphics.FillEllipse($pupilBrush, 1369, 743, 10, 14)
$graphics.FillEllipse($pupilBrush, 1409, 743, 10, 14)
$pupilBrush.Dispose()
$mouthPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#4A235E")), 5
$graphics.DrawArc($mouthPen, 1380, 782, 42, 20, 0, 180)
$mouthPen.Dispose()
$armPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml("#8A41E8")), 12
$graphics.DrawLine($armPen, 1338, 794, 1286, 736)
$graphics.DrawLine($armPen, 1424, 794, 1456, 846)
$armPen.Dispose()

$logoShadow = New-SolidBrush "#D8C7B2"
$logoShadowPath = Fill-RoundedRect -Graphics $graphics -Brush $logoShadow -X 448 -Y 62 -Width 706 -Height 212 -Radius 40
$logoShadow.Dispose()
$logoShadowPath.Dispose()
$logoBrush = New-SolidBrush "#FFF7E8"
$logoPath = Fill-RoundedRect -Graphics $graphics -Brush $logoBrush -X 430 -Y 48 -Width 740 -Height 230 -Radius 42
$logoBrush.Dispose()
$logoPath.Dispose()

$letterFont = New-Object System.Drawing.Font("Arial", 98, [System.Drawing.FontStyle]::Bold)
$letterFormat = New-Object System.Drawing.StringFormat
$letterFormat.Alignment = [System.Drawing.StringAlignment]::Center
$letterFormat.LineAlignment = [System.Drawing.StringAlignment]::Center

Draw-OutlinedText -Graphics $graphics -Text "L" -Font $letterFont -MainColorHex "#A74AE2" -OutlineColorHex "#FFF7E8" -X 492 -Y 88 -Format $letterFormat -Width 110 -Height 120
Draw-OutlinedText -Graphics $graphics -Text "E" -Font $letterFont -MainColorHex "#FFC625" -OutlineColorHex "#FFF7E8" -X 622 -Y 88 -Format $letterFormat -Width 110 -Height 120
Draw-OutlinedText -Graphics $graphics -Text "C" -Font $letterFont -MainColorHex "#287EF0" -OutlineColorHex "#FFF7E8" -X 760 -Y 88 -Format $letterFormat -Width 120 -Height 120
Draw-OutlinedText -Graphics $graphics -Text "T" -Font $letterFont -MainColorHex "#7AD81A" -OutlineColorHex "#FFF7E8" -X 910 -Y 88 -Format $letterFormat -Width 110 -Height 120
Draw-OutlinedText -Graphics $graphics -Text "O" -Font $letterFont -MainColorHex "#FF8718" -OutlineColorHex "#FFF7E8" -X 1042 -Y 88 -Format $letterFormat -Width 120 -Height 120

$woodBrush = New-SolidBrush "#D9983C"
$woodPath = Fill-RoundedRect -Graphics $graphics -Brush $woodBrush -X 520 -Y 246 -Width 560 -Height 108 -Radius 28
$woodBrush.Dispose()
$woodPath.Dispose()
$woodShade = New-SolidBrush "#C78231"
$graphics.FillRectangle($woodShade, 540, 300, 520, 18)
$woodShade.Dispose()

$adventureFont = New-Object System.Drawing.Font("Arial", 56, [System.Drawing.FontStyle]::Bold)
Draw-OutlinedText -Graphics $graphics -Text "AVENTURA" -Font $adventureFont -MainColorHex "#6F3715" -OutlineColorHex "#E9B56B" -X 560 -Y 258 -Format $letterFormat -Width 480 -Height 74

$subtitleFont = New-Object System.Drawing.Font("Arial", 34, [System.Drawing.FontStyle]::Bold)
Draw-OutlinedText -Graphics $graphics -Text "Aprende jugando con letras`ny sonidos" -Font $subtitleFont -MainColorHex "#133C7A" -OutlineColorHex "#D9F5FF" -X 450 -Y 350 -Format $letterFormat -Width 720 -Height 90

$graphics.Dispose()
Save-Bitmap -Bitmap $bitmap -Path (Join-Path $root "inicio_fondo.png")

$abcFont.Dispose()
$abcFormat.Dispose()
$letterFont.Dispose()
$letterFormat.Dispose()
$adventureFont.Dispose()
$subtitleFont.Dispose()

Draw-ButtonAsset -OutputPath (Join-Path $root "boton_empezar.png") -BaseColor "#64C507" -TopColor "#B8F02A" -Label "EMPEZAR" -Icon "play"
Draw-ButtonAsset -OutputPath (Join-Path $root "boton_instrucciones.png") -BaseColor "#F7AE13" -TopColor "#FFD64B" -Label "INSTRUCCIONES" -Icon "book"
Draw-ButtonAsset -OutputPath (Join-Path $root "boton_salir.png") -BaseColor "#E92323" -TopColor "#FF5959" -Label "SALIR" -Icon "exit"
Draw-MenuButtonAsset -OutputPath (Join-Path $root "menu_boton_visual.png") -BaseColor "#7BD019" -TopColor "#A9EA36" -Label "MODULO VISUAL" -Icon "eye"
Draw-MenuButtonAsset -OutputPath (Join-Path $root "menu_boton_escuchar.png") -BaseColor "#F3A91B" -TopColor "#FFD45B" -Label "MODULO ESCUCHAR" -Icon "ear"
Draw-MenuButtonAsset -OutputPath (Join-Path $root "menu_boton_volver.png") -BaseColor "#8F58D7" -TopColor "#B37AF1" -Label "VOLVER" -Icon "home"

Write-Output "Assets generados en $root"
