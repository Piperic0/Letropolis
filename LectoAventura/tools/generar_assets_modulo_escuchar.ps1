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

function Draw-EscucharButton {
    param(
        [string]$OutputPath,
        [string]$FillHex,
        [string]$BorderHex,
        [string]$ShadowHex,
        [int]$Width,
        [int]$Height
    )

    $canvas = New-Canvas -Width $Width -Height $Height
    $bitmap = $canvas.Bitmap
    $graphics = $canvas.Graphics

    $shadowBrush = New-SolidBrush $ShadowHex
    $shadowPath = Fill-RoundedRect -Graphics $graphics -Brush $shadowBrush -X 16 -Y 18 -Width ($Width - 32) -Height ($Height - 28) -Radius 28
    $shadowBrush.Dispose()
    $shadowPath.Dispose()

    $fillBrush = New-SolidBrush $FillHex
    $fillPath = Fill-RoundedRect -Graphics $graphics -Brush $fillBrush -X 10 -Y 10 -Width ($Width - 32) -Height ($Height - 32) -Radius 26
    $fillBrush.Dispose()

    $borderPen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml($BorderHex)), 4
    $graphics.DrawPath($borderPen, $fillPath)
    $borderPen.Dispose()
    $fillPath.Dispose()

    $shineBrush = New-SolidBrush "#55FFFFFF"
    $shinePath = Fill-RoundedRect -Graphics $graphics -Brush $shineBrush -X 30 -Y 18 -Width ($Width - 70) -Height 18 -Radius 10
    $shineBrush.Dispose()
    $shinePath.Dispose()

    $graphics.Dispose()
    Save-Bitmap -Bitmap $bitmap -Path $OutputPath
}

Draw-EscucharButton -OutputPath (Join-Path $root "modulo_escuchar_boton_principal.png") -FillHex "#FFF9F0" -BorderHex "#2D79D7" -ShadowHex "#2F1A4C99" -Width 760 -Height 210
Draw-EscucharButton -OutputPath (Join-Path $root "modulo_escuchar_boton_opcion.png") -FillHex "#FFF8EC" -BorderHex "#6FB7F2" -ShadowHex "#24206D55" -Width 520 -Height 184
Draw-EscucharButton -OutputPath (Join-Path $root "modulo_escuchar_boton_aviso.png") -FillHex "#2A8DDB" -BorderHex "#7FD0FF" -ShadowHex "#1C3F7E66" -Width 720 -Height 120
Draw-EscucharButton -OutputPath (Join-Path $root "modulo_escuchar_boton_volver.png") -FillHex "#FFF4DA" -BorderHex "#D5B36C" -ShadowHex "#5F3A1466" -Width 620 -Height 168

Write-Output "Assets del modulo escuchar generados en $root"
