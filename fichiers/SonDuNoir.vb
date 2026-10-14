Option Strict On
Option Explicit On

''' <summary>La case « Audio OFF » d'un « Ecran Noir » (04/12/2026) : le son de Windows est coupe tant que l'ecran noir est a l'ecran (musique, radio,
''' annonce...), puis remis comme avant. Quand une tache prend l'ecran (« Timer ON »), son son est remis ; il est recoupe au retour du noir.</summary>
Friend Module SonDuNoir

    Private _coupe As Boolean
    Private _volumeOffAvant As Boolean
    Private _fermetureSurveillee As Boolean

    ''' <summary>Vrai pendant que l'ecran noir tient le son coupe.</summary>
    Friend ReadOnly Property Coupe As Boolean
        Get
            Return _coupe
        End Get
    End Property

    Friend Sub Couper()
        If _coupe Then Return
        If Not _fermetureSurveillee Then          ' (Slide ferme pendant l'ecran noir : le PC ne doit pas rester muet)
            _fermetureSurveillee = True
            AddHandler Application.ApplicationExit, Sub(s As Object, e As EventArgs) Rendre()
        End If
        _volumeOffAvant = VolumeOFF
        VolumeOFF = False          ' (SetMasterVol ne fait rien tant que VolumeOFF est vrai)
        SetMasterVol(0)
        VolumeOFF = True
        _coupe = True
        DiagLog("Ecran noir : son coupe (Audio OFF)")
    End Sub

    ''' <summary>Remet le son comme avant (ou comme demande entre-temps par une ligne « Volume ON / OFF »). Sans effet si l'ecran noir ne l'a pas coupe.</summary>
    Friend Sub Rendre()
        If Not _coupe Then Return
        _coupe = False
        VolumeOFF = False
        If _volumeOffAvant Then
            SetMasterVol(If(VolumeOFFegal1, 1, 0))
            VolumeOFF = True
        Else
            SetMasterVol(VolumeGeneral)
            ReprendreLaMusiqueApresVolumeOff()
        End If
        DiagLog("Ecran noir : son remis")
    End Sub

    ''' <summary>Ligne « Volume ON / OFF » pendant que le son est coupe par l'ecran noir : retenue pour apres.</summary>
    Friend Sub RetenirVolumeOff(off As Boolean)
        _volumeOffAvant = off
    End Sub

End Module
