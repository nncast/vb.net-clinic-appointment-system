' How the Sash.UI controls look in this app.

Imports System.Drawing
Imports Sash.UI.Theming

Module Ui

    ' The controls read these as they are created, so this runs before the first
    ' form does (ApplicationEvents.vb). The focus outline is the green the headings use.
    ' SashTheme.Validate lists any pair here that is too faint to read.
    Public Sub UseTheme()
        SashTheme.Current = New SashTheme() With {
            .Surface = Color.White,
            .OnAccent = Color.White,
            .Danger = Color.FromArgb(164, 35, 26),
            .DangerHover = Color.FromArgb(139, 29, 21),
            .DangerPressed = Color.FromArgb(113, 23, 17),
            .Page = Color.FromArgb(240, 240, 240),
            .SurfaceBorder = Color.FromArgb(217, 217, 217),
            .Ink = Color.FromArgb(42, 40, 38),
            .InkMuted = Color.FromArgb(88, 86, 84),
            .Accent = Color.FromArgb(42, 40, 38),
            .AccentHover = Color.FromArgb(74, 71, 68),
            .AccentPressed = Color.FromArgb(98, 94, 90),
            .AccentSubtle = Color.FromArgb(230, 246, 240),
            .Outline = Color.FromArgb(118, 116, 114),
            .OutlineFocus = Color.FromArgb(11, 122, 88),
            .Disabled = Color.FromArgb(232, 232, 232),
            .DisabledInk = Color.FromArgb(90, 88, 86)}
    End Sub

End Module
