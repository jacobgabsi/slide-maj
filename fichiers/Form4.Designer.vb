<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyleT1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyleT2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyleT3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        Button31 = New Button()
        Button5 = New Button()
        Button20 = New Button()
        ListView1 = New ListView()
        Source = New ColumnHeader()
        NBphotos = New ColumnHeader()
        NBvideos = New ColumnHeader()
        NBmusic = New ColumnHeader()
        MenuSources = New ContextMenuStrip(components)
        CocherSelectionToolStripMenuItem = New ToolStripMenuItem()
        DecocherSelectionToolStripMenuItem = New ToolStripMenuItem()
        SeparateurSources1 = New ToolStripSeparator()
        PhotosNonToolStripMenuItem = New ToolStripMenuItem()
        PhotosOuiToolStripMenuItem = New ToolStripMenuItem()
        VideosNonToolStripMenuItem = New ToolStripMenuItem()
        VideosOuiToolStripMenuItem = New ToolStripMenuItem()
        MusiqueNonToolStripMenuItem = New ToolStripMenuItem()
        MusiqueOuiToolStripMenuItem = New ToolStripMenuItem()
        SeparateurSources2 = New ToolStripSeparator()
        SupprimerSelectionToolStripMenuItem = New ToolStripMenuItem()
        LabelAideSources = New Label()
        Button2 = New Button()
        Button1 = New Button()
        TabPage2 = New TabPage()
        LabelPartiePhotos4 = New Label()
        LabelPartiePhotos3 = New Label()
        LabelPartiePhotos2 = New Label()
        LabelPartiePhotos1 = New Label()
        CheckBox29 = New CheckBox()
        LabelAlbumNombre = New Label()
        NumericAlbumNombre = New NumericUpDown()
        CheckBoxAlbumAleatoire = New CheckBox()
        ButtonHasardPhotos = New Button()
        CheckBoxAnimerPhotos = New CheckBox()
        ComboBoxAnimationMouvement = New ComboBox()
        ComboBoxAnimationPhotoCouleurs = New ComboBox()
        LabelAnimationPhotoCouleurs = New Label()
        ComboBoxAnimationPhotoForce = New ComboBox()
        LabelAnimationPhotoForce = New Label()
        LabelAnimationMouvement = New Label()
        ComboBoxAnimationArrivee = New ComboBox()
        LabelAnimationArrivee = New Label()
        Label54 = New Label()
        Button26 = New Button()
        CheckBox17 = New CheckBox()
        Label37 = New Label()
        CheckBox11 = New CheckBox()
        Label30 = New Label()
        PanelSourceLieu = New Panel()
        RadioLieuEnLigne = New RadioButton()
        RadioLieuHorsLigne = New RadioButton()
        CheckBoxAfficheLieu = New CheckBox()
        CheckBox8 = New CheckBox()
        Label19 = New Label()
        TrackBar6 = New TrackBar()
        TrackBar5 = New TrackBar()
        CheckBoxLegendeSousPip = New CheckBox()
        CheckBoxBandesActives = New CheckBox()
        LabelVersion = New Label()
        LabelVersionMinuterie = New Label()
        ButtonMinuteries = New Button()
        ComboBoxPositionBandes = New ComboBox()
        LabelPoliceBandes = New Label()
        CheckBoxReliefBandes = New CheckBox()
        CheckBoxInclinerMontre = New CheckBox()
        GroupBoxPhotosAffichage = New GroupBox()
        GroupBoxPhotosDurees = New GroupBox()
        GroupBoxPhotosLocalite = New GroupBox()
        GroupBoxPhotosHorloge = New GroupBox()
        GroupBoxPhotosAnimation = New GroupBox()
        GroupBoxVideosDuree = New GroupBox()
        GroupBoxVideosDossiers = New GroupBox()
        GroupBoxVideosAnimation = New GroupBox()
        GroupBoxVideosOptions = New GroupBox()
        GroupBoxDejaVu = New GroupBox()
        LabelDejaVuPhotos = New Label()
        ProgressBarDejaVuPhotos = New ProgressBar()
        LabelDejaVuVideos = New Label()
        ProgressBarDejaVuVideos = New ProgressBar()
        TimerDejaVu = New Timer(components)
        LabelHeureFixe = New Label()
        TimerHeureFixe = New Timer(components)
        GroupBoxAudioSon = New GroupBox()
        GroupBoxAudioVolumes = New GroupBox()
        GroupBoxAudioOptions = New GroupBox()
        LabelAngleMontre = New Label()
        NumericAngleMontre = New NumericUpDown()
        LabelDegresMontre = New Label()
        ComboBoxPoliceBandes = New ComboBox()
        LabelPositionBandes = New Label()
        ComboBoxCoinLegende = New ComboBox()
        LabelCoinLegende = New Label()
        LabelValeurTailleLegende = New Label()
        TrackBarTailleLegende = New TrackBar()
        LabelTailleLegende = New Label()
        LabelValeurTailleBandes = New Label()
        TrackBarTailleBandes = New TrackBar()
        LabelTailleBandes = New Label()
        GroupBox1 = New GroupBox()
        RadioButton5 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton1 = New RadioButton()
        TextBox3 = New TextBox()
        Label9 = New Label()
        CheckBox6 = New CheckBox()
        Label8 = New Label()
        CheckBox2 = New CheckBox()
        Label4 = New Label()
        CheckBox1 = New CheckBox()
        Label3 = New Label()
        TextBox1 = New TextBox()
        Label1 = New Label()
        TabPage3 = New TabPage()
        LabelPartieVideos4 = New Label()
        LabelPartieVideos3 = New Label()
        LabelPartieVideos2 = New Label()
        LabelPartieVideos1 = New Label()
        CheckBox25 = New CheckBox()
        ComboBoxAnimationVideo = New ComboBox()
        ComboBoxAnimationVideoMouvement = New ComboBox()
        ComboBoxAnimationVideoCouleurs = New ComboBox()
        LabelAnimationVideoCouleurs = New Label()
        ComboBoxAnimationVideoForce = New ComboBox()
        ComboBoxAnimationVideoBandes = New ComboBox()
        ButtonHasardVideos = New Button()
        CheckBoxFondFlouVideo = New CheckBox()
        LabelAnimationVideoBandes = New Label()
        LabelAnimationVideoForce = New Label()
        LabelAnimationVideoMouvement = New Label()
        LabelAnimationVideo = New Label()
        CheckBoxAnimerVideos = New CheckBox()
        LabelAnimerVideos = New Label()
        Label47 = New Label()
        TrackBar11 = New TrackBar()
        TextBox18 = New TextBox()
        Label43 = New Label()
        CheckBox21 = New CheckBox()
        CheckBox18 = New CheckBox()
        Label38 = New Label()
        Label35 = New Label()
        CheckBox12 = New CheckBox()
        Label31 = New Label()
        CheckBox7 = New CheckBox()
        Label17 = New Label()
        TrackBar4 = New TrackBar()
        Button12 = New Button()
        TextBox6 = New TextBox()
        Label12 = New Label()
        Button11 = New Button()
        Button10 = New Button()
        TextBox5 = New TextBox()
        Label11 = New Label()
        TextBox4 = New TextBox()
        Label10 = New Label()
        CheckBox3 = New CheckBox()
        Label5 = New Label()
        TextBox2 = New TextBox()
        Label2 = New Label()
        TabPage4 = New TabPage()
        LabelPartieAudio3 = New Label()
        LabelPartieAudio2 = New Label()
        LabelPartieAudio1 = New Label()
        CheckBox28 = New CheckBox()
        Label53 = New Label()
        CheckBoxLisserSon = New CheckBox()
        ButtonRazLissage = New Button()
        LabelLisserSon = New Label()
        TrackBar12 = New TrackBar()
        TextBox25 = New TextBox()
        Label52 = New Label()
        TrackBar10 = New TrackBar()
        TextBox17 = New TextBox()
        Label41 = New Label()
        GroupBox9 = New GroupBox()
        RadioButton6 = New CheckBox()
        RadioButton3 = New CheckBox()
        RadioButton4 = New CheckBox()
        LabelAlternance = New Label()
        NumericAlternance = New NumericUpDown()
        LabelAlternanceMin = New Label()
        GroupBoxDeezer = New GroupBox()
        CheckBoxDeezerInterne = New CheckBox()
        LabelDeezerLogin = New Label()
        TextBoxDeezerLogin = New TextBox()
        LabelDeezerMotDePasse = New Label()
        TextBoxDeezerMotDePasse = New TextBox()
        ButtonDeezerOuvrir = New Button()
        LabelDeezerAide = New Label()
        LabelVolumeDeezer = New Label()
        TextBoxVolumeDeezer = New TextBox()
        TrackBarVolumeDeezer = New TrackBar()
        LabelDeezerPlaylist = New Label()
        TextBoxDeezerPlaylist = New TextBox()
        CheckBoxDeezerPlaylistOK = New CheckBox()
        GroupBoxPochette = New GroupBox()
        CheckBoxDeezerCarte = New CheckBox()
        CheckBoxDeezerIconeSource = New CheckBox()
        LabelDeezerIconeTaille = New Label()
        TrackBarDeezerIcone = New TrackBar()
        LabelValeurDeezerIcone = New Label()
        ControlTuya1 = New ControlTuya()
        LabelDeezerCartePlace = New Label()
        ComboBoxDeezerCarteCoin = New ComboBox()
        LabelDeezerCarteTaille = New Label()
        LabelValeurDeezerCarte = New Label()
        TrackBarDeezerCarte = New TrackBar()
        LabelDeezerCarteDuree = New Label()
        RadioDeezerCarteToujours = New RadioButton()
        RadioDeezerCarteDuree = New RadioButton()
        NumericDeezerCarteSecondes = New NumericUpDown()
        LabelDeezerCarteSecondes = New Label()
        TrackBar9 = New TrackBar()
        TextBox14 = New TextBox()
        Label29 = New Label()
        TrackBar7 = New TrackBar()
        TextBox11 = New TextBox()
        Label20 = New Label()
        TrackBar3 = New TrackBar()
        TrackBar2 = New TrackBar()
        TrackBar1 = New TrackBar()
        TextBox9 = New TextBox()
        Label16 = New Label()
        TextBox8 = New TextBox()
        Label15 = New Label()
        TextBox7 = New TextBox()
        Label14 = New Label()
        CheckBox5 = New CheckBox()
        Label7 = New Label()
        CheckBox4 = New CheckBox()
        Label6 = New Label()
        TabPageTuya = New TabPage()
        TabPageBlink = New TabPage()
        TabPage6 = New TabPage()
        GroupBox12 = New GroupBox()
        CheckBox32 = New CheckBox()
        TextBox28 = New TextBox()
        Label58 = New Label()
        TextBox27 = New TextBox()
        Label57 = New Label()
        TextBox26 = New TextBox()
        Label56 = New Label()
        CheckBox31 = New CheckBox()
        GroupBox11 = New GroupBox()
        PanneauBlinkCompte1 = New PanneauBlinkCompte()
        PanneauBlinkAuto1 = New PanneauBlinkAuto()
        GroupBoxBlink = New GroupBox()
        GroupBoxCameraIp = New GroupBox()
        PanneauCameraIp1 = New PanneauCameraIp()
        CheckBox10 = New CheckBox()
        Label51 = New Label()
        TextBox24 = New TextBox()
        GroupBoxMeteo = New GroupBox()
        CheckBoxMeteoActif = New CheckBox()
        CheckBoxMeteoChabbat = New CheckBox()
        LabelMeteoVille = New Label()
        LabelMeteoDisposition = New Label()
        ComboBoxMeteoDisposition = New ComboBox()
        ListeMeteoVilles = New CheckedListBox()
        LabelMeteoRotation = New Label()
        CheckBoxMeteoJours = New CheckBox()
        NumericMeteoJours = New NumericUpDown()
        NumericMeteoRotation = New NumericUpDown()
        LabelMeteoPas = New Label()
        ComboBoxMeteoPas = New ComboBox()
        CheckBoxMeteoHeures = New CheckBox()
        NumericMeteoNombre = New NumericUpDown()
        LabelMeteoTaille = New Label()
        TrackBarMeteoTaille = New TrackBar()
        LabelMeteoTailleValeur = New Label()
        LabelMeteoTransparence = New Label()
        TrackBarMeteoTransparence = New TrackBar()
        LabelMeteoTransparenceValeur = New Label()
        CheckBoxMeteoTemporaire = New CheckBox()
        CheckBoxMeteoActuel = New CheckBox()
        CheckBoxMeteoMaintenant = New CheckBox()
        NumericMeteoTemporaire = New NumericUpDown()
        LabelMeteoTemporaire = New Label()
        ButtonMeteoPosition = New Button()
        ButtonChabbatPosition = New Button()
        GroupBox10 = New GroupBox()
        Button27 = New Button()
        TextBox21 = New TextBox()
        Label48 = New Label()
        LabelIptvNom = New Label()
        TextBoxIptvNom1 = New TextBox()
        TextBoxIptvNom2 = New TextBox()
        TextBoxIptvNom3 = New TextBox()
        TextBoxIptvUrl2 = New TextBox()
        TextBoxIptvUrl3 = New TextBox()
        ButtonIptvMaj2 = New Button()
        ButtonIptvMaj3 = New Button()
        ButtonIptvToutMaj = New Button()
        LabelIptvUtilisateur = New Label()
        LabelIptvMotDePasse = New Label()
        TextBoxIptvUtilisateur1 = New TextBox()
        TextBoxIptvUtilisateur2 = New TextBox()
        TextBoxIptvUtilisateur3 = New TextBox()
        TextBoxIptvMotDePasse1 = New TextBox()
        TextBoxIptvMotDePasse2 = New TextBox()
        TextBoxIptvMotDePasse3 = New TextBox()
        GroupBox8 = New GroupBox()
        CheckBoxThemePro = New CheckBox()
        LabelRelanceNuit = New Label()
        ComboBoxRelanceFrequence = New ComboBox()
        ComboBoxRelanceNuit = New ComboBox()
        CheckBoxRelanceNuit = New CheckBox()
        CheckBoxGardien = New CheckBox()
        CheckBoxMajHeure = New CheckBox()
        DateTimePickerMajHeure = New DateTimePicker()
        CheckBox23 = New CheckBox()
        CheckBoxEcranDeVeille = New CheckBox()
        CheckBoxAnnonceMinuterie = New CheckBox()
        GroupBox7 = New GroupBox()
        Label39 = New Label()
        CheckBox20 = New CheckBox()
        GroupBox6 = New GroupBox()
        LabelPosteDistribution = New Label()
        LabelNomPc = New Label()
        TextBoxPosteDistribution = New TextBox()
        CheckBox30 = New CheckBox()
        Button21 = New Button()
        TextBox15 = New TextBox()
        CheckBox15 = New CheckBox()
        GroupBox5 = New GroupBox()
        LabelValeurTailleMontre = New Label()
        TrackBarTailleMontre = New TrackBar()
        LabelOpaciteMontre = New Label()
        TrackBarOpaciteMontre = New TrackBar()
        LabelValeurOpaciteMontre = New Label()
        LabelTailleMontre = New Label()
        CheckBox13 = New CheckBox()
        ComboMontreVersion = New ComboBox()
        LabelTempTaille = New Label()
        TrackBarTempTaille = New TrackBar()
        LabelValeurTempTaille = New Label()
        LabelTempPosition = New Label()
        NumericTempPosition = New NumericUpDown()
        NumericTempPositionV = New NumericUpDown()
        LabelTempPositionV = New Label()
        CheckBoxTempAuto = New CheckBox()
        ButtonTempCouleur = New Button()
        ButtonTempOr = New Button()
        GroupBox4 = New GroupBox()
        Label27 = New Label()
        Label26 = New Label()
        Button19 = New Button()
        Button17 = New Button()
        TextBox13 = New TextBox()
        Button16 = New Button()
        ButtonRadioSuivante = New Button()
        ButtonVerifierRadios = New Button()
        ButtonRadioOrdre = New Button()
        ComboBox2 = New ComboBox()
        GroupBox3 = New GroupBox()
        Label34 = New Label()
        TextBox16 = New TextBox()
        Label18 = New Label()
        TextBox10 = New TextBox()
        GroupBox2 = New GroupBox()
        CheckBox27 = New CheckBox()
        ButtonYomTov = New Button()
        CheckBox26 = New CheckBox()
        CheckBox16 = New CheckBox()
        Label25 = New Label()
        ComboBox1 = New ComboBox()
        Label24 = New Label()
        CheckBox9 = New CheckBox()
        TrackBar8 = New TrackBar()
        Label22 = New Label()
        TextBox12 = New TextBox()
        Label23 = New Label()
        TabPage5 = New TabPage()
        Button30 = New Button()
        Button32 = New Button()
        Button29 = New Button()
        ContextMenuStrip3 = New ContextMenuStrip(components)
        StreamTestToolStripMenuItem = New ToolStripMenuItem()
        Button28 = New Button()
        Button25 = New Button()
        Button23 = New Button()
        Button22 = New Button()
        Button15 = New Button()
        Label13 = New Label()
        BarreTableauA = New Panel()
        BarreTableauB = New Panel()
        LabelTableauTuya = New Label()
        CheckBoxTuyaMarche = New CheckBox()
        LabelMinuteriePrincipale = New Label()
        CheckBoxPrincipaleMarche = New CheckBox()
        DataGridViewTuya = New DataGridView()
        BadgeLignesPrincipal = New BadgeNombre()
        BadgeLignesOptionnelle = New BadgeNombre()
        BadgeLignesInactifs = New BadgeNombre()
        ActifT = New DataGridViewCheckBoxColumn()
        JourT = New DataGridViewComboBoxColumn()
        HeureT = New CalendarColumn()
        TypeT = New DataGridViewComboBoxColumn()
        ActionT = New DataGridViewTextBoxColumn()
        PlayT = New DataGridViewButtonColumn()
        DuréeT = New DataGridViewTextBoxColumn()
        VolumeT = New DataGridViewComboBoxColumn()
        triT = New DataGridViewTextBoxColumn()
        ArgumentT = New DataGridViewTextBoxColumn()
        CopierInactifToolStripMenuItem = New ToolStripMenuItem()
        CollerInactifToolStripMenuItem = New ToolStripMenuItem()
        DataGridView2 = New DataGridView()
        Inactif = New DataGridViewCheckBoxColumn()
        Jour2 = New DataGridViewTextBoxColumn()
        Heure2 = New DataGridViewTextBoxColumn()
        Type2 = New DataGridViewTextBoxColumn()
        Action2 = New DataGridViewTextBoxColumn()
        Play2 = New DataGridViewTextBoxColumn()
        Durée2 = New DataGridViewTextBoxColumn()
        Volume2 = New DataGridViewTextBoxColumn()
        tri2 = New DataGridViewTextBoxColumn()
        Argument2 = New DataGridViewTextBoxColumn()
        Button14 = New Button()
        Button13 = New Button()
        Button9 = New Button()
        Button8 = New Button()
        DataGridView1 = New DataGridView()
        Actif = New DataGridViewCheckBoxColumn()
        Jour = New DataGridViewComboBoxColumn()
        Heure = New CalendarColumn()
        Type = New DataGridViewComboBoxColumn()
        Action = New DataGridViewTextBoxColumn()
        Play = New DataGridViewButtonColumn()
        Durée = New DataGridViewTextBoxColumn()
        Volume = New DataGridViewComboBoxColumn()
        tri = New DataGridViewTextBoxColumn()
        Argument = New DataGridViewTextBoxColumn()
        AjouterUneLigneToolStripMenuItem = New ToolStripMenuItem()
        ContextMenuStripLigne = New ContextMenuStrip(components)
        ContextMenuStripInactifs = New ContextMenuStrip(components)
        SupprimerLaLigneInactiveToolStripMenuItem = New ToolStripMenuItem()
        ModifierLesOptionsToolStripMenuItem = New ToolStripMenuItem()
        ChangerDeFilmToolStripMenuItem = New ToolStripMenuItem()
        ConvertirSansPubToolStripMenuItem = New ToolStripMenuItem()
        EnchainerToolStripMenuItem = New ToolStripMenuItem()
        SeparateurOptionsToolStripMenuItem = New ToolStripSeparator()
        CopierLaLigneToolStripMenuItem = New ToolStripMenuItem()
        CollerLaLigneToolStripMenuItem = New ToolStripMenuItem()
        MemeVolumeToolStripMenuItem = New ToolStripMenuItem()
        AjouterAuBootToolStripMenuItem = New ToolStripMenuItem()
        SupprimerLesLignesToolStripMenuItem = New ToolStripMenuItem()
        SauterAujourdhuiToolStripMenuItem = New ToolStripMenuItem()
        CouperLaLigneToolStripMenuItem = New ToolStripMenuItem()
        VolumeToolStripMenuItem = New ToolStripMenuItem()
        Button6 = New Button()
        Button7 = New Button()
        FolderBrowserDialog1 = New FolderBrowserDialog()
        Button3 = New Button()
        Button4 = New Button()
        OpenFileDialog1 = New OpenFileDialog()
        ToolTip1 = New ToolTip(components)
        ContextMenuStrip1 = New ContextMenuStrip(components)
        HeureProchaineMinuteToolStripMenuItem = New ToolStripMenuItem()
        HeurePlus1MinuteToolStripMenuItem = New ToolStripMenuItem()
        HeureSuivanteToolStripMenuItem = New ToolStripMenuItem()
        HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem = New ToolStripMenuItem()
        ModifierHoraireSourceToolStripMenuItem = New ToolStripMenuItem()
        Horaire1mnAvantEntréeDeShabbatToolStripMenuItem = New ToolStripMenuItem()
        HoraireSortieDeShabatToolStripMenuItem = New ToolStripMenuItem()
        HoraireChabbatReglesToolStripMenuItem = New ToolStripMenuItem()
        LancerAuBOOTToolStripMenuItem = New ToolStripMenuItem()
        LancerAuSHUTDOWNToolStripMenuItem = New ToolStripMenuItem()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        ContextMenuStrip2 = New ContextMenuStrip(components)
        OptionToolStripMenuItem = New ToolStripMenuItem()
        CollerToolStripMenuItem = New ToolStripMenuItem()
        Button24 = New Button()
        DataGridViewTextBoxColumn1 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn2 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn3 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn4 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn5 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn6 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn7 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn8 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn9 = New DataGridViewTextBoxColumn()
        CalendarColumn1 = New CalendarColumn()
        DataGridViewTextBoxColumn10 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn11 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn12 = New DataGridViewTextBoxColumn()
        DataGridViewTextBoxColumn13 = New DataGridViewTextBoxColumn()
        CalendarColumn2 = New CalendarColumn()
        CalendarColumn3 = New CalendarColumn()
        CalendarColumn4 = New CalendarColumn()
        CalendarColumn5 = New CalendarColumn()
        CalendarColumn6 = New CalendarColumn()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        PanelSourceLieu.SuspendLayout()
        CType(TrackBar6, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar5, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBarTailleLegende, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBarTailleBandes, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        TabPage3.SuspendLayout()
        CType(TrackBar11, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar4, ComponentModel.ISupportInitialize).BeginInit()
        TabPage4.SuspendLayout()
        CType(TrackBar12, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar10, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox9.SuspendLayout()
        GroupBoxDeezer.SuspendLayout()
        CType(TrackBarVolumeDeezer, ComponentModel.ISupportInitialize).BeginInit()
        GroupBoxPochette.SuspendLayout()
        CType(TrackBarDeezerCarte, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericDeezerCarteSecondes, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar9, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar7, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar3, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar2, ComponentModel.ISupportInitialize).BeginInit()
        CType(TrackBar1, ComponentModel.ISupportInitialize).BeginInit()
        TabPage6.SuspendLayout()
        GroupBox12.SuspendLayout()
        GroupBox11.SuspendLayout()
        GroupBox10.SuspendLayout()
        GroupBox8.SuspendLayout()
        GroupBox7.SuspendLayout()
        GroupBox6.SuspendLayout()
        GroupBox5.SuspendLayout()
        CType(TrackBarTailleMontre, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox4.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(TrackBar8, ComponentModel.ISupportInitialize).BeginInit()
        TabPage5.SuspendLayout()
        ContextMenuStrip3.SuspendLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridViewTuya, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        ContextMenuStripLigne.SuspendLayout()
        ContextMenuStrip1.SuspendLayout()
        ContextMenuStrip2.SuspendLayout()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Controls.Add(TabPage4)
        TabControl1.Controls.Add(TabPageTuya)
        TabControl1.Controls.Add(TabPageBlink)
        TabControl1.Controls.Add(TabPage6)
        TabControl1.Controls.Add(TabPage5)
        TabControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TabControl1.Location = New Point(0, 0)
        TabControl1.Margin = New Padding(3, 4, 3, 4)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1578, 1226)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(LabelVersion)
        TabPage1.Controls.Add(LabelAideSources)
        TabPage1.Controls.Add(Button31)
        TabPage1.Controls.Add(Button5)
        TabPage1.Controls.Add(ListView1)
        TabPage1.Controls.Add(Button2)
        TabPage1.Controls.Add(Button1)
        TabPage1.Location = New Point(4, 34)
        TabPage1.Margin = New Padding(3, 4, 3, 4)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3, 4, 3, 4)
        TabPage1.Size = New Size(1570, 970)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Sources"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' Button31
        ' 
        Button31.Location = New Point(584, 890)
        Button31.Margin = New Padding(3, 4, 3, 4)
        Button31.Name = "Button31"
        Button31.Size = New Size(187, 42)
        Button31.TabIndex = 5
        Button31.Text = "Volume Normalizer"
        Button31.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(341, 890)
        Button5.Margin = New Padding(3, 4, 3, 4)
        Button5.Name = "Button5"
        Button5.Size = New Size(220, 42)
        Button5.TabIndex = 4
        Button5.Text = "Options de la source"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button20
        ' 
        Button20.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Button20.Location = New Point(235, 1240)
        Button20.Margin = New Padding(3, 4, 3, 4)
        Button20.Name = "Button20"
        Button20.Size = New Size(330, 42)
        Button20.TabIndex = 3
        Button20.Text = "Vider le fichier cache des réglages"
        Button20.UseVisualStyleBackColor = True
        ' 
        ' ListView1
        ' 
        ListView1.CheckBoxes = True
        ListView1.Columns.AddRange(New ColumnHeader() {Source, NBphotos, NBvideos, NBmusic})
        ListView1.FullRowSelect = True
        ListView1.GridLines = True
        ListView1.Location = New Point(18, 18)
        ListView1.AllowDrop = True
        ListView1.Margin = New Padding(3, 4, 3, 4)
        ListView1.MultiSelect = True
        ListView1.ContextMenuStrip = MenuSources
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(753, 854)
        ListView1.TabIndex = 3
        ListView1.UseCompatibleStateImageBehavior = False
        ListView1.View = View.Details
        '
        ' MenuSources
        '
        MenuSources.ImageScalingSize = New Size(24, 24)
        MenuSources.Items.AddRange(New ToolStripItem() {CocherSelectionToolStripMenuItem, DecocherSelectionToolStripMenuItem, SeparateurSources1, PhotosNonToolStripMenuItem, PhotosOuiToolStripMenuItem, VideosNonToolStripMenuItem, VideosOuiToolStripMenuItem, MusiqueNonToolStripMenuItem, MusiqueOuiToolStripMenuItem, SeparateurSources2, SupprimerSelectionToolStripMenuItem})
        MenuSources.Name = "MenuSources"
        MenuSources.Size = New Size(330, 280)
        '
        ' CocherSelectionToolStripMenuItem
        '
        CocherSelectionToolStripMenuItem.Name = "CocherSelectionToolStripMenuItem"
        CocherSelectionToolStripMenuItem.Size = New Size(329, 30)
        CocherSelectionToolStripMenuItem.Text = "Cocher les dossiers sélectionnés"
        '
        ' DecocherSelectionToolStripMenuItem
        '
        DecocherSelectionToolStripMenuItem.Name = "DecocherSelectionToolStripMenuItem"
        DecocherSelectionToolStripMenuItem.Size = New Size(329, 30)
        DecocherSelectionToolStripMenuItem.Text = "Décocher les dossiers sélectionnés"
        '
        ' SeparateurSources1
        '
        SeparateurSources1.Name = "SeparateurSources1"
        SeparateurSources1.Size = New Size(326, 6)
        '
        ' PhotosNonToolStripMenuItem
        '
        PhotosNonToolStripMenuItem.Name = "PhotosNonToolStripMenuItem"
        PhotosNonToolStripMenuItem.Size = New Size(329, 30)
        PhotosNonToolStripMenuItem.Text = "Photos : ne pas prendre"
        '
        ' PhotosOuiToolStripMenuItem
        '
        PhotosOuiToolStripMenuItem.Name = "PhotosOuiToolStripMenuItem"
        PhotosOuiToolStripMenuItem.Size = New Size(329, 30)
        PhotosOuiToolStripMenuItem.Text = "Photos : reprendre"
        '
        ' VideosNonToolStripMenuItem
        '
        VideosNonToolStripMenuItem.Name = "VideosNonToolStripMenuItem"
        VideosNonToolStripMenuItem.Size = New Size(329, 30)
        VideosNonToolStripMenuItem.Text = "Vidéos : ne pas prendre"
        '
        ' VideosOuiToolStripMenuItem
        '
        VideosOuiToolStripMenuItem.Name = "VideosOuiToolStripMenuItem"
        VideosOuiToolStripMenuItem.Size = New Size(329, 30)
        VideosOuiToolStripMenuItem.Text = "Vidéos : reprendre"
        '
        ' MusiqueNonToolStripMenuItem
        '
        MusiqueNonToolStripMenuItem.Name = "MusiqueNonToolStripMenuItem"
        MusiqueNonToolStripMenuItem.Size = New Size(329, 30)
        MusiqueNonToolStripMenuItem.Text = "Musique : ne pas prendre"
        '
        ' MusiqueOuiToolStripMenuItem
        '
        MusiqueOuiToolStripMenuItem.Name = "MusiqueOuiToolStripMenuItem"
        MusiqueOuiToolStripMenuItem.Size = New Size(329, 30)
        MusiqueOuiToolStripMenuItem.Text = "Musique : reprendre"
        '
        ' SeparateurSources2
        '
        SeparateurSources2.Name = "SeparateurSources2"
        SeparateurSources2.Size = New Size(326, 6)
        '
        ' SupprimerSelectionToolStripMenuItem
        '
        SupprimerSelectionToolStripMenuItem.Name = "SupprimerSelectionToolStripMenuItem"
        SupprimerSelectionToolStripMenuItem.Size = New Size(329, 30)
        SupprimerSelectionToolStripMenuItem.Text = "Supprimer les dossiers sélectionnés"
        '
        ' ControlTuya1
        ' 
        ControlTuya1.Location = New Point(8, 8)
        ControlTuya1.Name = "ControlTuya1"
        ControlTuya1.Size = New Size(1550, 940)
        ControlTuya1.TabIndex = 9
        ' 
        ' LabelAideSources
        '
        LabelAideSources.AutoSize = True
        LabelAideSources.Location = New Point(18, 938)
        LabelAideSources.Name = "LabelAideSources"
        LabelAideSources.Size = New Size(560, 25)
        LabelAideSources.TabIndex = 8
        LabelAideSources.Text = "Ctrl ou Maj + clic : plusieurs dossiers. Clic droit : agir sur la sélection."
        ' 
        ' Source
        ' 
        Source.Text = "source"
        Source.Width = 400
        ' 
        ' NBphotos
        ' 
        NBphotos.Text = "NBphotos"
        NBphotos.TextAlign = HorizontalAlignment.Right
        NBphotos.Width = 100
        ' 
        ' NBvideos
        ' 
        NBvideos.Text = "NBvideos"
        NBvideos.TextAlign = HorizontalAlignment.Right
        NBvideos.Width = 100
        ' 
        ' NBmusic
        ' 
        NBmusic.Text = "NBmusic"
        NBmusic.TextAlign = HorizontalAlignment.Right
        NBmusic.Width = 100
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(189, 890)
        Button2.Margin = New Padding(3, 4, 3, 4)
        Button2.Name = "Button2"
        Button2.Size = New Size(135, 42)
        Button2.TabIndex = 2
        Button2.Text = "Supprimer"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(18, 890)
        Button1.Margin = New Padding(3, 4, 3, 4)
        Button1.Name = "Button1"
        Button1.Size = New Size(145, 42)
        Button1.TabIndex = 1
        Button1.Text = "Ajouter"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' GroupBoxPhotosAffichage
        ' 
        GroupBoxPhotosAffichage.Controls.Add(CheckBox29)
        GroupBoxPhotosAffichage.Controls.Add(LabelAlbumNombre)
        GroupBoxPhotosAffichage.Controls.Add(NumericAlbumNombre)
        GroupBoxPhotosAffichage.Controls.Add(CheckBoxAlbumAleatoire)
        GroupBoxPhotosAffichage.Controls.Add(Label54)
        GroupBoxPhotosAffichage.Controls.Add(Button26)
        GroupBoxPhotosAffichage.Controls.Add(CheckBox17)
        GroupBoxPhotosAffichage.Controls.Add(Label37)
        GroupBoxPhotosAffichage.Controls.Add(CheckBox11)
        GroupBoxPhotosAffichage.Controls.Add(Label30)
        GroupBoxPhotosAffichage.Controls.Add(GroupBox1)
        GroupBoxPhotosAffichage.Controls.Add(CheckBox6)
        GroupBoxPhotosAffichage.Controls.Add(Label8)
        GroupBoxPhotosAffichage.Controls.Add(CheckBox2)
        GroupBoxPhotosAffichage.Controls.Add(Label4)
        GroupBoxPhotosAffichage.Controls.Add(CheckBox1)
        GroupBoxPhotosAffichage.Controls.Add(Label3)
        GroupBoxPhotosAffichage.Location = New Point(10, 10)
        GroupBoxPhotosAffichage.Name = "GroupBoxPhotosAffichage"
        GroupBoxPhotosAffichage.Size = New Size(757, 395)
        GroupBoxPhotosAffichage.TabIndex = 101
        GroupBoxPhotosAffichage.TabStop = False
        GroupBoxPhotosAffichage.Text = "Affichage"
        ' 
        ' GroupBoxPhotosDurees
        ' 
        GroupBoxPhotosDurees.Controls.Add(TrackBar6)
        GroupBoxPhotosDurees.Controls.Add(TrackBar5)
        GroupBoxPhotosDurees.Controls.Add(TextBox3)
        GroupBoxPhotosDurees.Controls.Add(Label9)
        GroupBoxPhotosDurees.Controls.Add(TextBox1)
        GroupBoxPhotosDurees.Controls.Add(Label1)
        GroupBoxPhotosDurees.Location = New Point(10, 415)
        GroupBoxPhotosDurees.Name = "GroupBoxPhotosDurees"
        GroupBoxPhotosDurees.Size = New Size(1437, 143)
        GroupBoxPhotosDurees.TabIndex = 102
        GroupBoxPhotosDurees.TabStop = False
        GroupBoxPhotosDurees.Text = "Durées"
        ' 
        ' GroupBoxPhotosLocalite
        ' 
        GroupBoxPhotosLocalite.Controls.Add(PanelSourceLieu)
        GroupBoxPhotosLocalite.Controls.Add(CheckBoxAfficheLieu)
        GroupBoxPhotosLocalite.Controls.Add(CheckBox8)
        GroupBoxPhotosLocalite.Controls.Add(Label19)
        GroupBoxPhotosLocalite.Controls.Add(CheckBoxLegendeSousPip)
        GroupBoxPhotosLocalite.Controls.Add(CheckBoxBandesActives)
        GroupBoxPhotosLocalite.Controls.Add(ComboBoxPositionBandes)
        GroupBoxPhotosLocalite.Controls.Add(LabelPositionBandes)
        GroupBoxPhotosLocalite.Controls.Add(ComboBoxCoinLegende)
        GroupBoxPhotosLocalite.Controls.Add(LabelCoinLegende)
        GroupBoxPhotosLocalite.Controls.Add(LabelValeurTailleLegende)
        GroupBoxPhotosLocalite.Controls.Add(TrackBarTailleLegende)
        GroupBoxPhotosLocalite.Controls.Add(LabelTailleLegende)
        GroupBoxPhotosLocalite.Controls.Add(LabelValeurTailleBandes)
        GroupBoxPhotosLocalite.Controls.Add(TrackBarTailleBandes)
        GroupBoxPhotosLocalite.Controls.Add(LabelTailleBandes)
        GroupBoxPhotosLocalite.Location = New Point(10, 568)
        GroupBoxPhotosLocalite.Name = "GroupBoxPhotosLocalite"
        GroupBoxPhotosLocalite.Size = New Size(1437, 210)
        GroupBoxPhotosLocalite.TabIndex = 103
        GroupBoxPhotosLocalite.TabStop = False
        GroupBoxPhotosLocalite.Text = "Localité et date"
        ' 
        ' GroupBoxPhotosHorloge
        ' 
        GroupBoxPhotosHorloge.Controls.Add(LabelDegresMontre)
        GroupBoxPhotosHorloge.Controls.Add(NumericAngleMontre)
        GroupBoxPhotosHorloge.Controls.Add(LabelAngleMontre)
        GroupBoxPhotosHorloge.Controls.Add(CheckBoxInclinerMontre)
        GroupBoxPhotosHorloge.Controls.Add(CheckBoxReliefBandes)
        GroupBoxPhotosHorloge.Controls.Add(ComboBoxPoliceBandes)
        GroupBoxPhotosHorloge.Controls.Add(LabelPoliceBandes)
        GroupBoxPhotosHorloge.Location = New Point(10, 788)
        GroupBoxPhotosHorloge.Name = "GroupBoxPhotosHorloge"
        GroupBoxPhotosHorloge.Size = New Size(1437, 147)
        GroupBoxPhotosHorloge.TabIndex = 104
        GroupBoxPhotosHorloge.TabStop = False
        GroupBoxPhotosHorloge.Text = "Police, relief et horloge"
        ' 
        ' GroupBoxPhotosAnimation
        ' 
        GroupBoxPhotosAnimation.Controls.Add(ButtonHasardPhotos)
        GroupBoxPhotosAnimation.Controls.Add(CheckBoxAnimerPhotos)
        GroupBoxPhotosAnimation.Controls.Add(ComboBoxAnimationMouvement)
        GroupBoxPhotosAnimation.Controls.Add(ComboBoxAnimationPhotoCouleurs)
        GroupBoxPhotosAnimation.Controls.Add(LabelAnimationPhotoCouleurs)
        GroupBoxPhotosAnimation.Controls.Add(ComboBoxAnimationPhotoForce)
        GroupBoxPhotosAnimation.Controls.Add(LabelAnimationPhotoForce)
        GroupBoxPhotosAnimation.Controls.Add(LabelAnimationMouvement)
        GroupBoxPhotosAnimation.Controls.Add(ComboBoxAnimationArrivee)
        GroupBoxPhotosAnimation.Controls.Add(LabelAnimationArrivee)
        GroupBoxPhotosAnimation.Location = New Point(777, 10)
        GroupBoxPhotosAnimation.Name = "GroupBoxPhotosAnimation"
        GroupBoxPhotosAnimation.Size = New Size(670, 395)
        GroupBoxPhotosAnimation.TabIndex = 105
        GroupBoxPhotosAnimation.TabStop = False
        GroupBoxPhotosAnimation.Text = "Animation des photos"
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(GroupBoxPhotosAffichage)
        TabPage2.Controls.Add(GroupBoxPhotosDurees)
        TabPage2.Controls.Add(GroupBoxPhotosLocalite)
        TabPage2.Controls.Add(GroupBoxPhotosHorloge)
        TabPage2.Controls.Add(GroupBoxPhotosAnimation)
        TabPage2.Location = New Point(4, 34)
        TabPage2.Margin = New Padding(3, 4, 3, 4)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3, 4, 3, 4)
        TabPage2.Size = New Size(1570, 970)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Photos"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' LabelPartiePhotos4
        ' 
        LabelPartiePhotos4.AutoSize = True
        LabelPartiePhotos4.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartiePhotos4.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartiePhotos4.Location = New Point(792, 22)
        LabelPartiePhotos4.Name = "LabelPartiePhotos4"
        LabelPartiePhotos4.Size = New Size(226, 25)
        LabelPartiePhotos4.TabIndex = 900
        LabelPartiePhotos4.Text = "ANIMATION DES PHOTOS"
        ' 
        ' LabelPartiePhotos3
        ' 
        LabelPartiePhotos3.AutoSize = True
        LabelPartiePhotos3.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartiePhotos3.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartiePhotos3.Location = New Point(26, 604)
        LabelPartiePhotos3.Name = "LabelPartiePhotos3"
        LabelPartiePhotos3.Size = New Size(162, 25)
        LabelPartiePhotos3.TabIndex = 900
        LabelPartiePhotos3.Text = "LOCALITÉ ET DATE"
        ' 
        ' LabelPartiePhotos2
        ' 
        LabelPartiePhotos2.AutoSize = True
        LabelPartiePhotos2.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartiePhotos2.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartiePhotos2.Location = New Point(26, 436)
        LabelPartiePhotos2.Name = "LabelPartiePhotos2"
        LabelPartiePhotos2.Size = New Size(77, 25)
        LabelPartiePhotos2.TabIndex = 900
        LabelPartiePhotos2.Text = "DURÉES"
        ' 
        ' LabelPartiePhotos1
        ' 
        LabelPartiePhotos1.AutoSize = True
        LabelPartiePhotos1.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartiePhotos1.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartiePhotos1.Location = New Point(26, 22)
        LabelPartiePhotos1.Name = "LabelPartiePhotos1"
        LabelPartiePhotos1.Size = New Size(105, 25)
        LabelPartiePhotos1.TabIndex = 900
        LabelPartiePhotos1.Text = "AFFICHAGE"
        ' 
        ' CheckBox29
        ' 
        CheckBox29.AutoSize = True
        CheckBox29.Location = New Point(386, 96)
        CheckBox29.Margin = New Padding(3, 4, 3, 4)
        CheckBox29.Name = "CheckBox29"
        CheckBox29.Size = New Size(22, 21)
        CheckBox29.TabIndex = 32
        CheckBox29.UseVisualStyleBackColor = True
        '
        ' LabelAlbumNombre
        '
        LabelAlbumNombre.AutoSize = False
        LabelAlbumNombre.Location = New Point(16, 134)
        LabelAlbumNombre.Name = "LabelAlbumNombre"
        LabelAlbumNombre.Size = New Size(360, 32)
        LabelAlbumNombre.TabIndex = 120
        LabelAlbumNombre.Text = "Album : photos affichées à la fois (max.)"
        LabelAlbumNombre.TextAlign = ContentAlignment.MiddleLeft
        '
        ' NumericAlbumNombre
        '
        NumericAlbumNombre.Location = New Point(386, 131)
        NumericAlbumNombre.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
        NumericAlbumNombre.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        NumericAlbumNombre.Name = "NumericAlbumNombre"
        NumericAlbumNombre.Size = New Size(70, 33)
        NumericAlbumNombre.TabIndex = 121
        NumericAlbumNombre.Value = New Decimal(New Integer() {4, 0, 0, 0})
        '
        ' CheckBoxAlbumAleatoire
        '
        CheckBoxAlbumAleatoire.AutoSize = True
        CheckBoxAlbumAleatoire.Location = New Point(466, 134)
        CheckBoxAlbumAleatoire.Name = "CheckBoxAlbumAleatoire"
        CheckBoxAlbumAleatoire.Size = New Size(280, 29)
        CheckBoxAlbumAleatoire.TabIndex = 122
        CheckBoxAlbumAleatoire.Text = "Nombre aléatoire"
        CheckBoxAlbumAleatoire.UseVisualStyleBackColor = True
        ' 
        ' ButtonHasardPhotos
        ' 
        ButtonHasardPhotos.Location = New Point(445, 34)
        ButtonHasardPhotos.Margin = New Padding(3, 4, 3, 4)
        ButtonHasardPhotos.Name = "ButtonHasardPhotos"
        ButtonHasardPhotos.Size = New Size(209, 40)
        ButtonHasardPhotos.TabIndex = 115
        ButtonHasardPhotos.Text = "Choix du hasard..."
        ButtonHasardPhotos.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxAnimerPhotos
        ' 
        CheckBoxAnimerPhotos.AutoSize = True
        CheckBoxAnimerPhotos.Location = New Point(16, 44)
        CheckBoxAnimerPhotos.Margin = New Padding(3, 4, 3, 4)
        CheckBoxAnimerPhotos.Name = "CheckBoxAnimerPhotos"
        CheckBoxAnimerPhotos.Size = New Size(190, 29)
        CheckBoxAnimerPhotos.TabIndex = 97
        CheckBoxAnimerPhotos.Text = "Animer les photos"
        CheckBoxAnimerPhotos.UseVisualStyleBackColor = True
        ' 
        ' ComboBoxAnimationMouvement
        ' 
        ComboBoxAnimationMouvement.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationMouvement.FormattingEnabled = True
        ComboBoxAnimationMouvement.Items.AddRange(New Object() {"Au hasard", "Avancer", "Reculer", "Glisser", "Balancer", "Aucun"})
        ComboBoxAnimationMouvement.Location = New Point(159, 157)
        ComboBoxAnimationMouvement.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationMouvement.Name = "ComboBoxAnimationMouvement"
        ComboBoxAnimationMouvement.Size = New Size(187, 33)
        ComboBoxAnimationMouvement.TabIndex = 101
        ' 
        ' ComboBoxAnimationPhotoCouleurs
        ' 
        ComboBoxAnimationPhotoCouleurs.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationPhotoCouleurs.FormattingEnabled = True
        ComboBoxAnimationPhotoCouleurs.Items.AddRange(New Object() {"Normales", "Noir et blanc", "Sépia"})
        ComboBoxAnimationPhotoCouleurs.Location = New Point(159, 274)
        ComboBoxAnimationPhotoCouleurs.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationPhotoCouleurs.Name = "ComboBoxAnimationPhotoCouleurs"
        ComboBoxAnimationPhotoCouleurs.Size = New Size(187, 33)
        ComboBoxAnimationPhotoCouleurs.TabIndex = 121
        ' 
        ' LabelAnimationPhotoCouleurs
        ' 
        LabelAnimationPhotoCouleurs.AutoSize = True
        LabelAnimationPhotoCouleurs.Location = New Point(16, 280)
        LabelAnimationPhotoCouleurs.Name = "LabelAnimationPhotoCouleurs"
        LabelAnimationPhotoCouleurs.Size = New Size(96, 25)
        LabelAnimationPhotoCouleurs.TabIndex = 120
        LabelAnimationPhotoCouleurs.Text = "Couleurs :"
        ' 
        ' ComboBoxAnimationPhotoForce
        ' 
        ComboBoxAnimationPhotoForce.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationPhotoForce.FormattingEnabled = True
        ComboBoxAnimationPhotoForce.Items.AddRange(New Object() {"Normal", "Fort", "Très fort", "Aucun"})
        ComboBoxAnimationPhotoForce.Location = New Point(159, 216)
        ComboBoxAnimationPhotoForce.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationPhotoForce.Name = "ComboBoxAnimationPhotoForce"
        ComboBoxAnimationPhotoForce.Size = New Size(187, 33)
        ComboBoxAnimationPhotoForce.TabIndex = 109
        ' 
        ' LabelAnimationPhotoForce
        ' 
        LabelAnimationPhotoForce.AutoSize = True
        LabelAnimationPhotoForce.Location = New Point(16, 221)
        LabelAnimationPhotoForce.Name = "LabelAnimationPhotoForce"
        LabelAnimationPhotoForce.Size = New Size(70, 25)
        LabelAnimationPhotoForce.TabIndex = 108
        LabelAnimationPhotoForce.Text = "Zoom :"
        ' 
        ' LabelAnimationMouvement
        ' 
        LabelAnimationMouvement.AutoSize = True
        LabelAnimationMouvement.Location = New Point(16, 163)
        LabelAnimationMouvement.Name = "LabelAnimationMouvement"
        LabelAnimationMouvement.Size = New Size(122, 25)
        LabelAnimationMouvement.TabIndex = 100
        LabelAnimationMouvement.Text = "Mouvement :"
        ' 
        ' ComboBoxAnimationArrivee
        ' 
        ComboBoxAnimationArrivee.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationArrivee.FormattingEnabled = True
        ComboBoxAnimationArrivee.Items.AddRange(New Object() {"Au hasard", "Fondu", "Poussée", "Volet", "Zoom", "Flou", "Cercle", "Fondu au noir", "Ouverture", "Stores", "Losange", "Recouvrement", "Rotation", "Retournement", "Fondu lent", "Aucune"})
        ComboBoxAnimationArrivee.Location = New Point(159, 98)
        ComboBoxAnimationArrivee.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationArrivee.Name = "ComboBoxAnimationArrivee"
        ComboBoxAnimationArrivee.Size = New Size(187, 33)
        ComboBoxAnimationArrivee.TabIndex = 99
        ' 
        ' LabelAnimationArrivee
        ' 
        LabelAnimationArrivee.AutoSize = True
        LabelAnimationArrivee.Location = New Point(16, 106)
        LabelAnimationArrivee.Name = "LabelAnimationArrivee"
        LabelAnimationArrivee.Size = New Size(81, 25)
        LabelAnimationArrivee.TabIndex = 98
        LabelAnimationArrivee.Text = "Arrivée :"
        ' 
        ' Label54
        ' 
        Label54.Location = New Point(16, 92)
        Label54.Name = "Label54"
        Label54.Size = New Size(252, 32)
        Label54.TabIndex = 31
        Label54.Text = "Photo au format album"
        ' 
        ' Button26
        ' 
        Button26.Location = New Point(430, 317)
        Button26.Margin = New Padding(3, 2, 3, 2)
        Button26.Name = "Button26"
        Button26.Size = New Size(244, 40)
        Button26.TabIndex = 30
        Button26.Text = "Effacer historique"
        Button26.UseVisualStyleBackColor = True
        ' 
        ' CheckBox17
        ' 
        CheckBox17.AutoSize = True
        CheckBox17.Location = New Point(386, 234)
        CheckBox17.Margin = New Padding(3, 4, 3, 4)
        CheckBox17.Name = "CheckBox17"
        CheckBox17.Size = New Size(22, 21)
        CheckBox17.TabIndex = 29
        CheckBox17.UseVisualStyleBackColor = True
        ' 
        ' Label37
        ' 
        Label37.Location = New Point(16, 230)
        Label37.Name = "Label37"
        Label37.Size = New Size(252, 32)
        Label37.TabIndex = 28
        Label37.Text = "N'afficher que les photos"
        ' 
        ' CheckBox11
        ' 
        CheckBox11.AutoSize = True
        CheckBox11.Location = New Point(386, 278)
        CheckBox11.Margin = New Padding(3, 4, 3, 4)
        CheckBox11.Name = "CheckBox11"
        CheckBox11.Size = New Size(22, 21)
        CheckBox11.TabIndex = 27
        CheckBox11.UseVisualStyleBackColor = True
        ' 
        ' Label30
        ' 
        Label30.Location = New Point(16, 276)
        Label30.Name = "Label30"
        Label30.Size = New Size(252, 32)
        Label30.TabIndex = 26
        Label30.Text = "Tri des photos croissant"
        ' 
        ' PanelSourceLieu
        ' 
        PanelSourceLieu.Controls.Add(RadioLieuEnLigne)
        PanelSourceLieu.Controls.Add(RadioLieuHorsLigne)
        PanelSourceLieu.Location = New Point(617, 34)
        PanelSourceLieu.Margin = New Padding(3, 4, 3, 4)
        PanelSourceLieu.Name = "PanelSourceLieu"
        PanelSourceLieu.Size = New Size(550, 38)
        PanelSourceLieu.TabIndex = 61
        ' 
        ' RadioLieuEnLigne
        ' 
        RadioLieuEnLigne.AutoSize = True
        RadioLieuEnLigne.Location = New Point(270, 4)
        RadioLieuEnLigne.Margin = New Padding(3, 4, 3, 4)
        RadioLieuEnLigne.Name = "RadioLieuEnLigne"
        RadioLieuEnLigne.Size = New Size(254, 29)
        RadioLieuEnLigne.TabIndex = 1
        RadioLieuEnLigne.Text = "En ligne (OpenStreetMap)"
        RadioLieuEnLigne.UseVisualStyleBackColor = True
        ' 
        ' RadioLieuHorsLigne
        ' 
        RadioLieuHorsLigne.AutoSize = True
        RadioLieuHorsLigne.Location = New Point(3, 4)
        RadioLieuHorsLigne.Margin = New Padding(3, 4, 3, 4)
        RadioLieuHorsLigne.Name = "RadioLieuHorsLigne"
        RadioLieuHorsLigne.Size = New Size(234, 29)
        RadioLieuHorsLigne.TabIndex = 0
        RadioLieuHorsLigne.TabStop = True
        RadioLieuHorsLigne.Text = "Hors ligne (base locale)"
        RadioLieuHorsLigne.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxAfficheLieu
        ' 
        CheckBoxAfficheLieu.AutoSize = True
        CheckBoxAfficheLieu.Location = New Point(430, 39)
        CheckBoxAfficheLieu.Margin = New Padding(3, 4, 3, 4)
        CheckBoxAfficheLieu.Name = "CheckBoxAfficheLieu"
        CheckBoxAfficheLieu.Size = New Size(164, 29)
        CheckBoxAfficheLieu.TabIndex = 60
        CheckBoxAfficheLieu.Text = "Avec la localité"
        CheckBoxAfficheLieu.UseVisualStyleBackColor = True
        ' 
        ' CheckBox8
        ' 
        CheckBox8.AutoSize = True
        CheckBox8.Location = New Point(386, 43)
        CheckBox8.Margin = New Padding(3, 4, 3, 4)
        CheckBox8.Name = "CheckBox8"
        CheckBox8.Size = New Size(22, 21)
        CheckBox8.TabIndex = 25
        CheckBox8.UseVisualStyleBackColor = True
        ' 
        ' Label19
        ' 
        Label19.Location = New Point(16, 39)
        Label19.Name = "Label19"
        Label19.Size = New Size(332, 30)
        Label19.TabIndex = 24
        Label19.Text = "Afficher la date de la photo / vidéo"
        ' 
        ' TrackBar6
        ' 
        TrackBar6.AutoSize = False
        TrackBar6.LargeChange = 1
        TrackBar6.Location = New Point(456, 93)
        TrackBar6.Margin = New Padding(3, 4, 3, 4)
        TrackBar6.Maximum = 3600
        TrackBar6.Minimum = 2
        TrackBar6.Name = "TrackBar6"
        TrackBar6.Size = New Size(557, 36)
        TrackBar6.TabIndex = 23
        TrackBar6.Value = 2
        ' 
        ' TrackBar5
        ' 
        TrackBar5.AutoSize = False
        TrackBar5.LargeChange = 10
        TrackBar5.Location = New Point(456, 34)
        TrackBar5.Margin = New Padding(3, 4, 3, 4)
        TrackBar5.Maximum = 3600
        TrackBar5.Minimum = 10
        TrackBar5.Name = "TrackBar5"
        TrackBar5.Size = New Size(557, 36)
        TrackBar5.TabIndex = 22
        TrackBar5.TickFrequency = 60
        TrackBar5.Value = 10
        ' 
        ' CheckBoxLegendeSousPip
        ' 
        CheckBoxLegendeSousPip.AutoSize = True
        CheckBoxLegendeSousPip.Location = New Point(1207, 101)
        CheckBoxLegendeSousPip.Margin = New Padding(3, 4, 3, 4)
        CheckBoxLegendeSousPip.Name = "CheckBoxLegendeSousPip"
        CheckBoxLegendeSousPip.Size = New Size(199, 29)
        CheckBoxLegendeSousPip.TabIndex = 70
        CheckBoxLegendeSousPip.Text = "Centrée sous le PIP"
        CheckBoxLegendeSousPip.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxBandesActives
        ' 
        CheckBoxBandesActives.AutoSize = True
        CheckBoxBandesActives.Location = New Point(1207, 162)
        CheckBoxBandesActives.Margin = New Padding(3, 4, 3, 4)
        CheckBoxBandesActives.Name = "CheckBoxBandesActives"
        CheckBoxBandesActives.Size = New Size(191, 29)
        CheckBoxBandesActives.TabIndex = 71
        CheckBoxBandesActives.Text = "Utiliser les bandes"
        CheckBoxBandesActives.UseVisualStyleBackColor = True
        ' 
        ' LabelVersionMinuterie
        '
        LabelVersionMinuterie.ForeColor = Color.DimGray
        LabelVersionMinuterie.Location = New Point(1152, 66)
        LabelVersionMinuterie.Name = "LabelVersionMinuterie"
        LabelVersionMinuterie.Size = New Size(360, 25)
        LabelVersionMinuterie.TabIndex = 73
        LabelVersionMinuterie.Text = "Slide version"
        LabelVersionMinuterie.TextAlign = ContentAlignment.TopRight
        '
        ' ButtonMinuteries
        '
        ButtonMinuteries.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ButtonMinuteries.BackColor = Color.DodgerBlue
        ButtonMinuteries.Location = New Point(441, 10)
        ButtonMinuteries.Margin = New Padding(3, 4, 3, 4)
        ButtonMinuteries.Name = "ButtonMinuteries"
        ButtonMinuteries.Size = New Size(52, 52)
        ButtonMinuteries.TabIndex = 74
        ButtonMinuteries.UseVisualStyleBackColor = False
        '
        ' LabelVersion
        '
        LabelVersion.ForeColor = Color.DimGray
        LabelVersion.Font = New Font("Segoe UI", 25.2F)
        LabelVersion.Location = New Point(780, 18)
        LabelVersion.Name = "LabelVersion"
        LabelVersion.Size = New Size(780, 72)
        LabelVersion.TabIndex = 72
        LabelVersion.Text = "Slide version"
        LabelVersion.TextAlign = ContentAlignment.TopCenter
        '
        ' CheckBoxReliefBandes
        '
        CheckBoxReliefBandes.AutoSize = True
        CheckBoxReliefBandes.Location = New Point(907, 39)
        CheckBoxReliefBandes.Margin = New Padding(3, 4, 3, 4)
        CheckBoxReliefBandes.Name = "CheckBoxReliefBandes"
        CheckBoxReliefBandes.Size = New Size(290, 29)
        CheckBoxReliefBandes.TabIndex = 912
        CheckBoxReliefBandes.Text = "Relief argenté (lieu, date et horloge)"
        CheckBoxReliefBandes.UseVisualStyleBackColor = True
        '
        ' LabelPoliceBandes
        '
        LabelPoliceBandes.Location = New Point(16, 39)
        LabelPoliceBandes.Name = "LabelPoliceBandes"
        LabelPoliceBandes.Size = New Size(440, 32)
        LabelPoliceBandes.TabIndex = 910
        LabelPoliceBandes.Text = "Police du lieu, de la date et de l'horloge"
        '
        ' ComboBoxPoliceBandes
        '
        ComboBoxPoliceBandes.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxPoliceBandes.DropDownHeight = 400
        ComboBoxPoliceBandes.FormattingEnabled = True
        ComboBoxPoliceBandes.Location = New Point(456, 34)
        ComboBoxPoliceBandes.Margin = New Padding(3, 4, 3, 4)
        ComboBoxPoliceBandes.Name = "ComboBoxPoliceBandes"
        ComboBoxPoliceBandes.Size = New Size(429, 33)
        ComboBoxPoliceBandes.TabIndex = 911
        ' 
        ' ComboBoxPositionBandes
        ' 
        ComboBoxPositionBandes.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxPositionBandes.FormattingEnabled = True
        ComboBoxPositionBandes.Items.AddRange(New Object() {"En haut", "Au milieu", "En bas"})
        ComboBoxPositionBandes.Location = New Point(973, 157)
        ComboBoxPositionBandes.Margin = New Padding(3, 4, 3, 4)
        ComboBoxPositionBandes.Name = "ComboBoxPositionBandes"
        ComboBoxPositionBandes.Size = New Size(220, 33)
        ComboBoxPositionBandes.TabIndex = 69
        ' 
        ' LabelPositionBandes
        ' 
        LabelPositionBandes.Location = New Point(907, 162)
        LabelPositionBandes.Name = "LabelPositionBandes"
        LabelPositionBandes.Size = New Size(66, 32)
        LabelPositionBandes.TabIndex = 68
        LabelPositionBandes.Text = "Place :"
        ' 
        ' ComboBoxCoinLegende
        ' 
        ComboBoxCoinLegende.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxCoinLegende.FormattingEnabled = True
        ComboBoxCoinLegende.Items.AddRange(New Object() {"En bas à gauche", "En bas à droite", "En haut à gauche", "En haut à droite"})
        ComboBoxCoinLegende.Location = New Point(973, 96)
        ComboBoxCoinLegende.Margin = New Padding(3, 4, 3, 4)
        ComboBoxCoinLegende.Name = "ComboBoxCoinLegende"
        ComboBoxCoinLegende.Size = New Size(220, 33)
        ComboBoxCoinLegende.TabIndex = 67
        ' 
        ' LabelCoinLegende
        ' 
        LabelCoinLegende.Location = New Point(907, 101)
        LabelCoinLegende.Name = "LabelCoinLegende"
        LabelCoinLegende.Size = New Size(66, 32)
        LabelCoinLegende.TabIndex = 66
        LabelCoinLegende.Text = "Coin :"
        ' 
        ' LabelValeurTailleLegende
        ' 
        LabelValeurTailleLegende.Location = New Point(386, 101)
        LabelValeurTailleLegende.Name = "LabelValeurTailleLegende"
        LabelValeurTailleLegende.Size = New Size(64, 32)
        LabelValeurTailleLegende.TabIndex = 62
        LabelValeurTailleLegende.Text = "100 %"
        ' 
        ' TrackBarTailleLegende
        ' 
        TrackBarTailleLegende.AutoSize = False
        TrackBarTailleLegende.LargeChange = 25
        TrackBarTailleLegende.Location = New Point(456, 98)
        TrackBarTailleLegende.Margin = New Padding(3, 4, 3, 4)
        TrackBarTailleLegende.Maximum = 500
        TrackBarTailleLegende.Minimum = 50
        TrackBarTailleLegende.Name = "TrackBarTailleLegende"
        TrackBarTailleLegende.Size = New Size(429, 36)
        TrackBarTailleLegende.SmallChange = 5
        TrackBarTailleLegende.TabIndex = 61
        TrackBarTailleLegende.TickStyle = TickStyle.None
        TrackBarTailleLegende.Value = 100
        ' 
        ' LabelTailleLegende
        ' 
        LabelTailleLegende.Location = New Point(16, 101)
        LabelTailleLegende.Name = "LabelTailleLegende"
        LabelTailleLegende.Size = New Size(363, 32)
        LabelTailleLegende.TabIndex = 60
        LabelTailleLegende.Text = "Taille de la localité et date"
        ' 
        ' LabelValeurTailleBandes
        ' 
        LabelValeurTailleBandes.Location = New Point(386, 162)
        LabelValeurTailleBandes.Name = "LabelValeurTailleBandes"
        LabelValeurTailleBandes.Size = New Size(64, 32)
        LabelValeurTailleBandes.TabIndex = 65
        LabelValeurTailleBandes.Text = "100 %"
        ' 
        ' TrackBarTailleBandes
        ' 
        TrackBarTailleBandes.AutoSize = False
        TrackBarTailleBandes.LargeChange = 25
        TrackBarTailleBandes.Location = New Point(456, 160)
        TrackBarTailleBandes.Margin = New Padding(3, 4, 3, 4)
        TrackBarTailleBandes.Maximum = 300
        TrackBarTailleBandes.Minimum = 50
        TrackBarTailleBandes.Name = "TrackBarTailleBandes"
        TrackBarTailleBandes.Size = New Size(429, 36)
        TrackBarTailleBandes.SmallChange = 5
        TrackBarTailleBandes.TabIndex = 64
        TrackBarTailleBandes.TickStyle = TickStyle.None
        TrackBarTailleBandes.Value = 100
        ' 
        ' LabelTailleBandes
        ' 
        LabelTailleBandes.Location = New Point(16, 162)
        LabelTailleBandes.Name = "LabelTailleBandes"
        LabelTailleBandes.Size = New Size(363, 32)
        LabelTailleBandes.TabIndex = 63
        LabelTailleBandes.Text = "Taille de la localité et date sur les côtés"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(RadioButton5)
        GroupBox1.Controls.Add(RadioButton2)
        GroupBox1.Controls.Add(RadioButton1)
        GroupBox1.Enabled = False
        GroupBox1.Location = New Point(460, 165)
        GroupBox1.Margin = New Padding(3, 4, 3, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 4, 3, 4)
        GroupBox1.Size = New Size(281, 152)
        GroupBox1.TabIndex = 11
        GroupBox1.TabStop = False
        ' 
        ' RadioButton5
        ' 
        RadioButton5.AutoSize = True
        RadioButton5.Location = New Point(22, 104)
        RadioButton5.Margin = New Padding(3, 4, 3, 4)
        RadioButton5.Name = "RadioButton5"
        RadioButton5.Size = New Size(182, 29)
        RadioButton5.TabIndex = 2
        RadioButton5.Text = "Sequentiel (Date)"
        RadioButton5.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Checked = True
        RadioButton2.Location = New Point(22, 56)
        RadioButton2.Margin = New Padding(3, 4, 3, 4)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(181, 29)
        RadioButton2.TabIndex = 1
        RadioButton2.TabStop = True
        RadioButton2.Text = "Sequentiel (Liste)"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(22, 15)
        RadioButton1.Margin = New Padding(3, 4, 3, 4)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(94, 29)
        RadioButton1.TabIndex = 0
        RadioButton1.Text = "Classic"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' TextBox3
        ' 
        TextBox3.Enabled = False
        TextBox3.Location = New Point(386, 93)
        TextBox3.Margin = New Padding(3, 4, 3, 4)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(58, 33)
        TextBox3.TabIndex = 10
        ' 
        ' Label9
        ' 
        Label9.Location = New Point(16, 95)
        Label9.Name = "Label9"
        Label9.Size = New Size(363, 32)
        Label9.TabIndex = 9
        Label9.Text = "Affichage d'une photo (secondes)"
        ' 
        ' CheckBox6
        ' 
        CheckBox6.AutoSize = True
        CheckBox6.Location = New Point(386, 325)
        CheckBox6.Margin = New Padding(3, 4, 3, 4)
        CheckBox6.Name = "CheckBox6"
        CheckBox6.Size = New Size(22, 21)
        CheckBox6.TabIndex = 8
        CheckBox6.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.Location = New Point(16, 322)
        Label8.Name = "Label8"
        Label8.Size = New Size(252, 32)
        Label8.TabIndex = 7
        Label8.Text = "Reprendre le diaporama"
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(386, 186)
        CheckBox2.Margin = New Padding(3, 4, 3, 4)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(22, 21)
        CheckBox2.TabIndex = 6
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.Location = New Point(16, 184)
        Label4.Name = "Label4"
        Label4.Size = New Size(252, 32)
        Label4.TabIndex = 5
        Label4.Text = "Photo aléatoire"
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(386, 49)
        CheckBox1.Margin = New Padding(3, 4, 3, 4)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(22, 21)
        CheckBox1.TabIndex = 4
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.Location = New Point(16, 46)
        Label3.Name = "Label3"
        Label3.Size = New Size(252, 32)
        Label3.TabIndex = 2
        Label3.Text = "Photo au format 16/9"
        ' 
        ' TextBox1
        ' 
        TextBox1.Enabled = False
        TextBox1.Location = New Point(386, 34)
        TextBox1.Margin = New Padding(3, 4, 3, 4)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(58, 33)
        TextBox1.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.Location = New Point(16, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(363, 32)
        Label1.TabIndex = 0
        Label1.Text = "Séquence de photos (secondes)"
        ' 
        ' GroupBoxVideosDuree
        ' 
        GroupBoxVideosDuree.Controls.Add(TrackBar11)
        GroupBoxVideosDuree.Controls.Add(TextBox18)
        GroupBoxVideosDuree.Controls.Add(Label43)
        GroupBoxVideosDuree.Controls.Add(TrackBar4)
        GroupBoxVideosDuree.Controls.Add(TextBox2)
        GroupBoxVideosDuree.Controls.Add(Label2)
        GroupBoxVideosDuree.Location = New Point(10, 10)
        GroupBoxVideosDuree.Name = "GroupBoxVideosDuree"
        GroupBoxVideosDuree.Size = New Size(1060, 141)
        GroupBoxVideosDuree.TabIndex = 101
        GroupBoxVideosDuree.TabStop = False
        GroupBoxVideosDuree.Text = "Durée et PIP"
        ' 
        ' GroupBoxVideosDossiers
        ' 
        GroupBoxVideosDossiers.Controls.Add(Button12)
        GroupBoxVideosDossiers.Controls.Add(TextBox6)
        GroupBoxVideosDossiers.Controls.Add(Label12)
        GroupBoxVideosDossiers.Controls.Add(Button11)
        GroupBoxVideosDossiers.Controls.Add(Button10)
        GroupBoxVideosDossiers.Controls.Add(TextBox5)
        GroupBoxVideosDossiers.Controls.Add(Label11)
        GroupBoxVideosDossiers.Controls.Add(TextBox4)
        GroupBoxVideosDossiers.Controls.Add(Label10)
        GroupBoxVideosDossiers.Location = New Point(10, 161)
        GroupBoxVideosDossiers.Name = "GroupBoxVideosDossiers"
        GroupBoxVideosDossiers.Size = New Size(1060, 199)
        GroupBoxVideosDossiers.TabIndex = 102
        GroupBoxVideosDossiers.TabStop = False
        GroupBoxVideosDossiers.Text = "Dossiers par défaut"
        ' 
        ' GroupBoxDejaVu
        ' 
        GroupBoxDejaVu.Controls.Add(ProgressBarDejaVuVideos)
        GroupBoxDejaVu.Controls.Add(LabelDejaVuVideos)
        GroupBoxDejaVu.Controls.Add(ProgressBarDejaVuPhotos)
        GroupBoxDejaVu.Controls.Add(LabelDejaVuPhotos)
        GroupBoxDejaVu.Location = New Point(1080, 10)
        GroupBoxDejaVu.Name = "GroupBoxDejaVu"
        GroupBoxDejaVu.Size = New Size(366, 350)
        GroupBoxDejaVu.TabIndex = 105
        GroupBoxDejaVu.TabStop = False
        GroupBoxDejaVu.Text = "Déjà vu (cases cochées)"
        ' 
        ' LabelDejaVuPhotos
        ' 
        LabelDejaVuPhotos.Location = New Point(16, 26)
        LabelDejaVuPhotos.Name = "LabelDejaVuPhotos"
        LabelDejaVuPhotos.Size = New Size(334, 112)
        LabelDejaVuPhotos.TabIndex = 0
        LabelDejaVuPhotos.Text = "Photos : "
        ' 
        ' ProgressBarDejaVuPhotos
        ' 
        ProgressBarDejaVuPhotos.Location = New Point(16, 140)
        ProgressBarDejaVuPhotos.Name = "ProgressBarDejaVuPhotos"
        ProgressBarDejaVuPhotos.Size = New Size(334, 26)
        ProgressBarDejaVuPhotos.TabIndex = 1
        ' 
        ' LabelDejaVuVideos
        ' 
        LabelDejaVuVideos.Location = New Point(16, 178)
        LabelDejaVuVideos.Name = "LabelDejaVuVideos"
        LabelDejaVuVideos.Size = New Size(334, 112)
        LabelDejaVuVideos.TabIndex = 2
        LabelDejaVuVideos.Text = "Vidéos : "
        ' 
        ' ProgressBarDejaVuVideos
        ' 
        ProgressBarDejaVuVideos.Location = New Point(16, 294)
        ProgressBarDejaVuVideos.Name = "ProgressBarDejaVuVideos"
        ProgressBarDejaVuVideos.Size = New Size(334, 26)
        ProgressBarDejaVuVideos.TabIndex = 3
        ' 
        ' TimerDejaVu
        ' 
        TimerDejaVu.Enabled = True
        TimerDejaVu.Interval = 4000
        '
        ' LabelHeureFixe
        '
        LabelHeureFixe.BackColor = Color.FromArgb(62, 48, 26)
        LabelHeureFixe.BorderStyle = BorderStyle.FixedSingle
        LabelHeureFixe.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        LabelHeureFixe.ForeColor = Color.FromArgb(255, 190, 80)
        LabelHeureFixe.Location = New Point(300, 300)
        LabelHeureFixe.Name = "LabelHeureFixe"
        LabelHeureFixe.Padding = New Padding(10, 6, 10, 6)
        LabelHeureFixe.Size = New Size(560, 44)
        LabelHeureFixe.TabIndex = 200
        LabelHeureFixe.Text = "Cette heure n'est plus paramétrée : elle est maintenant fixe."
        LabelHeureFixe.TextAlign = ContentAlignment.MiddleLeft
        LabelHeureFixe.Visible = False
        '
        ' TimerHeureFixe
        '
        TimerHeureFixe.Interval = 9000
        ' GroupBoxVideosAnimation
        ' 
        GroupBoxVideosAnimation.Controls.Add(ComboBoxAnimationVideo)
        GroupBoxVideosAnimation.Controls.Add(ComboBoxAnimationVideoMouvement)
        GroupBoxVideosAnimation.Controls.Add(ComboBoxAnimationVideoCouleurs)
        GroupBoxVideosAnimation.Controls.Add(LabelAnimationVideoCouleurs)
        GroupBoxVideosAnimation.Controls.Add(ComboBoxAnimationVideoForce)
        GroupBoxVideosAnimation.Controls.Add(ComboBoxAnimationVideoBandes)
        GroupBoxVideosAnimation.Controls.Add(ButtonHasardVideos)
        GroupBoxVideosAnimation.Controls.Add(CheckBoxFondFlouVideo)
        GroupBoxVideosAnimation.Controls.Add(LabelAnimationVideoBandes)
        GroupBoxVideosAnimation.Controls.Add(LabelAnimationVideoForce)
        GroupBoxVideosAnimation.Controls.Add(LabelAnimationVideoMouvement)
        GroupBoxVideosAnimation.Controls.Add(LabelAnimationVideo)
        GroupBoxVideosAnimation.Controls.Add(CheckBoxAnimerVideos)
        GroupBoxVideosAnimation.Controls.Add(LabelAnimerVideos)
        GroupBoxVideosAnimation.Location = New Point(10, 370)
        GroupBoxVideosAnimation.Name = "GroupBoxVideosAnimation"
        GroupBoxVideosAnimation.Size = New Size(1436, 203)
        GroupBoxVideosAnimation.TabIndex = 103
        GroupBoxVideosAnimation.TabStop = False
        GroupBoxVideosAnimation.Text = "Animation des vidéos"
        ' 
        ' GroupBoxVideosOptions
        ' 
        GroupBoxVideosOptions.Controls.Add(CheckBox25)
        GroupBoxVideosOptions.Controls.Add(Label47)
        GroupBoxVideosOptions.Controls.Add(CheckBox21)
        GroupBoxVideosOptions.Controls.Add(CheckBox18)
        GroupBoxVideosOptions.Controls.Add(Label38)
        GroupBoxVideosOptions.Controls.Add(Label35)
        GroupBoxVideosOptions.Controls.Add(CheckBox12)
        GroupBoxVideosOptions.Controls.Add(Label31)
        GroupBoxVideosOptions.Controls.Add(CheckBox7)
        GroupBoxVideosOptions.Controls.Add(Label17)
        GroupBoxVideosOptions.Controls.Add(CheckBox3)
        GroupBoxVideosOptions.Controls.Add(Label5)
        GroupBoxVideosOptions.Location = New Point(10, 583)
        GroupBoxVideosOptions.Name = "GroupBoxVideosOptions"
        GroupBoxVideosOptions.Size = New Size(1436, 246)
        GroupBoxVideosOptions.TabIndex = 104
        GroupBoxVideosOptions.TabStop = False
        GroupBoxVideosOptions.Text = "Options"
        ' 
        ' TabPage3
        ' 
        TabPage3.Controls.Add(GroupBoxDejaVu)
        TabPage3.Controls.Add(GroupBoxVideosDuree)
        TabPage3.Controls.Add(GroupBoxVideosDossiers)
        TabPage3.Controls.Add(GroupBoxVideosAnimation)
        TabPage3.Controls.Add(GroupBoxVideosOptions)
        TabPage3.Location = New Point(4, 34)
        TabPage3.Margin = New Padding(3, 4, 3, 4)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3, 4, 3, 4)
        TabPage3.Size = New Size(1570, 970)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Videos"
        TabPage3.UseVisualStyleBackColor = True
        ' 
        ' LabelPartieVideos4
        ' 
        LabelPartieVideos4.AutoSize = True
        LabelPartieVideos4.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartieVideos4.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartieVideos4.Location = New Point(26, 657)
        LabelPartieVideos4.Name = "LabelPartieVideos4"
        LabelPartieVideos4.Size = New Size(90, 25)
        LabelPartieVideos4.TabIndex = 900
        LabelPartieVideos4.Text = "OPTIONS"
        ' 
        ' LabelPartieVideos3
        ' 
        LabelPartieVideos3.AutoSize = True
        LabelPartieVideos3.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartieVideos3.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartieVideos3.Location = New Point(26, 424)
        LabelPartieVideos3.Name = "LabelPartieVideos3"
        LabelPartieVideos3.Size = New Size(219, 25)
        LabelPartieVideos3.TabIndex = 900
        LabelPartieVideos3.Text = "ANIMATION DES VIDÉOS"
        ' 
        ' LabelPartieVideos2
        ' 
        LabelPartieVideos2.AutoSize = True
        LabelPartieVideos2.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartieVideos2.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartieVideos2.Location = New Point(26, 194)
        LabelPartieVideos2.Name = "LabelPartieVideos2"
        LabelPartieVideos2.Size = New Size(202, 25)
        LabelPartieVideos2.TabIndex = 900
        LabelPartieVideos2.Text = "DOSSIERS PAR DÉFAUT"
        ' 
        ' LabelPartieVideos1
        ' 
        LabelPartieVideos1.AutoSize = True
        LabelPartieVideos1.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartieVideos1.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartieVideos1.Location = New Point(26, 22)
        LabelPartieVideos1.Name = "LabelPartieVideos1"
        LabelPartieVideos1.Size = New Size(123, 25)
        LabelPartieVideos1.TabIndex = 900
        LabelPartieVideos1.Text = "DURÉE ET PIP"
        ' 
        ' CheckBox25
        ' 
        CheckBox25.AutoSize = True
        CheckBox25.Location = New Point(1130, 38)
        CheckBox25.Margin = New Padding(3, 4, 3, 4)
        CheckBox25.Name = "CheckBox25"
        CheckBox25.Size = New Size(22, 21)
        CheckBox25.TabIndex = 44
        CheckBox25.UseVisualStyleBackColor = True
        ' 
        ' ComboBoxAnimationVideo
        ' 
        ComboBoxAnimationVideo.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationVideo.FormattingEnabled = True
        ComboBoxAnimationVideo.Items.AddRange(New Object() {"Au hasard", "Fondu", "Poussée", "Volet", "Cercle", "Zoom", "Fondu au noir", "Ouverture", "Stores", "Fondu lent", "Aucune"})
        ComboBoxAnimationVideo.Location = New Point(562, 34)
        ComboBoxAnimationVideo.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationVideo.Name = "ComboBoxAnimationVideo"
        ComboBoxAnimationVideo.Size = New Size(187, 33)
        ComboBoxAnimationVideo.TabIndex = 105
        ' 
        ' ComboBoxAnimationVideoMouvement
        ' 
        ComboBoxAnimationVideoMouvement.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationVideoMouvement.FormattingEnabled = True
        ComboBoxAnimationVideoMouvement.Items.AddRange(New Object() {"Au hasard", "Avancer", "Reculer", "Glisser", "Aucun"})
        ComboBoxAnimationVideoMouvement.Location = New Point(899, 34)
        ComboBoxAnimationVideoMouvement.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationVideoMouvement.Name = "ComboBoxAnimationVideoMouvement"
        ComboBoxAnimationVideoMouvement.Size = New Size(187, 33)
        ComboBoxAnimationVideoMouvement.TabIndex = 107
        ' 
        ' ComboBoxAnimationVideoCouleurs
        ' 
        ComboBoxAnimationVideoCouleurs.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationVideoCouleurs.FormattingEnabled = True
        ComboBoxAnimationVideoCouleurs.Items.AddRange(New Object() {"Normales", "Noir et blanc"})
        ComboBoxAnimationVideoCouleurs.Location = New Point(584, 156)
        ComboBoxAnimationVideoCouleurs.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationVideoCouleurs.Name = "ComboBoxAnimationVideoCouleurs"
        ComboBoxAnimationVideoCouleurs.Size = New Size(187, 33)
        ComboBoxAnimationVideoCouleurs.TabIndex = 123
        ' 
        ' LabelAnimationVideoCouleurs
        ' 
        LabelAnimationVideoCouleurs.AutoSize = True
        LabelAnimationVideoCouleurs.Location = New Point(452, 163)
        LabelAnimationVideoCouleurs.Name = "LabelAnimationVideoCouleurs"
        LabelAnimationVideoCouleurs.Size = New Size(96, 25)
        LabelAnimationVideoCouleurs.TabIndex = 122
        LabelAnimationVideoCouleurs.Text = "Couleurs :"
        ' 
        ' ComboBoxAnimationVideoForce
        ' 
        ComboBoxAnimationVideoForce.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationVideoForce.FormattingEnabled = True
        ComboBoxAnimationVideoForce.Items.AddRange(New Object() {"Normal", "Fort", "Très fort", "Aucun"})
        ComboBoxAnimationVideoForce.Location = New Point(1178, 34)
        ComboBoxAnimationVideoForce.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationVideoForce.Name = "ComboBoxAnimationVideoForce"
        ComboBoxAnimationVideoForce.Size = New Size(187, 33)
        ComboBoxAnimationVideoForce.TabIndex = 111
        ' 
        ' ComboBoxAnimationVideoBandes
        ' 
        ComboBoxAnimationVideoBandes.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxAnimationVideoBandes.FormattingEnabled = True
        ComboBoxAnimationVideoBandes.Items.AddRange(New Object() {"Les laisser", "Agrandir la vidéo"})
        ComboBoxAnimationVideoBandes.Location = New Point(584, 95)
        ComboBoxAnimationVideoBandes.Margin = New Padding(3, 4, 3, 4)
        ComboBoxAnimationVideoBandes.Name = "ComboBoxAnimationVideoBandes"
        ComboBoxAnimationVideoBandes.Size = New Size(209, 33)
        ComboBoxAnimationVideoBandes.TabIndex = 113
        ' 
        ' ButtonHasardVideos
        ' 
        ButtonHasardVideos.Location = New Point(1211, 89)
        ButtonHasardVideos.Margin = New Padding(3, 4, 3, 4)
        ButtonHasardVideos.Name = "ButtonHasardVideos"
        ButtonHasardVideos.Size = New Size(209, 40)
        ButtonHasardVideos.TabIndex = 116
        ButtonHasardVideos.Text = "Choix du hasard..."
        ButtonHasardVideos.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxFondFlouVideo
        ' 
        CheckBoxFondFlouVideo.AutoSize = True
        CheckBoxFondFlouVideo.Location = New Point(822, 97)
        CheckBoxFondFlouVideo.Margin = New Padding(3, 4, 3, 4)
        CheckBoxFondFlouVideo.Name = "CheckBoxFondFlouVideo"
        CheckBoxFondFlouVideo.Size = New Size(371, 29)
        CheckBoxFondFlouVideo.TabIndex = 114
        CheckBoxFondFlouVideo.Text = "Fond flou animé dans les bandes noires"
        CheckBoxFondFlouVideo.UseVisualStyleBackColor = True
        ' 
        ' LabelAnimationVideoBandes
        ' 
        LabelAnimationVideoBandes.AutoSize = True
        LabelAnimationVideoBandes.Location = New Point(452, 101)
        LabelAnimationVideoBandes.Name = "LabelAnimationVideoBandes"
        LabelAnimationVideoBandes.Size = New Size(139, 25)
        LabelAnimationVideoBandes.TabIndex = 112
        LabelAnimationVideoBandes.Text = "Bandes noires :"
        ' 
        ' LabelAnimationVideoForce
        ' 
        LabelAnimationVideoForce.AutoSize = True
        LabelAnimationVideoForce.Location = New Point(1110, 40)
        LabelAnimationVideoForce.Name = "LabelAnimationVideoForce"
        LabelAnimationVideoForce.Size = New Size(70, 25)
        LabelAnimationVideoForce.TabIndex = 110
        LabelAnimationVideoForce.Text = "Zoom :"
        ' 
        ' LabelAnimationVideoMouvement
        ' 
        LabelAnimationVideoMouvement.AutoSize = True
        LabelAnimationVideoMouvement.Location = New Point(773, 40)
        LabelAnimationVideoMouvement.Name = "LabelAnimationVideoMouvement"
        LabelAnimationVideoMouvement.Size = New Size(122, 25)
        LabelAnimationVideoMouvement.TabIndex = 106
        LabelAnimationVideoMouvement.Text = "Mouvement :"
        ' 
        ' LabelAnimationVideo
        ' 
        LabelAnimationVideo.AutoSize = True
        LabelAnimationVideo.Location = New Point(452, 40)
        LabelAnimationVideo.Name = "LabelAnimationVideo"
        LabelAnimationVideo.Size = New Size(103, 25)
        LabelAnimationVideo.TabIndex = 104
        LabelAnimationVideo.Text = "Transition :"
        ' 
        ' CheckBoxAnimerVideos
        ' 
        CheckBoxAnimerVideos.AutoSize = True
        CheckBoxAnimerVideos.Location = New Point(386, 43)
        CheckBoxAnimerVideos.Margin = New Padding(3, 4, 3, 4)
        CheckBoxAnimerVideos.Name = "CheckBoxAnimerVideos"
        CheckBoxAnimerVideos.Size = New Size(22, 21)
        CheckBoxAnimerVideos.TabIndex = 103
        CheckBoxAnimerVideos.UseVisualStyleBackColor = True
        ' 
        ' LabelAnimerVideos
        ' 
        LabelAnimerVideos.Location = New Point(16, 40)
        LabelAnimerVideos.Name = "LabelAnimerVideos"
        LabelAnimerVideos.Size = New Size(252, 32)
        LabelAnimerVideos.TabIndex = 102
        LabelAnimerVideos.Text = "Animer les vidéos"
        ' 
        ' Label47
        ' 
        Label47.Location = New Point(760, 34)
        Label47.Name = "Label47"
        Label47.Size = New Size(252, 32)
        Label47.TabIndex = 43
        Label47.Text = "Plan B en cas d'erreur"
        ' 
        ' TrackBar11
        ' 
        TrackBar11.AutoSize = False
        TrackBar11.LargeChange = 2
        TrackBar11.Location = New Point(456, 91)
        TrackBar11.Margin = New Padding(3, 4, 3, 4)
        TrackBar11.Maximum = 100
        TrackBar11.Name = "TrackBar11"
        TrackBar11.Size = New Size(208, 36)
        TrackBar11.TabIndex = 42
        TrackBar11.TickFrequency = 60
        TrackBar11.Value = 10
        ' 
        ' TextBox18
        ' 
        TextBox18.Enabled = False
        TextBox18.Location = New Point(386, 91)
        TextBox18.Margin = New Padding(3, 4, 3, 4)
        TextBox18.Name = "TextBox18"
        TextBox18.Size = New Size(58, 33)
        TextBox18.TabIndex = 41
        ' 
        ' Label43
        ' 
        Label43.Location = New Point(16, 95)
        Label43.Name = "Label43"
        Label43.Size = New Size(364, 32)
        Label43.TabIndex = 40
        Label43.Text = "Taille du PIP par défaut"
        ' 
        ' CheckBox21
        ' 
        CheckBox21.AutoSize = True
        CheckBox21.Location = New Point(1130, 92)
        CheckBox21.Margin = New Padding(3, 4, 3, 4)
        CheckBox21.Name = "CheckBox21"
        CheckBox21.Size = New Size(22, 21)
        CheckBox21.TabIndex = 37
        CheckBox21.UseVisualStyleBackColor = True
        ' 
        ' CheckBox18
        ' 
        CheckBox18.AutoSize = True
        CheckBox18.Location = New Point(386, 38)
        CheckBox18.Margin = New Padding(3, 4, 3, 4)
        CheckBox18.Name = "CheckBox18"
        CheckBox18.Size = New Size(22, 21)
        CheckBox18.TabIndex = 33
        CheckBox18.UseVisualStyleBackColor = True
        ' 
        ' Label38
        ' 
        Label38.Location = New Point(16, 34)
        Label38.Name = "Label38"
        Label38.Size = New Size(252, 32)
        Label38.TabIndex = 32
        Label38.Text = "N'afficher que les vidéos"
        ' 
        ' Label35
        ' 
        Label35.Location = New Point(760, 89)
        Label35.Name = "Label35"
        Label35.Size = New Size(252, 32)
        Label35.TabIndex = 30
        Label35.Text = "Volume Boost"
        ' 
        ' CheckBox12
        ' 
        CheckBox12.AutoSize = True
        CheckBox12.Location = New Point(386, 148)
        CheckBox12.Margin = New Padding(3, 4, 3, 4)
        CheckBox12.Name = "CheckBox12"
        CheckBox12.Size = New Size(22, 21)
        CheckBox12.TabIndex = 29
        CheckBox12.UseVisualStyleBackColor = True
        ' 
        ' Label31
        ' 
        Label31.Location = New Point(16, 145)
        Label31.Name = "Label31"
        Label31.Size = New Size(252, 32)
        Label31.TabIndex = 28
        Label31.Text = "Tri des vidéos croissant"
        ' 
        ' CheckBox7
        ' 
        CheckBox7.AutoSize = True
        CheckBox7.Location = New Point(386, 202)
        CheckBox7.Margin = New Padding(3, 4, 3, 4)
        CheckBox7.Name = "CheckBox7"
        CheckBox7.Size = New Size(22, 21)
        CheckBox7.TabIndex = 23
        CheckBox7.UseVisualStyleBackColor = True
        ' 
        ' Label17
        ' 
        Label17.Location = New Point(16, 200)
        Label17.Name = "Label17"
        Label17.Size = New Size(252, 32)
        Label17.TabIndex = 22
        Label17.Text = "Fenêtre sans rebord"
        ' 
        ' TrackBar4
        ' 
        TrackBar4.AutoSize = False
        TrackBar4.LargeChange = 10
        TrackBar4.Location = New Point(456, 34)
        TrackBar4.Margin = New Padding(3, 4, 3, 4)
        TrackBar4.Maximum = 3600
        TrackBar4.Minimum = 2
        TrackBar4.Name = "TrackBar4"
        TrackBar4.Size = New Size(557, 36)
        TrackBar4.TabIndex = 21
        TrackBar4.TickFrequency = 60
        TrackBar4.Value = 10
        ' 
        ' Button12
        ' 
        Button12.Font = New Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button12.Location = New Point(386, 151)
        Button12.Margin = New Padding(3, 4, 3, 4)
        Button12.Name = "Button12"
        Button12.Size = New Size(56, 34)
        Button12.TabIndex = 17
        Button12.Text = "..."
        Button12.UseVisualStyleBackColor = True
        ' 
        ' TextBox6
        ' 
        TextBox6.Location = New Point(452, 151)
        TextBox6.Margin = New Padding(3, 4, 3, 4)
        TextBox6.Name = "TextBox6"
        TextBox6.Size = New Size(561, 33)
        TextBox6.TabIndex = 16
        ' 
        ' Label12
        ' 
        Label12.Location = New Point(16, 154)
        Label12.Name = "Label12"
        Label12.Size = New Size(366, 31)
        Label12.TabIndex = 15
        Label12.Text = "Répertoire par défaut Freebox"
        ' 
        ' Button11
        ' 
        Button11.Font = New Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button11.Location = New Point(386, 92)
        Button11.Margin = New Padding(3, 4, 3, 4)
        Button11.Name = "Button11"
        Button11.Size = New Size(56, 34)
        Button11.TabIndex = 14
        Button11.Text = "..."
        Button11.UseVisualStyleBackColor = True
        ' 
        ' Button10
        ' 
        Button10.Font = New Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button10.Location = New Point(386, 34)
        Button10.Margin = New Padding(3, 4, 3, 4)
        Button10.Name = "Button10"
        Button10.Size = New Size(56, 34)
        Button10.TabIndex = 13
        Button10.Text = "..."
        Button10.UseVisualStyleBackColor = True
        ' 
        ' TextBox5
        ' 
        TextBox5.Location = New Point(452, 92)
        TextBox5.Margin = New Padding(3, 4, 3, 4)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(561, 33)
        TextBox5.TabIndex = 12
        ' 
        ' Label11
        ' 
        Label11.Location = New Point(16, 96)
        Label11.Name = "Label11"
        Label11.Size = New Size(366, 31)
        Label11.TabIndex = 11
        Label11.Text = "Répertoire par défaut Dreambox"
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(452, 34)
        TextBox4.Margin = New Padding(3, 4, 3, 4)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(561, 33)
        TextBox4.TabIndex = 10
        ' 
        ' Label10
        ' 
        Label10.Location = New Point(16, 38)
        Label10.Name = "Label10"
        Label10.Size = New Size(366, 31)
        Label10.TabIndex = 9
        Label10.Text = "Répertoire par défaut DivX"
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(386, 92)
        CheckBox3.Margin = New Padding(3, 4, 3, 4)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(22, 21)
        CheckBox3.TabIndex = 8
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.Location = New Point(16, 89)
        Label5.Name = "Label5"
        Label5.Size = New Size(252, 32)
        Label5.TabIndex = 7
        Label5.Text = "Vidéo aléatoire"
        ' 
        ' TextBox2
        ' 
        TextBox2.Enabled = False
        TextBox2.Location = New Point(386, 34)
        TextBox2.Margin = New Padding(3, 4, 3, 4)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(58, 33)
        TextBox2.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.Location = New Point(16, 37)
        Label2.Name = "Label2"
        Label2.Size = New Size(364, 32)
        Label2.TabIndex = 2
        Label2.Text = "Séquence de vidéos (secondes)"
        ' 
        ' GroupBoxAudioSon
        ' 
        GroupBoxAudioSon.Controls.Add(GroupBox9)
        GroupBoxAudioSon.Controls.Add(CheckBox5)
        GroupBoxAudioSon.Controls.Add(Label7)
        GroupBoxAudioSon.Controls.Add(CheckBox4)
        GroupBoxAudioSon.Controls.Add(Label6)
        GroupBoxAudioSon.Location = New Point(10, 10)
        GroupBoxAudioSon.Name = "GroupBoxAudioSon"
        GroupBoxAudioSon.Size = New Size(680, 226)
        GroupBoxAudioSon.TabIndex = 101
        GroupBoxAudioSon.TabStop = False
        GroupBoxAudioSon.Text = "Son"
        ' 
        ' GroupBoxAudioVolumes
        ' 
        GroupBoxAudioVolumes.Controls.Add(LabelVolumeDeezer)
        GroupBoxAudioVolumes.Controls.Add(TextBoxVolumeDeezer)
        GroupBoxAudioVolumes.Controls.Add(TrackBarVolumeDeezer)
        GroupBoxAudioVolumes.Controls.Add(TrackBar12)
        GroupBoxAudioVolumes.Controls.Add(TextBox25)
        GroupBoxAudioVolumes.Controls.Add(Label52)
        GroupBoxAudioVolumes.Controls.Add(TrackBar10)
        GroupBoxAudioVolumes.Controls.Add(TextBox17)
        GroupBoxAudioVolumes.Controls.Add(Label41)
        GroupBoxAudioVolumes.Controls.Add(TrackBar9)
        GroupBoxAudioVolumes.Controls.Add(TextBox14)
        GroupBoxAudioVolumes.Controls.Add(Label29)
        GroupBoxAudioVolumes.Controls.Add(TrackBar7)
        GroupBoxAudioVolumes.Controls.Add(TextBox11)
        GroupBoxAudioVolumes.Controls.Add(Label20)
        GroupBoxAudioVolumes.Controls.Add(TrackBar3)
        GroupBoxAudioVolumes.Controls.Add(TrackBar2)
        GroupBoxAudioVolumes.Controls.Add(TrackBar1)
        GroupBoxAudioVolumes.Controls.Add(TextBox9)
        GroupBoxAudioVolumes.Controls.Add(Label16)
        GroupBoxAudioVolumes.Controls.Add(TextBox8)
        GroupBoxAudioVolumes.Controls.Add(Label15)
        GroupBoxAudioVolumes.Controls.Add(TextBox7)
        GroupBoxAudioVolumes.Controls.Add(Label14)
        GroupBoxAudioVolumes.Location = New Point(10, 246)
        GroupBoxAudioVolumes.Name = "GroupBoxAudioVolumes"
        GroupBoxAudioVolumes.Size = New Size(680, 470)
        GroupBoxAudioVolumes.TabIndex = 102
        GroupBoxAudioVolumes.TabStop = False
        GroupBoxAudioVolumes.Text = "Volumes"
        ' 
        ' GroupBoxAudioOptions
        ' 
        GroupBoxAudioOptions.Controls.Add(CheckBox28)
        GroupBoxAudioOptions.Controls.Add(Label53)
        GroupBoxAudioOptions.Controls.Add(CheckBoxLisserSon)
        GroupBoxAudioOptions.Controls.Add(ButtonRazLissage)
        GroupBoxAudioOptions.Controls.Add(LabelLisserSon)
        GroupBoxAudioOptions.Location = New Point(10, 746)
        GroupBoxAudioOptions.Name = "GroupBoxAudioOptions"
        GroupBoxAudioOptions.Size = New Size(680, 137)
        GroupBoxAudioOptions.TabIndex = 103
        GroupBoxAudioOptions.TabStop = False
        GroupBoxAudioOptions.Text = "Options"
        ' 
        ' TabPage4
        ' 
        TabPage4.Controls.Add(GroupBoxAudioSon)
        TabPage4.Controls.Add(GroupBoxAudioVolumes)
        TabPage4.Controls.Add(GroupBoxAudioOptions)
        TabPage4.Controls.Add(GroupBoxDeezer)
        TabPage4.Controls.Add(GroupBoxPochette)
        TabPage4.Controls.Add(GroupBox4)
        TabPage4.Location = New Point(4, 34)
        TabPage4.Margin = New Padding(3, 4, 3, 4)
        TabPage4.Name = "TabPage4"
        TabPage4.Size = New Size(1570, 970)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Audio"
        TabPage4.UseVisualStyleBackColor = True
        ' 
        ' LabelPartieAudio3
        ' 
        LabelPartieAudio3.AutoSize = True
        LabelPartieAudio3.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartieAudio3.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartieAudio3.Location = New Point(26, 702)
        LabelPartieAudio3.Name = "LabelPartieAudio3"
        LabelPartieAudio3.Size = New Size(90, 25)
        LabelPartieAudio3.TabIndex = 900
        LabelPartieAudio3.Text = "OPTIONS"
        ' 
        ' LabelPartieAudio2
        ' 
        LabelPartieAudio2.AutoSize = True
        LabelPartieAudio2.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartieAudio2.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartieAudio2.Location = New Point(26, 255)
        LabelPartieAudio2.Name = "LabelPartieAudio2"
        LabelPartieAudio2.Size = New Size(96, 25)
        LabelPartieAudio2.TabIndex = 900
        LabelPartieAudio2.Text = "VOLUMES"
        ' 
        ' LabelPartieAudio1
        ' 
        LabelPartieAudio1.AutoSize = True
        LabelPartieAudio1.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold)
        LabelPartieAudio1.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(134))
        LabelPartieAudio1.Location = New Point(26, 22)
        LabelPartieAudio1.Name = "LabelPartieAudio1"
        LabelPartieAudio1.Size = New Size(50, 25)
        LabelPartieAudio1.TabIndex = 900
        LabelPartieAudio1.Text = "SON"
        ' 
        ' CheckBox28
        ' 
        CheckBox28.AutoSize = True
        CheckBox28.Location = New Point(320, 38)
        CheckBox28.Margin = New Padding(3, 4, 3, 4)
        CheckBox28.Name = "CheckBox28"
        CheckBox28.Size = New Size(22, 21)
        CheckBox28.TabIndex = 37
        CheckBox28.UseVisualStyleBackColor = True
        ' 
        ' Label53
        ' 
        Label53.Location = New Point(16, 34)
        Label53.Name = "Label53"
        Label53.Size = New Size(294, 32)
        Label53.TabIndex = 36
        Label53.Text = "Son coupé (VolumeOFF)"
        ' 
        ' CheckBoxLisserSon
        ' 
        CheckBoxLisserSon.AutoSize = True
        CheckBoxLisserSon.Location = New Point(320, 93)
        CheckBoxLisserSon.Margin = New Padding(3, 4, 3, 4)
        CheckBoxLisserSon.Name = "CheckBoxLisserSon"
        CheckBoxLisserSon.Size = New Size(22, 21)
        CheckBoxLisserSon.TabIndex = 91
        CheckBoxLisserSon.UseVisualStyleBackColor = True
        ' 
        ' ButtonRazLissage
        ' 
        ButtonRazLissage.Location = New Point(364, 81)
        ButtonRazLissage.Margin = New Padding(3, 4, 3, 4)
        ButtonRazLissage.Name = "ButtonRazLissage"
        ButtonRazLissage.Size = New Size(165, 42)
        ButtonRazLissage.TabIndex = 92
        ButtonRazLissage.Text = "RAZ du lissage"
        ToolTip1.SetToolTip(ButtonRazLissage, "Oublier les niveaux mesurés : chaque musique et vidéo sera remesurée à sa prochaine lecture")
        ButtonRazLissage.UseVisualStyleBackColor = True
        ' 
        ' LabelLisserSon
        ' 
        LabelLisserSon.Location = New Point(16, 91)
        LabelLisserSon.Name = "LabelLisserSon"
        LabelLisserSon.Size = New Size(294, 32)
        LabelLisserSon.TabIndex = 90
        LabelLisserSon.Text = "Lisser le son (musique / vidéos)"
        ' 
        ' TrackBar12
        ' 
        TrackBar12.AutoSize = False
        TrackBar12.LargeChange = 1
        TrackBar12.Location = New Point(379, 310)
        TrackBar12.Margin = New Padding(3, 4, 3, 4)
        TrackBar12.Maximum = 100
        TrackBar12.Name = "TrackBar12"
        TrackBar12.Size = New Size(246, 36)
        TrackBar12.TabIndex = 35
        TrackBar12.TickFrequency = 10
        ' 
        ' TextBox25
        ' 
        TextBox25.Enabled = False
        TextBox25.Location = New Point(320, 310)
        TextBox25.Margin = New Padding(3, 4, 3, 4)
        TextBox25.Name = "TextBox25"
        TextBox25.Size = New Size(50, 33)
        TextBox25.TabIndex = 34
        TextBox25.Text = "100"
        ' 
        ' Label52
        ' 
        Label52.Location = New Point(16, 314)
        Label52.Name = "Label52"
        Label52.Size = New Size(294, 32)
        Label52.TabIndex = 33
        Label52.Text = "Volume Netflix / Prime"
        ' 
        ' TrackBar10
        ' 
        TrackBar10.AutoSize = False
        TrackBar10.LargeChange = 1
        TrackBar10.Location = New Point(379, 365)
        TrackBar10.Margin = New Padding(3, 4, 3, 4)
        TrackBar10.Maximum = 100
        TrackBar10.Name = "TrackBar10"
        TrackBar10.Size = New Size(246, 36)
        TrackBar10.TabIndex = 32
        TrackBar10.TickFrequency = 10
        ' 
        ' TextBox17
        ' 
        TextBox17.Enabled = False
        TextBox17.Location = New Point(320, 365)
        TextBox17.Margin = New Padding(3, 4, 3, 4)
        TextBox17.Name = "TextBox17"
        TextBox17.Size = New Size(50, 33)
        TextBox17.TabIndex = 31
        TextBox17.Text = "100"
        ' 
        ' Label41
        ' 
        Label41.Location = New Point(16, 368)
        Label41.Name = "Label41"
        Label41.Size = New Size(294, 32)
        Label41.TabIndex = 30
        Label41.Text = "Valeur du volume boost"
        ' 
        ' GroupBox9
        ' 
        GroupBox9.Controls.Add(RadioButton6)
        GroupBox9.Controls.Add(RadioButton3)
        GroupBox9.Controls.Add(LabelAlternanceMin)
        GroupBox9.Controls.Add(NumericAlternance)
        GroupBox9.Controls.Add(LabelAlternance)
        GroupBox9.Controls.Add(RadioButton4)
        GroupBox9.Enabled = False
        GroupBox9.Location = New Point(364, 34)
        GroupBox9.Margin = New Padding(3, 4, 3, 4)
        GroupBox9.Name = "GroupBox9"
        GroupBox9.Padding = New Padding(3, 4, 3, 4)
        GroupBox9.Size = New Size(300, 178)
        GroupBox9.TabIndex = 29
        GroupBox9.TabStop = False
        ' 
        ' RadioButton6
        ' 
        RadioButton6.AutoSize = True
        RadioButton6.Location = New Point(18, 96)
        RadioButton6.Margin = New Padding(3, 4, 3, 4)
        RadioButton6.Name = "RadioButton6"
        RadioButton6.Size = New Size(96, 29)
        RadioButton6.TabIndex = 2
        RadioButton6.Text = "Deezer"
        RadioButton6.UseVisualStyleBackColor = True
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Checked = True
        RadioButton3.Location = New Point(18, 18)
        RadioButton3.Margin = New Padding(3, 4, 3, 4)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(156, 29)
        RadioButton3.TabIndex = 1
        RadioButton3.TabStop = True
        RadioButton3.Text = "Radio Internet"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' RadioButton4
        ' 
        RadioButton4.AutoSize = True
        RadioButton4.Location = New Point(18, 59)
        RadioButton4.Margin = New Padding(3, 4, 3, 4)
        RadioButton4.Name = "RadioButton4"
        RadioButton4.Size = New Size(144, 29)
        RadioButton4.TabIndex = 0
        RadioButton4.Text = "Fichiers MP3"
        '
        ' LabelAlternance
        '
        LabelAlternance.AutoSize = True
        LabelAlternance.Location = New Point(18, 140)
        LabelAlternance.Name = "LabelAlternance"
        LabelAlternance.Size = New Size(150, 25)
        LabelAlternance.TabIndex = 3
        LabelAlternance.Text = "Alterner toutes les"
        '
        ' NumericAlternance
        '
        NumericAlternance.Location = New Point(176, 137)
        NumericAlternance.Maximum = New Decimal(New Integer() {240, 0, 0, 0})
        NumericAlternance.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NumericAlternance.Name = "NumericAlternance"
        NumericAlternance.Size = New Size(64, 31)
        NumericAlternance.TabIndex = 4
        NumericAlternance.Value = New Decimal(New Integer() {15, 0, 0, 0})
        '
        ' LabelAlternanceMin
        '
        LabelAlternanceMin.AutoSize = True
        LabelAlternanceMin.Location = New Point(246, 140)
        LabelAlternanceMin.Name = "LabelAlternanceMin"
        LabelAlternanceMin.Size = New Size(42, 25)
        LabelAlternanceMin.TabIndex = 5
        LabelAlternanceMin.Text = "min"
        RadioButton4.UseVisualStyleBackColor = True
        ' 
        ' GroupBoxDeezer
        ' 
        GroupBoxDeezer.Controls.Add(CheckBoxDeezerInterne)
        GroupBoxDeezer.Controls.Add(LabelDeezerLogin)
        GroupBoxDeezer.Controls.Add(TextBoxDeezerLogin)
        GroupBoxDeezer.Controls.Add(LabelDeezerMotDePasse)
        GroupBoxDeezer.Controls.Add(TextBoxDeezerMotDePasse)
        GroupBoxDeezer.Controls.Add(ButtonDeezerOuvrir)
        GroupBoxDeezer.Controls.Add(LabelDeezerAide)
        GroupBoxDeezer.Controls.Add(LabelDeezerPlaylist)
        GroupBoxDeezer.Controls.Add(TextBoxDeezerPlaylist)
        GroupBoxDeezer.Controls.Add(CheckBoxDeezerPlaylistOK)
        GroupBoxDeezer.Location = New Point(700, 10)
        GroupBoxDeezer.Margin = New Padding(3, 4, 3, 4)
        GroupBoxDeezer.Name = "GroupBoxDeezer"
        GroupBoxDeezer.Padding = New Padding(3, 4, 3, 4)
        GroupBoxDeezer.Size = New Size(660, 395)
        GroupBoxDeezer.TabIndex = 117
        GroupBoxDeezer.TabStop = False
        GroupBoxDeezer.Text = "Deezer"
        ' 
        ' CheckBoxDeezerInterne
        ' 
        CheckBoxDeezerInterne.AutoSize = True
        CheckBoxDeezerInterne.Location = New Point(18, 40)
        CheckBoxDeezerInterne.Margin = New Padding(3, 4, 3, 4)
        CheckBoxDeezerInterne.Name = "CheckBoxDeezerInterne"
        CheckBoxDeezerInterne.Size = New Size(449, 29)
        CheckBoxDeezerInterne.TabIndex = 0
        CheckBoxDeezerInterne.Text = "Deezer intégré à Slide (sans l'application Deezer)"
        CheckBoxDeezerInterne.UseVisualStyleBackColor = True
        ' 
        ' LabelDeezerLogin
        ' 
        LabelDeezerLogin.AutoSize = True
        LabelDeezerLogin.Location = New Point(18, 95)
        LabelDeezerLogin.Name = "LabelDeezerLogin"
        LabelDeezerLogin.Size = New Size(178, 25)
        LabelDeezerLogin.TabIndex = 1
        LabelDeezerLogin.Text = "Identifiant (e-mail) :"
        ' 
        ' TextBoxDeezerLogin
        ' 
        TextBoxDeezerLogin.Location = New Point(242, 90)
        TextBoxDeezerLogin.Margin = New Padding(3, 4, 3, 4)
        TextBoxDeezerLogin.Name = "TextBoxDeezerLogin"
        TextBoxDeezerLogin.Size = New Size(396, 33)
        TextBoxDeezerLogin.TabIndex = 2
        ' 
        ' LabelDeezerMotDePasse
        ' 
        LabelDeezerMotDePasse.AutoSize = True
        LabelDeezerMotDePasse.Location = New Point(18, 142)
        LabelDeezerMotDePasse.Name = "LabelDeezerMotDePasse"
        LabelDeezerMotDePasse.Size = New Size(133, 25)
        LabelDeezerMotDePasse.TabIndex = 3
        LabelDeezerMotDePasse.Text = "Mot de passe :"
        ' 
        ' TextBoxDeezerMotDePasse
        ' 
        TextBoxDeezerMotDePasse.Location = New Point(242, 138)
        TextBoxDeezerMotDePasse.Margin = New Padding(3, 4, 3, 4)
        TextBoxDeezerMotDePasse.Name = "TextBoxDeezerMotDePasse"
        TextBoxDeezerMotDePasse.Size = New Size(396, 33)
        TextBoxDeezerMotDePasse.TabIndex = 4
        TextBoxDeezerMotDePasse.UseSystemPasswordChar = True
        ' 
        ' ButtonDeezerOuvrir
        ' 
        ButtonDeezerOuvrir.Location = New Point(18, 330)
        ButtonDeezerOuvrir.Margin = New Padding(3, 4, 3, 4)
        ButtonDeezerOuvrir.Name = "ButtonDeezerOuvrir"
        ButtonDeezerOuvrir.Size = New Size(209, 40)
        ButtonDeezerOuvrir.TabIndex = 5
        ButtonDeezerOuvrir.Text = "Ouvrir Deezer..."
        ButtonDeezerOuvrir.UseVisualStyleBackColor = True
        ' 
        ' LabelDeezerAide
        ' 
        LabelDeezerAide.Location = New Point(242, 325)
        LabelDeezerAide.Name = "LabelDeezerAide"
        LabelDeezerAide.Size = New Size(407, 55)
        LabelDeezerAide.TabIndex = 6
        LabelDeezerAide.Text = "Choisir la musique, ou finir la connexion si Deezer demande une vérification."
        ' 
        ' LabelVolumeDeezer
        ' 
        LabelVolumeDeezer.AutoSize = True
        LabelVolumeDeezer.Location = New Point(16, 92)
        LabelVolumeDeezer.Name = "LabelVolumeDeezer"
        LabelVolumeDeezer.Size = New Size(149, 25)
        LabelVolumeDeezer.TabIndex = 7
        LabelVolumeDeezer.Text = "Volume Deezer"
        ' 
        ' TextBoxVolumeDeezer
        ' 
        TextBoxVolumeDeezer.Enabled = False
        TextBoxVolumeDeezer.Location = New Point(320, 89)
        TextBoxVolumeDeezer.Margin = New Padding(3, 4, 3, 4)
        TextBoxVolumeDeezer.Name = "TextBoxVolumeDeezer"
        TextBoxVolumeDeezer.Size = New Size(50, 33)
        TextBoxVolumeDeezer.TabIndex = 8
        TextBoxVolumeDeezer.Text = "50"
        ' 
        ' TrackBarVolumeDeezer
        ' 
        TrackBarVolumeDeezer.AutoSize = False
        TrackBarVolumeDeezer.LargeChange = 1
        TrackBarVolumeDeezer.Location = New Point(379, 89)
        TrackBarVolumeDeezer.Margin = New Padding(3, 4, 3, 4)
        TrackBarVolumeDeezer.Maximum = 100
        TrackBarVolumeDeezer.Name = "TrackBarVolumeDeezer"
        TrackBarVolumeDeezer.Size = New Size(246, 36)
        TrackBarVolumeDeezer.TabIndex = 9
        TrackBarVolumeDeezer.TickFrequency = 10
        TrackBarVolumeDeezer.Value = 50
        ' 
        ' LabelDeezerPlaylist
        ' 
        LabelDeezerPlaylist.AutoSize = True
        LabelDeezerPlaylist.Location = New Point(18, 238)
        LabelDeezerPlaylist.Name = "LabelDeezerPlaylist"
        LabelDeezerPlaylist.Size = New Size(161, 25)
        LabelDeezerPlaylist.TabIndex = 10
        LabelDeezerPlaylist.Text = "Playlist (adresse) :"
        ' 
        ' TextBoxDeezerPlaylist
        ' 
        TextBoxDeezerPlaylist.Location = New Point(242, 232)
        TextBoxDeezerPlaylist.Margin = New Padding(3, 4, 3, 4)
        TextBoxDeezerPlaylist.Name = "TextBoxDeezerPlaylist"
        TextBoxDeezerPlaylist.PlaceholderText = "adresse d'une playlist, ou : flow, favoris   (vide : la file de Deezer)"
        TextBoxDeezerPlaylist.Size = New Size(396, 33)
        TextBoxDeezerPlaylist.TabIndex = 11
        ' 
        ' CheckBoxDeezerPlaylistOK
        ' 
        CheckBoxDeezerPlaylistOK.AutoSize = True
        CheckBoxDeezerPlaylistOK.Checked = True
        CheckBoxDeezerPlaylistOK.CheckState = CheckState.Checked
        CheckBoxDeezerPlaylistOK.Location = New Point(242, 278)
        CheckBoxDeezerPlaylistOK.Margin = New Padding(3, 4, 3, 4)
        CheckBoxDeezerPlaylistOK.Name = "CheckBoxDeezerPlaylistOK"
        CheckBoxDeezerPlaylistOK.Size = New Size(310, 29)
        CheckBoxDeezerPlaylistOK.TabIndex = 12
        CheckBoxDeezerPlaylistOK.Text = "La lancer quand je clique sur OK"
        CheckBoxDeezerPlaylistOK.UseVisualStyleBackColor = True
        ' 
        ' GroupBoxPochette
        ' 
        GroupBoxPochette.Controls.Add(CheckBoxDeezerCarte)
        GroupBoxPochette.Controls.Add(CheckBoxDeezerIconeSource)
        GroupBoxPochette.Controls.Add(LabelDeezerIconeTaille)
        GroupBoxPochette.Controls.Add(TrackBarDeezerIcone)
        GroupBoxPochette.Controls.Add(LabelValeurDeezerIcone)
        GroupBoxPochette.Controls.Add(LabelDeezerCartePlace)
        GroupBoxPochette.Controls.Add(ComboBoxDeezerCarteCoin)
        GroupBoxPochette.Controls.Add(LabelDeezerCarteTaille)
        GroupBoxPochette.Controls.Add(LabelValeurDeezerCarte)
        GroupBoxPochette.Controls.Add(TrackBarDeezerCarte)
        GroupBoxPochette.Controls.Add(LabelDeezerCarteDuree)
        GroupBoxPochette.Controls.Add(RadioDeezerCarteToujours)
        GroupBoxPochette.Controls.Add(RadioDeezerCarteDuree)
        GroupBoxPochette.Controls.Add(NumericDeezerCarteSecondes)
        GroupBoxPochette.Controls.Add(LabelDeezerCarteSecondes)
        GroupBoxPochette.Location = New Point(700, 415)
        GroupBoxPochette.Margin = New Padding(3, 4, 3, 4)
        GroupBoxPochette.Name = "GroupBoxPochette"
        GroupBoxPochette.Padding = New Padding(3, 4, 3, 4)
        GroupBoxPochette.Size = New Size(660, 325)
        GroupBoxPochette.TabIndex = 118
        GroupBoxPochette.TabStop = False
        GroupBoxPochette.Text = "Pochette et titre de la musique (Deezer, MP3, radio)"
        ' 
        ' CheckBoxDeezerCarte
        ' 
        CheckBoxDeezerCarte.AutoSize = True
        CheckBoxDeezerCarte.Checked = True
        CheckBoxDeezerCarte.CheckState = CheckState.Checked
        CheckBoxDeezerCarte.Location = New Point(18, 40)
        CheckBoxDeezerCarte.Margin = New Padding(3, 4, 3, 4)
        CheckBoxDeezerCarte.Name = "CheckBoxDeezerCarte"
        CheckBoxDeezerCarte.Size = New Size(510, 29)
        CheckBoxDeezerCarte.TabIndex = 13
        CheckBoxDeezerCarte.Text = "Afficher la pochette et le titre sur l'image, comme un PIP"
        CheckBoxDeezerCarte.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxDeezerIconeSource
        ' 
        CheckBoxDeezerIconeSource.AutoSize = True
        CheckBoxDeezerIconeSource.Location = New Point(18, 236)
        CheckBoxDeezerIconeSource.Margin = New Padding(3, 4, 3, 4)
        CheckBoxDeezerIconeSource.Name = "CheckBoxDeezerIconeSource"
        CheckBoxDeezerIconeSource.Size = New Size(600, 29)
        CheckBoxDeezerIconeSource.TabIndex = 20
        CheckBoxDeezerIconeSource.Text = "Afficher l'icône de la source quand la pochette n'est pas affichée"
        CheckBoxDeezerIconeSource.UseVisualStyleBackColor = True
        '
        ' LabelDeezerIconeTaille
        '
        LabelDeezerIconeTaille.AutoSize = True
        LabelDeezerIconeTaille.Location = New Point(18, 278)
        LabelDeezerIconeTaille.Name = "LabelDeezerIconeTaille"
        LabelDeezerIconeTaille.Size = New Size(150, 25)
        LabelDeezerIconeTaille.TabIndex = 21
        LabelDeezerIconeTaille.Text = "Taille de l'icône"
        '
        ' LabelValeurDeezerIcone
        '
        LabelValeurDeezerIcone.Location = New Point(242, 278)
        LabelValeurDeezerIcone.Name = "LabelValeurDeezerIcone"
        LabelValeurDeezerIcone.Size = New Size(64, 28)
        LabelValeurDeezerIcone.TabIndex = 22
        LabelValeurDeezerIcone.Text = "100 %"
        '
        ' TrackBarDeezerIcone
        '
        TrackBarDeezerIcone.AutoSize = False
        TrackBarDeezerIcone.LargeChange = 10
        TrackBarDeezerIcone.Location = New Point(308, 272)
        TrackBarDeezerIcone.Margin = New Padding(3, 4, 3, 4)
        TrackBarDeezerIcone.Maximum = 200
        TrackBarDeezerIcone.Minimum = 10
        TrackBarDeezerIcone.Name = "TrackBarDeezerIcone"
        TrackBarDeezerIcone.Size = New Size(330, 36)
        TrackBarDeezerIcone.SmallChange = 5
        TrackBarDeezerIcone.TabIndex = 23
        TrackBarDeezerIcone.TickStyle = TickStyle.None
        TrackBarDeezerIcone.Value = 100
        '
        ' LabelDeezerCartePlace
        ' 
        LabelDeezerCartePlace.AutoSize = True
        LabelDeezerCartePlace.Location = New Point(18, 90)
        LabelDeezerCartePlace.Name = "LabelDeezerCartePlace"
        LabelDeezerCartePlace.Size = New Size(66, 25)
        LabelDeezerCartePlace.TabIndex = 14
        LabelDeezerCartePlace.Text = "Place :"
        ' 
        ' ComboBoxDeezerCarteCoin
        ' 
        ComboBoxDeezerCarteCoin.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxDeezerCarteCoin.FormattingEnabled = True
        ComboBoxDeezerCarteCoin.Items.AddRange(New Object() {"En bas à gauche", "En bas à droite", "En haut à gauche", "En haut à droite"})
        ComboBoxDeezerCarteCoin.Location = New Point(242, 85)
        ComboBoxDeezerCarteCoin.Margin = New Padding(3, 4, 3, 4)
        ComboBoxDeezerCarteCoin.Name = "ComboBoxDeezerCarteCoin"
        ComboBoxDeezerCarteCoin.Size = New Size(220, 33)
        ComboBoxDeezerCarteCoin.TabIndex = 15
        ' 
        ' LabelDeezerCarteTaille
        ' 
        LabelDeezerCarteTaille.AutoSize = True
        LabelDeezerCarteTaille.Location = New Point(18, 138)
        LabelDeezerCarteTaille.Name = "LabelDeezerCarteTaille"
        LabelDeezerCarteTaille.Size = New Size(64, 25)
        LabelDeezerCarteTaille.TabIndex = 16
        LabelDeezerCarteTaille.Text = "Taille :"
        ' 
        ' LabelValeurDeezerCarte
        ' 
        LabelValeurDeezerCarte.Location = New Point(242, 138)
        LabelValeurDeezerCarte.Name = "LabelValeurDeezerCarte"
        LabelValeurDeezerCarte.Size = New Size(64, 28)
        LabelValeurDeezerCarte.TabIndex = 17
        LabelValeurDeezerCarte.Text = "100 %"
        ' 
        ' TrackBarDeezerCarte
        ' 
        TrackBarDeezerCarte.AutoSize = False
        TrackBarDeezerCarte.LargeChange = 25
        TrackBarDeezerCarte.Location = New Point(308, 132)
        TrackBarDeezerCarte.Margin = New Padding(3, 4, 3, 4)
        TrackBarDeezerCarte.Maximum = 500
        TrackBarDeezerCarte.Minimum = 50
        TrackBarDeezerCarte.Name = "TrackBarDeezerCarte"
        TrackBarDeezerCarte.Size = New Size(330, 36)
        TrackBarDeezerCarte.SmallChange = 5
        TrackBarDeezerCarte.TabIndex = 18
        TrackBarDeezerCarte.TickStyle = TickStyle.None
        TrackBarDeezerCarte.Value = 100
        ' 
        ' LabelDeezerCarteDuree
        ' 
        LabelDeezerCarteDuree.AutoSize = True
        LabelDeezerCarteDuree.Location = New Point(18, 188)
        LabelDeezerCarteDuree.Name = "LabelDeezerCarteDuree"
        LabelDeezerCarteDuree.Size = New Size(101, 25)
        LabelDeezerCarteDuree.TabIndex = 19
        LabelDeezerCarteDuree.Text = "Affichage :"
        ' 
        ' RadioDeezerCarteToujours
        ' 
        RadioDeezerCarteToujours.AutoSize = True
        RadioDeezerCarteToujours.Checked = True
        RadioDeezerCarteToujours.Location = New Point(242, 185)
        RadioDeezerCarteToujours.Margin = New Padding(3, 4, 3, 4)
        RadioDeezerCarteToujours.Name = "RadioDeezerCarteToujours"
        RadioDeezerCarteToujours.Size = New Size(109, 29)
        RadioDeezerCarteToujours.TabIndex = 20
        RadioDeezerCarteToujours.TabStop = True
        RadioDeezerCarteToujours.Text = "Toujours"
        RadioDeezerCarteToujours.UseVisualStyleBackColor = True
        ' 
        ' RadioDeezerCarteDuree
        ' 
        RadioDeezerCarteDuree.AutoSize = True
        RadioDeezerCarteDuree.Location = New Point(359, 185)
        RadioDeezerCarteDuree.Margin = New Padding(3, 4, 3, 4)
        RadioDeezerCarteDuree.Name = "RadioDeezerCarteDuree"
        RadioDeezerCarteDuree.Size = New Size(106, 29)
        RadioDeezerCarteDuree.TabIndex = 21
        RadioDeezerCarteDuree.Text = "Pendant"
        RadioDeezerCarteDuree.UseVisualStyleBackColor = True
        ' 
        ' NumericDeezerCarteSecondes
        ' 
        NumericDeezerCarteSecondes.Location = New Point(462, 182)
        NumericDeezerCarteSecondes.Margin = New Padding(3, 4, 3, 4)
        NumericDeezerCarteSecondes.Maximum = New Decimal(New Integer() {600, 0, 0, 0})
        NumericDeezerCarteSecondes.Minimum = New Decimal(New Integer() {3, 0, 0, 0})
        NumericDeezerCarteSecondes.Name = "NumericDeezerCarteSecondes"
        NumericDeezerCarteSecondes.Size = New Size(77, 33)
        NumericDeezerCarteSecondes.TabIndex = 22
        NumericDeezerCarteSecondes.Value = New Decimal(New Integer() {15, 0, 0, 0})
        ' 
        ' LabelDeezerCarteSecondes
        ' 
        LabelDeezerCarteSecondes.AutoSize = True
        LabelDeezerCarteSecondes.Location = New Point(546, 188)
        LabelDeezerCarteSecondes.Name = "LabelDeezerCarteSecondes"
        LabelDeezerCarteSecondes.Size = New Size(90, 25)
        LabelDeezerCarteSecondes.TabIndex = 23
        LabelDeezerCarteSecondes.Text = "secondes"
        ' 
        ' TrackBar9
        ' 
        TrackBar9.AutoSize = False
        TrackBar9.LargeChange = 1
        TrackBar9.Location = New Point(379, 255)
        TrackBar9.Margin = New Padding(3, 4, 3, 4)
        TrackBar9.Maximum = 100
        TrackBar9.Name = "TrackBar9"
        TrackBar9.Size = New Size(246, 36)
        TrackBar9.TabIndex = 28
        TrackBar9.TickFrequency = 10
        ' 
        ' TextBox14
        ' 
        TextBox14.Enabled = False
        TextBox14.Location = New Point(320, 255)
        TextBox14.Margin = New Padding(3, 4, 3, 4)
        TextBox14.Name = "TextBox14"
        TextBox14.Size = New Size(50, 33)
        TextBox14.TabIndex = 27
        TextBox14.Text = "100"
        ' 
        ' Label29
        ' 
        Label29.Location = New Point(16, 257)
        Label29.Name = "Label29"
        Label29.Size = New Size(294, 32)
        Label29.TabIndex = 26
        Label29.Text = "Volume Dreambox par défaut"
        ' 
        ' TrackBar7
        ' 
        TrackBar7.AutoSize = False
        TrackBar7.LargeChange = 1
        TrackBar7.Location = New Point(379, 199)
        TrackBar7.Margin = New Padding(3, 4, 3, 4)
        TrackBar7.Maximum = 100
        TrackBar7.Name = "TrackBar7"
        TrackBar7.Size = New Size(246, 36)
        TrackBar7.TabIndex = 25
        TrackBar7.TickFrequency = 10
        ' 
        ' TextBox11
        ' 
        TextBox11.Enabled = False
        TextBox11.Location = New Point(320, 199)
        TextBox11.Margin = New Padding(3, 4, 3, 4)
        TextBox11.Name = "TextBox11"
        TextBox11.Size = New Size(50, 33)
        TextBox11.TabIndex = 24
        TextBox11.Text = "100"
        ' 
        ' Label20
        ' 
        Label20.Location = New Point(16, 203)
        Label20.Name = "Label20"
        Label20.Size = New Size(294, 32)
        Label20.TabIndex = 23
        Label20.Text = "Volume TV par défaut"
        ' 
        ' TrackBar3
        ' 
        TrackBar3.AutoSize = False
        TrackBar3.LargeChange = 1
        TrackBar3.Location = New Point(379, 144)
        TrackBar3.Margin = New Padding(3, 4, 3, 4)
        TrackBar3.Maximum = 100
        TrackBar3.Name = "TrackBar3"
        TrackBar3.Size = New Size(246, 36)
        TrackBar3.TabIndex = 22
        TrackBar3.TickFrequency = 10
        ' 
        ' TrackBar2
        ' 
        TrackBar2.AutoSize = False
        TrackBar2.LargeChange = 1
        TrackBar2.Location = New Point(379, 34)
        TrackBar2.Margin = New Padding(3, 4, 3, 4)
        TrackBar2.Maximum = 100
        TrackBar2.Name = "TrackBar2"
        TrackBar2.Size = New Size(246, 36)
        TrackBar2.TabIndex = 21
        TrackBar2.TickFrequency = 10
        ' 
        ' TrackBar1
        ' 
        TrackBar1.AutoSize = False
        TrackBar1.LargeChange = 1
        TrackBar1.Location = New Point(379, 420)
        TrackBar1.Margin = New Padding(3, 4, 3, 4)
        TrackBar1.Maximum = 100
        TrackBar1.Name = "TrackBar1"
        TrackBar1.Size = New Size(246, 36)
        TrackBar1.TabIndex = 20
        TrackBar1.TickFrequency = 10
        ' 
        ' TextBox9
        ' 
        TextBox9.Enabled = False
        TextBox9.Location = New Point(320, 144)
        TextBox9.Margin = New Padding(3, 4, 3, 4)
        TextBox9.Name = "TextBox9"
        TextBox9.Size = New Size(50, 33)
        TextBox9.TabIndex = 18
        TextBox9.Text = "100"
        ' 
        ' Label16
        ' 
        Label16.Location = New Point(16, 147)
        Label16.Name = "Label16"
        Label16.Size = New Size(294, 32)
        Label16.TabIndex = 17
        Label16.Text = "Volume des vidéos"
        ' 
        ' TextBox8
        ' 
        TextBox8.Enabled = False
        TextBox8.Location = New Point(320, 34)
        TextBox8.Margin = New Padding(3, 4, 3, 4)
        TextBox8.Name = "TextBox8"
        TextBox8.Size = New Size(50, 33)
        TextBox8.TabIndex = 16
        TextBox8.Text = "100"
        ' 
        ' Label15
        ' 
        Label15.Location = New Point(16, 38)
        Label15.Name = "Label15"
        Label15.Size = New Size(294, 32)
        Label15.TabIndex = 15
        Label15.Text = "Volume de la musique"
        ' 
        ' TextBox7
        ' 
        TextBox7.Enabled = False
        TextBox7.Location = New Point(320, 420)
        TextBox7.Margin = New Padding(3, 4, 3, 4)
        TextBox7.Name = "TextBox7"
        TextBox7.Size = New Size(50, 33)
        TextBox7.TabIndex = 14
        TextBox7.Text = "100"
        ' 
        ' Label14
        ' 
        Label14.Location = New Point(16, 424)
        Label14.Name = "Label14"
        Label14.Size = New Size(294, 32)
        Label14.TabIndex = 13
        Label14.Text = "Volume général"
        ' 
        ' CheckBox5
        ' 
        CheckBox5.AutoSize = True
        CheckBox5.Location = New Point(320, 108)
        CheckBox5.Margin = New Padding(3, 4, 3, 4)
        CheckBox5.Name = "CheckBox5"
        CheckBox5.Size = New Size(22, 21)
        CheckBox5.TabIndex = 12
        CheckBox5.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.Location = New Point(16, 104)
        Label7.Name = "Label7"
        Label7.Size = New Size(294, 32)
        Label7.TabIndex = 11
        Label7.Text = "Musique"
        ' 
        ' CheckBox4
        ' 
        CheckBox4.AutoSize = True
        CheckBox4.Location = New Point(320, 49)
        CheckBox4.Margin = New Padding(3, 4, 3, 4)
        CheckBox4.Name = "CheckBox4"
        CheckBox4.Size = New Size(22, 21)
        CheckBox4.TabIndex = 10
        CheckBox4.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.Location = New Point(16, 46)
        Label6.Name = "Label6"
        Label6.Size = New Size(294, 32)
        Label6.TabIndex = 9
        Label6.Text = "Vidéo avec le son"
        ' 
        ' TabPageTuya
        '
        TabPageTuya.Controls.Add(ControlTuya1)
        TabPageTuya.Location = New Point(4, 34)
        TabPageTuya.Margin = New Padding(3, 4, 3, 4)
        TabPageTuya.Name = "TabPageTuya"
        TabPageTuya.Padding = New Padding(3, 4, 3, 4)
        TabPageTuya.Size = New Size(1570, 970)
        TabPageTuya.TabIndex = 7
        TabPageTuya.Text = "Tuya"
        TabPageTuya.UseVisualStyleBackColor = True
        '
        ' TabPageBlink
        ' 
        TabPageBlink.Controls.Add(GroupBoxCameraIp)
        TabPageBlink.Controls.Add(GroupBoxBlink)
        TabPageBlink.Location = New Point(4, 34)
        TabPageBlink.Margin = New Padding(3, 4, 3, 4)
        TabPageBlink.Name = "TabPageBlink"
        TabPageBlink.Padding = New Padding(3, 4, 3, 4)
        TabPageBlink.Size = New Size(1570, 970)
        TabPageBlink.TabIndex = 6
        TabPageBlink.Text = "Camera"
        TabPageBlink.UseVisualStyleBackColor = True
        ' TabPage6
        ' 
        TabPage6.Controls.Add(GroupBoxMeteo)
        TabPage6.Controls.Add(GroupBox12)
        TabPage6.Controls.Add(GroupBox11)
        TabPage6.Controls.Add(GroupBox10)
        TabPage6.Controls.Add(GroupBox8)
        TabPage6.Controls.Add(GroupBox7)
        TabPage6.Controls.Add(GroupBox6)
        TabPage6.Controls.Add(GroupBox5)
        TabPage6.Controls.Add(GroupBox3)
        TabPage6.Controls.Add(GroupBox2)
        TabPage6.Location = New Point(4, 34)
        TabPage6.Margin = New Padding(3, 4, 3, 4)
        TabPage6.Name = "TabPage6"
        TabPage6.Padding = New Padding(3, 4, 3, 4)
        TabPage6.Size = New Size(1570, 970)
        TabPage6.TabIndex = 5
        TabPage6.Text = "Divers"
        TabPage6.UseVisualStyleBackColor = True
        '
        ' GroupBoxMeteo
        '
        GroupBoxMeteo.Controls.Add(CheckBoxMeteoActif)
        GroupBoxMeteo.Controls.Add(CheckBoxMeteoChabbat)
        GroupBoxMeteo.Controls.Add(LabelMeteoVille)
        GroupBoxMeteo.Controls.Add(ListeMeteoVilles)
        GroupBoxMeteo.Controls.Add(LabelMeteoDisposition)
        GroupBoxMeteo.Controls.Add(ComboBoxMeteoDisposition)
        GroupBoxMeteo.Controls.Add(LabelMeteoPas)
        GroupBoxMeteo.Controls.Add(ComboBoxMeteoPas)
        GroupBoxMeteo.Controls.Add(CheckBoxMeteoHeures)
        GroupBoxMeteo.Controls.Add(NumericMeteoNombre)
        GroupBoxMeteo.Controls.Add(CheckBoxMeteoJours)
        GroupBoxMeteo.Controls.Add(NumericMeteoJours)
        GroupBoxMeteo.Controls.Add(LabelMeteoRotation)
        GroupBoxMeteo.Controls.Add(NumericMeteoRotation)
        GroupBoxMeteo.Controls.Add(LabelMeteoTaille)
        GroupBoxMeteo.Controls.Add(TrackBarMeteoTaille)
        GroupBoxMeteo.Controls.Add(LabelMeteoTailleValeur)
        GroupBoxMeteo.Controls.Add(LabelMeteoTransparence)
        GroupBoxMeteo.Controls.Add(TrackBarMeteoTransparence)
        GroupBoxMeteo.Controls.Add(LabelMeteoTransparenceValeur)
        GroupBoxMeteo.Controls.Add(CheckBoxMeteoTemporaire)
        GroupBoxMeteo.Controls.Add(CheckBoxMeteoActuel)
        GroupBoxMeteo.Controls.Add(CheckBoxMeteoMaintenant)
        GroupBoxMeteo.Controls.Add(NumericMeteoTemporaire)
        GroupBoxMeteo.Controls.Add(LabelMeteoTemporaire)
        GroupBoxMeteo.Controls.Add(ButtonMeteoPosition)
        GroupBoxMeteo.Location = New Point(18, 702)
        GroupBoxMeteo.Name = "GroupBoxMeteo"
        GroupBoxMeteo.Size = New Size(704, 440)
        GroupBoxMeteo.TabIndex = 20
        GroupBoxMeteo.TabStop = False
        GroupBoxMeteo.Text = "Météo du jour sur l'image"
        '
        ' CheckBoxMeteoActif
        '
        CheckBoxMeteoActif.AutoSize = True
        CheckBoxMeteoActif.Location = New Point(20, 28)
        CheckBoxMeteoActif.Name = "CheckBoxMeteoActif"
        CheckBoxMeteoActif.Size = New Size(330, 29)
        CheckBoxMeteoActif.TabIndex = 0
        CheckBoxMeteoActif.Text = "Afficher la météo"
        CheckBoxMeteoActif.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxMeteoActuel
        '
        CheckBoxMeteoActuel.AutoSize = True
        CheckBoxMeteoActuel.Checked = True
        CheckBoxMeteoActuel.CheckState = CheckState.Checked
        CheckBoxMeteoActuel.Location = New Point(215, 28)
        CheckBoxMeteoActuel.Name = "CheckBoxMeteoActuel"
        CheckBoxMeteoActuel.Size = New Size(180, 29)
        CheckBoxMeteoActuel.TabIndex = 24
        CheckBoxMeteoActuel.Text = "Grande icône"
        CheckBoxMeteoActuel.UseVisualStyleBackColor = True
        '
        ' CheckBoxMeteoMaintenant
        '
        CheckBoxMeteoMaintenant.AutoSize = True
        CheckBoxMeteoMaintenant.Checked = True
        CheckBoxMeteoMaintenant.CheckState = CheckState.Checked
        CheckBoxMeteoMaintenant.Location = New Point(20, 398)
        CheckBoxMeteoMaintenant.Name = "CheckBoxMeteoMaintenant"
        CheckBoxMeteoMaintenant.Size = New Size(220, 29)
        CheckBoxMeteoMaintenant.TabIndex = 25
        CheckBoxMeteoMaintenant.Text = "Case « Maint. »"
        CheckBoxMeteoMaintenant.UseVisualStyleBackColor = True
        '
        ' CheckBoxMeteoChabbat
        '
        CheckBoxMeteoChabbat.AutoSize = True
        CheckBoxMeteoChabbat.Location = New Point(400, 28)
        CheckBoxMeteoChabbat.Name = "CheckBoxMeteoChabbat"
        CheckBoxMeteoChabbat.Size = New Size(280, 29)
        CheckBoxMeteoChabbat.TabIndex = 15
        CheckBoxMeteoChabbat.Text = "Ville de Chabbat"
        CheckBoxMeteoChabbat.UseVisualStyleBackColor = True
        '
        ' LabelMeteoVille
        '
        LabelMeteoVille.AutoSize = True
        LabelMeteoVille.Location = New Point(20, 64)
        LabelMeteoVille.Name = "LabelMeteoVille"
        LabelMeteoVille.Size = New Size(76, 25)
        LabelMeteoVille.TabIndex = 1
        LabelMeteoVille.Text = "Villes :"
        '
        ' ListeMeteoVilles
        '
        ListeMeteoVilles.CheckOnClick = True
        ListeMeteoVilles.ColumnWidth = 180
        ListeMeteoVilles.Font = New Font("Segoe UI", 10.0F)
        ListeMeteoVilles.FormattingEnabled = True
        ListeMeteoVilles.IntegralHeight = False
        ListeMeteoVilles.Location = New Point(120, 58)
        ListeMeteoVilles.MultiColumn = True
        ListeMeteoVilles.Name = "ListeMeteoVilles"
        ListeMeteoVilles.Size = New Size(430, 160)
        ListeMeteoVilles.TabIndex = 2
        '
        ' LabelMeteoDisposition
        '
        LabelMeteoDisposition.AutoSize = True
        LabelMeteoDisposition.Location = New Point(20, 228)
        LabelMeteoDisposition.Name = "LabelMeteoDisposition"
        LabelMeteoDisposition.Size = New Size(110, 25)
        LabelMeteoDisposition.TabIndex = 3
        LabelMeteoDisposition.Text = "Disposition :"
        '
        ' ComboBoxMeteoDisposition
        '
        ComboBoxMeteoDisposition.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxMeteoDisposition.FormattingEnabled = True
        ComboBoxMeteoDisposition.Items.AddRange(New Object() {"Horizontale", "Verticale", "Rectangulaire"})
        ComboBoxMeteoDisposition.Location = New Point(150, 224)
        ComboBoxMeteoDisposition.Name = "ComboBoxMeteoDisposition"
        ComboBoxMeteoDisposition.Size = New Size(170, 33)
        ComboBoxMeteoDisposition.TabIndex = 4
        '
        ' LabelMeteoPas
        '
        LabelMeteoPas.AutoSize = True
        LabelMeteoPas.Location = New Point(350, 228)
        LabelMeteoPas.Name = "LabelMeteoPas"
        LabelMeteoPas.Size = New Size(200, 25)
        LabelMeteoPas.TabIndex = 5
        LabelMeteoPas.Text = "Une case toutes les :"
        '
        ' ComboBoxMeteoPas
        '
        ComboBoxMeteoPas.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxMeteoPas.FormattingEnabled = True
        ComboBoxMeteoPas.Items.AddRange(New Object() {"1 heure", "2 heures", "3 heures"})
        ComboBoxMeteoPas.Location = New Point(560, 224)
        ComboBoxMeteoPas.Name = "ComboBoxMeteoPas"
        ComboBoxMeteoPas.Size = New Size(124, 33)
        ComboBoxMeteoPas.TabIndex = 6
        '
        ' CheckBoxMeteoHeures
        '
        CheckBoxMeteoHeures.AutoSize = True
        CheckBoxMeteoHeures.Location = New Point(20, 264)
        CheckBoxMeteoHeures.Name = "CheckBoxMeteoHeures"
        CheckBoxMeteoHeures.Size = New Size(190, 29)
        CheckBoxMeteoHeures.TabIndex = 7
        CheckBoxMeteoHeures.Text = "Cases d'heures"
        CheckBoxMeteoHeures.UseVisualStyleBackColor = True
        CheckBoxMeteoHeures.Checked = True
        CheckBoxMeteoHeures.CheckState = CheckState.Checked
        '
        ' NumericMeteoNombre
        '
        NumericMeteoNombre.Location = New Point(230, 262)
        NumericMeteoNombre.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        NumericMeteoNombre.Minimum = New Decimal(New Integer() {3, 0, 0, 0})
        NumericMeteoNombre.Name = "NumericMeteoNombre"
        NumericMeteoNombre.Size = New Size(90, 31)
        NumericMeteoNombre.TabIndex = 8
        NumericMeteoNombre.Value = New Decimal(New Integer() {6, 0, 0, 0})
        ' 
        ' CheckBoxMeteoJours
        ' 
        CheckBoxMeteoJours.AutoSize = True
        CheckBoxMeteoJours.Location = New Point(350, 264)
        CheckBoxMeteoJours.Name = "CheckBoxMeteoJours"
        CheckBoxMeteoJours.Size = New Size(190, 29)
        CheckBoxMeteoJours.TabIndex = 16
        CheckBoxMeteoJours.Text = "Cases par jour"
        CheckBoxMeteoJours.UseVisualStyleBackColor = True
        CheckBoxMeteoJours.Checked = True
        CheckBoxMeteoJours.CheckState = CheckState.Checked
        ' 
        ' NumericMeteoJours
        ' 
        NumericMeteoJours.Location = New Point(600, 262)
        NumericMeteoJours.Maximum = New Decimal(New Integer() {7, 0, 0, 0})
        NumericMeteoJours.Name = "NumericMeteoJours"
        NumericMeteoJours.Size = New Size(84, 31)
        NumericMeteoJours.TabIndex = 17
        NumericMeteoJours.Value = New Decimal(New Integer() {3, 0, 0, 0})
        '
        ' LabelMeteoRotation
        '
        LabelMeteoRotation.AutoSize = True
        LabelMeteoRotation.Location = New Point(420, 302)
        LabelMeteoRotation.Name = "LabelMeteoRotation"
        LabelMeteoRotation.Size = New Size(220, 25)
        LabelMeteoRotation.TabIndex = 9
        LabelMeteoRotation.Text = "Changer de ville (s) :"
        '
        ' NumericMeteoRotation
        '
        NumericMeteoRotation.Location = New Point(615, 298)
        NumericMeteoRotation.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        NumericMeteoRotation.Minimum = New Decimal(New Integer() {3, 0, 0, 0})
        NumericMeteoRotation.Name = "NumericMeteoRotation"
        NumericMeteoRotation.Size = New Size(76, 31)
        NumericMeteoRotation.TabIndex = 10
        NumericMeteoRotation.Value = New Decimal(New Integer() {8, 0, 0, 0})
        '
        ' LabelMeteoTaille
        '
        LabelMeteoTaille.AutoSize = True
        LabelMeteoTaille.Location = New Point(20, 302)
        LabelMeteoTaille.Name = "LabelMeteoTaille"
        LabelMeteoTaille.Size = New Size(214, 25)
        LabelMeteoTaille.TabIndex = 11
        LabelMeteoTaille.Text = "Taille :"
        '
        ' TrackBarMeteoTaille
        '
        TrackBarMeteoTaille.AutoSize = False
        TrackBarMeteoTaille.LargeChange = 20
        TrackBarMeteoTaille.Location = New Point(100, 296)
        TrackBarMeteoTaille.Maximum = 200
        TrackBarMeteoTaille.Minimum = 15
        TrackBarMeteoTaille.Name = "TrackBarMeteoTaille"
        TrackBarMeteoTaille.Size = New Size(230, 28)
        TrackBarMeteoTaille.SmallChange = 5
        TrackBarMeteoTaille.TabIndex = 12
        TrackBarMeteoTaille.TickFrequency = 20
        TrackBarMeteoTaille.Value = 100
        '
        ' LabelMeteoTailleValeur
        '
        LabelMeteoTailleValeur.AutoSize = True
        LabelMeteoTailleValeur.Location = New Point(340, 302)
        LabelMeteoTailleValeur.Name = "LabelMeteoTailleValeur"
        LabelMeteoTailleValeur.Size = New Size(60, 25)
        LabelMeteoTailleValeur.TabIndex = 13
        LabelMeteoTailleValeur.Text = "100 %"
        '
        ' LabelMeteoTransparence
        '
        LabelMeteoTransparence.AutoSize = True
        LabelMeteoTransparence.Location = New Point(20, 330)
        LabelMeteoTransparence.Name = "LabelMeteoTransparence"
        LabelMeteoTransparence.Size = New Size(140, 25)
        LabelMeteoTransparence.TabIndex = 18
        LabelMeteoTransparence.Text = "Transparence :"
        '
        ' TrackBarMeteoTransparence
        '
        TrackBarMeteoTransparence.AutoSize = False
        TrackBarMeteoTransparence.LargeChange = 10
        TrackBarMeteoTransparence.Location = New Point(170, 324)
        TrackBarMeteoTransparence.Maximum = 99
        TrackBarMeteoTransparence.Name = "TrackBarMeteoTransparence"
        TrackBarMeteoTransparence.Size = New Size(230, 28)
        TrackBarMeteoTransparence.SmallChange = 5
        TrackBarMeteoTransparence.TabIndex = 19
        TrackBarMeteoTransparence.TickFrequency = 10
        '
        ' LabelMeteoTransparenceValeur
        '
        LabelMeteoTransparenceValeur.AutoSize = True
        LabelMeteoTransparenceValeur.Location = New Point(410, 330)
        LabelMeteoTransparenceValeur.Name = "LabelMeteoTransparenceValeur"
        LabelMeteoTransparenceValeur.Size = New Size(40, 25)
        LabelMeteoTransparenceValeur.TabIndex = 20
        LabelMeteoTransparenceValeur.Text = "0 %"
        '
        ' CheckBoxMeteoTemporaire
        '
        CheckBoxMeteoTemporaire.AutoSize = True
        CheckBoxMeteoTemporaire.Location = New Point(20, 360)
        CheckBoxMeteoTemporaire.Name = "CheckBoxMeteoTemporaire"
        CheckBoxMeteoTemporaire.Size = New Size(330, 29)
        CheckBoxMeteoTemporaire.TabIndex = 21
        CheckBoxMeteoTemporaire.Text = "Uniquement au changement photo/vidéo :"
        CheckBoxMeteoTemporaire.UseVisualStyleBackColor = True
        '
        ' NumericMeteoTemporaire
        '
        NumericMeteoTemporaire.Location = New Point(470, 358)
        NumericMeteoTemporaire.Maximum = New Decimal(New Integer() {600, 0, 0, 0})
        NumericMeteoTemporaire.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        NumericMeteoTemporaire.Name = "NumericMeteoTemporaire"
        NumericMeteoTemporaire.Size = New Size(90, 31)
        NumericMeteoTemporaire.TabIndex = 22
        NumericMeteoTemporaire.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        ' LabelMeteoTemporaire
        '
        LabelMeteoTemporaire.AutoSize = True
        LabelMeteoTemporaire.Location = New Point(570, 362)
        LabelMeteoTemporaire.Name = "LabelMeteoTemporaire"
        LabelMeteoTemporaire.Size = New Size(100, 25)
        LabelMeteoTemporaire.TabIndex = 23
        LabelMeteoTemporaire.Text = "secondes"
        '
        ' ButtonMeteoPosition
        '
        ButtonMeteoPosition.Location = New Point(565, 58)
        ButtonMeteoPosition.Name = "ButtonMeteoPosition"
        ButtonMeteoPosition.Size = New Size(125, 44)
        ButtonMeteoPosition.TabIndex = 24
        ButtonMeteoPosition.Text = "Ma position"
        ButtonMeteoPosition.UseVisualStyleBackColor = True
        '
        ' ButtonChabbatPosition
        '
        ButtonChabbatPosition.Location = New Point(90, 114)
        ButtonChabbatPosition.Name = "ButtonChabbatPosition"
        ButtonChabbatPosition.Size = New Size(180, 40)
        ButtonChabbatPosition.TabIndex = 45
        ButtonChabbatPosition.Text = "Ma position"
        ButtonChabbatPosition.UseVisualStyleBackColor = True
        '
        ' GroupBox12
        ' 
        GroupBox12.Controls.Add(CheckBox32)
        GroupBox12.Controls.Add(TextBox28)
        GroupBox12.Controls.Add(Label58)
        GroupBox12.Controls.Add(TextBox27)
        GroupBox12.Controls.Add(Label57)
        GroupBox12.Controls.Add(TextBox26)
        GroupBox12.Controls.Add(Label56)
        GroupBox12.Controls.Add(CheckBox31)
        GroupBox12.Location = New Point(741, 337)
        GroupBox12.Margin = New Padding(3, 4, 3, 4)
        GroupBox12.Name = "GroupBox12"
        GroupBox12.Padding = New Padding(3, 4, 3, 4)
        GroupBox12.Size = New Size(811, 130)
        GroupBox12.TabIndex = 47
        GroupBox12.TabStop = False
        GroupBox12.Text = "RDV (prioritaire sur tous les réglages)"
        ' 
        ' CheckBox32
        ' 
        CheckBox32.AutoSize = True
        CheckBox32.Location = New Point(18, 82)
        CheckBox32.Margin = New Padding(3, 4, 3, 4)
        CheckBox32.Name = "CheckBox32"
        CheckBox32.Size = New Size(121, 29)
        CheckBox32.TabIndex = 49
        CheckBox32.Text = "En boucle"
        CheckBox32.UseVisualStyleBackColor = True
        ' 
        ' TextBox28
        ' 
        TextBox28.Location = New Point(530, 74)
        TextBox28.Margin = New Padding(3, 2, 3, 2)
        TextBox28.Name = "TextBox28"
        TextBox28.Size = New Size(90, 33)
        TextBox28.TabIndex = 48
        ' 
        ' Label58
        ' 
        Label58.Location = New Point(370, 40)
        Label58.Name = "Label58"
        Label58.Size = New Size(85, 29)
        Label58.TabIndex = 47
        Label58.Text = "Date fin"
        ' 
        ' TextBox27
        ' 
        TextBox27.Location = New Point(370, 74)
        TextBox27.Margin = New Padding(3, 2, 3, 2)
        TextBox27.Name = "TextBox27"
        TextBox27.Size = New Size(150, 33)
        TextBox27.TabIndex = 46
        ' 
        ' Label57
        ' 
        Label57.Location = New Point(190, 40)
        Label57.Name = "Label57"
        Label57.Size = New Size(104, 29)
        Label57.TabIndex = 45
        Label57.Text = "Date début"
        ' 
        ' TextBox26
        ' 
        TextBox26.Location = New Point(190, 74)
        TextBox26.Margin = New Padding(3, 2, 3, 2)
        TextBox26.Name = "TextBox26"
        TextBox26.Size = New Size(150, 33)
        TextBox26.TabIndex = 44
        ' 
        ' Label56
        ' 
        Label56.Location = New Point(530, 40)
        Label56.Name = "Label56"
        Label56.Size = New Size(265, 29)
        Label56.TabIndex = 42
        Label56.Text = "Limiter la vidéo à x secondes"
        ' 
        ' CheckBox31
        ' 
        CheckBox31.AutoSize = True
        CheckBox31.Location = New Point(18, 40)
        CheckBox31.Margin = New Padding(3, 4, 3, 4)
        CheckBox31.Name = "CheckBox31"
        CheckBox31.Size = New Size(128, 29)
        CheckBox31.TabIndex = 43
        CheckBox31.Text = "Mode RDV"
        CheckBox31.UseVisualStyleBackColor = True
        ' 
        ' GroupBox11
        ' 
        GroupBox11.Controls.Add(CheckBox10)
        GroupBox11.Controls.Add(Label51)
        GroupBox11.Controls.Add(TextBox24)
        GroupBox11.Location = New Point(18, 624)
        GroupBox11.Margin = New Padding(3, 2, 3, 2)
        GroupBox11.Name = "GroupBox11"
        GroupBox11.Padding = New Padding(3, 2, 3, 2)
        GroupBox11.Size = New Size(704, 76)
        GroupBox11.TabIndex = 46
        GroupBox11.TabStop = False
        GroupBox11.Text = "Netflix"
        '
        ' GroupBoxBlink
        '
        GroupBoxBlink.Controls.Add(PanneauBlinkAuto1)
        GroupBoxBlink.Controls.Add(PanneauBlinkCompte1)
        GroupBoxBlink.Location = New Point(8, 4)
        GroupBoxBlink.Name = "GroupBoxBlink"
        GroupBoxBlink.Size = New Size(1554, 690)
        GroupBoxBlink.TabIndex = 0
        GroupBoxBlink.TabStop = False
        GroupBoxBlink.Text = "Blink"
        '
        ' GroupBoxCameraIp
        '
        GroupBoxCameraIp.Controls.Add(PanneauCameraIp1)
        GroupBoxCameraIp.Location = New Point(8, 704)
        GroupBoxCameraIp.Name = "GroupBoxCameraIp"
        GroupBoxCameraIp.Size = New Size(1554, 180)
        GroupBoxCameraIp.TabIndex = 1
        GroupBoxCameraIp.TabStop = False
        GroupBoxCameraIp.Text = "Caméra IP (enregistreur)"
        '
        ' PanneauCameraIp1
        '
        PanneauCameraIp1.Location = New Point(10, 26)
        PanneauCameraIp1.Name = "PanneauCameraIp1"
        PanneauCameraIp1.Size = New Size(1520, 140)
        PanneauCameraIp1.TabIndex = 0
        '
        ' PanneauBlinkCompte1
        '
        PanneauBlinkCompte1.Location = New Point(10, 28)
        PanneauBlinkCompte1.Name = "PanneauBlinkCompte1"
        PanneauBlinkCompte1.Size = New Size(790, 640)
        PanneauBlinkCompte1.TabIndex = 0
        '
        ' PanneauBlinkAuto1
        '
        PanneauBlinkAuto1.Location = New Point(830, 28)
        PanneauBlinkAuto1.Name = "PanneauBlinkAuto1"
        PanneauBlinkAuto1.Size = New Size(710, 640)
        PanneauBlinkAuto1.TabIndex = 1
        '
        ' CheckBox10
        '
        CheckBox10.AutoSize = True
        CheckBox10.Location = New Point(250, 34)
        CheckBox10.Margin = New Padding(3, 4, 3, 4)
        CheckBox10.Name = "CheckBox10"
        CheckBox10.Size = New Size(215, 29)
        CheckBox10.TabIndex = 41
        CheckBox10.Text = "Avec retour au début"
        CheckBox10.UseVisualStyleBackColor = True
        ' 
        ' Label51
        ' 
        Label51.Location = New Point(18, 38)
        Label51.Name = "Label51"
        Label51.Size = New Size(154, 32)
        Label51.TabIndex = 40
        Label51.Text = "Latence (secondes)"
        ' 
        ' TextBox24
        ' 
        TextBox24.Location = New Point(183, 32)
        TextBox24.Margin = New Padding(3, 4, 3, 4)
        TextBox24.Name = "TextBox24"
        TextBox24.Size = New Size(35, 33)
        TextBox24.TabIndex = 39
        TextBox24.Text = "7"
        TextBox24.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox10
        ' 
        GroupBox10.Controls.Add(Button27)
        GroupBox10.Controls.Add(TextBox21)
        GroupBox10.Controls.Add(Label48)
        GroupBox10.Controls.Add(LabelIptvNom)
        GroupBox10.Controls.Add(TextBoxIptvNom1)
        GroupBox10.Controls.Add(TextBoxIptvNom2)
        GroupBox10.Controls.Add(TextBoxIptvNom3)
        GroupBox10.Controls.Add(TextBoxIptvUrl2)
        GroupBox10.Controls.Add(TextBoxIptvUrl3)
        GroupBox10.Controls.Add(ButtonIptvMaj2)
        GroupBox10.Controls.Add(ButtonIptvMaj3)
        GroupBox10.Controls.Add(ButtonIptvToutMaj)
        GroupBox10.Controls.Add(LabelIptvUtilisateur)
        GroupBox10.Controls.Add(LabelIptvMotDePasse)
        GroupBox10.Controls.Add(TextBoxIptvUtilisateur1)
        GroupBox10.Controls.Add(TextBoxIptvUtilisateur2)
        GroupBox10.Controls.Add(TextBoxIptvUtilisateur3)
        GroupBox10.Controls.Add(TextBoxIptvMotDePasse1)
        GroupBox10.Controls.Add(TextBoxIptvMotDePasse2)
        GroupBox10.Controls.Add(TextBoxIptvMotDePasse3)
        GroupBox10.Location = New Point(741, 787)
        GroupBox10.Margin = New Padding(3, 4, 3, 4)
        GroupBox10.Name = "GroupBox10"
        GroupBox10.Padding = New Padding(3, 4, 3, 4)
        GroupBox10.Size = New Size(811, 172)
        GroupBox10.TabIndex = 45
        GroupBox10.TabStop = False
        GroupBox10.Text = "IPTV"
        ' 
        ' Button27
        ' 
        Button27.Location = New Point(703, 52)
        Button27.Margin = New Padding(3, 2, 3, 2)
        Button27.Name = "Button27"
        Button27.Size = New Size(90, 34)
        Button27.TabIndex = 52
        Button27.Text = "Maj"
        Button27.UseVisualStyleBackColor = True
        ' 
        ' TextBox21
        ' 
        TextBox21.Location = New Point(146, 54)
        TextBox21.Margin = New Padding(2)
        TextBox21.Name = "TextBox21"
        TextBox21.Size = New Size(283, 30)
        TextBox21.TabIndex = 49
        ' 
        ' Label48
        ' 
        Label48.Location = New Point(146, 24)
        Label48.Name = "Label48"
        Label48.Size = New Size(283, 25)
        Label48.TabIndex = 48
        Label48.Text = "Adresse (liste ou serveur)"
        ' 
        ' LabelIptvNom
        ' 
        LabelIptvNom.Location = New Point(18, 24)
        LabelIptvNom.Name = "LabelIptvNom"
        LabelIptvNom.Size = New Size(126, 25)
        LabelIptvNom.TabIndex = 60
        LabelIptvNom.Text = "Nom"
        ' 
        ' TextBoxIptvNom1
        ' 
        TextBoxIptvNom1.Location = New Point(18, 54)
        TextBoxIptvNom1.MaxLength = 24
        TextBoxIptvNom1.Name = "TextBoxIptvNom1"
        TextBoxIptvNom1.Size = New Size(120, 30)
        TextBoxIptvNom1.TabIndex = 61
        ' 
        ' TextBoxIptvNom2
        ' 
        TextBoxIptvNom2.Location = New Point(18, 92)
        TextBoxIptvNom2.MaxLength = 24
        TextBoxIptvNom2.Name = "TextBoxIptvNom2"
        TextBoxIptvNom2.Size = New Size(120, 30)
        TextBoxIptvNom2.TabIndex = 62
        ' 
        ' TextBoxIptvNom3
        ' 
        TextBoxIptvNom3.Location = New Point(18, 130)
        TextBoxIptvNom3.MaxLength = 24
        TextBoxIptvNom3.Name = "TextBoxIptvNom3"
        TextBoxIptvNom3.Size = New Size(120, 30)
        TextBoxIptvNom3.TabIndex = 63
        ' 
        ' TextBoxIptvUrl2
        ' 
        TextBoxIptvUrl2.Location = New Point(146, 92)
        TextBoxIptvUrl2.Name = "TextBoxIptvUrl2"
        TextBoxIptvUrl2.Size = New Size(283, 30)
        TextBoxIptvUrl2.TabIndex = 64
        ' 
        ' TextBoxIptvUrl3
        ' 
        TextBoxIptvUrl3.Location = New Point(146, 130)
        TextBoxIptvUrl3.Name = "TextBoxIptvUrl3"
        TextBoxIptvUrl3.Size = New Size(283, 30)
        TextBoxIptvUrl3.TabIndex = 65
        ' 
        ' ButtonIptvMaj2
        ' 
        ButtonIptvMaj2.Location = New Point(703, 90)
        ButtonIptvMaj2.Margin = New Padding(3, 2, 3, 2)
        ButtonIptvMaj2.Name = "ButtonIptvMaj2"
        ButtonIptvMaj2.Size = New Size(90, 34)
        ButtonIptvMaj2.TabIndex = 66
        ButtonIptvMaj2.Text = "Maj"
        ButtonIptvMaj2.UseVisualStyleBackColor = True
        ' 
        ' ButtonIptvMaj3
        ' 
        ButtonIptvMaj3.Location = New Point(703, 128)
        ButtonIptvMaj3.Margin = New Padding(3, 2, 3, 2)
        ButtonIptvMaj3.Name = "ButtonIptvMaj3"
        ButtonIptvMaj3.Size = New Size(90, 34)
        ButtonIptvMaj3.TabIndex = 67
        ButtonIptvMaj3.Text = "Maj"
        ButtonIptvMaj3.UseVisualStyleBackColor = True
        ' 
        ' ButtonIptvToutMaj
        ' 
        ButtonIptvToutMaj.Location = New Point(703, 18)
        ButtonIptvToutMaj.Margin = New Padding(3, 2, 3, 2)
        ButtonIptvToutMaj.Name = "ButtonIptvToutMaj"
        ButtonIptvToutMaj.Size = New Size(90, 32)
        ButtonIptvToutMaj.TabIndex = 68
        ButtonIptvToutMaj.Text = "Tout Maj"
        ToolTip1.SetToolTip(ButtonIptvToutMaj, "Tout mettre à jour : télécharge les listes de toutes les IPTV qui ont une adresse")
        ButtonIptvToutMaj.UseVisualStyleBackColor = True
        ' 
        ' LabelIptvUtilisateur
        ' 
        LabelIptvUtilisateur.Location = New Point(437, 24)
        LabelIptvUtilisateur.Name = "LabelIptvUtilisateur"
        LabelIptvUtilisateur.Size = New Size(125, 25)
        LabelIptvUtilisateur.TabIndex = 70
        LabelIptvUtilisateur.Text = "Utilisateur"
        ' 
        ' LabelIptvMotDePasse
        ' 
        LabelIptvMotDePasse.Location = New Point(570, 24)
        LabelIptvMotDePasse.Name = "LabelIptvMotDePasse"
        LabelIptvMotDePasse.Size = New Size(125, 25)
        LabelIptvMotDePasse.TabIndex = 71
        LabelIptvMotDePasse.Text = "Mot de passe"
        ' 
        ' TextBoxIptvUtilisateur1
        ' 
        TextBoxIptvUtilisateur1.Location = New Point(437, 54)
        TextBoxIptvUtilisateur1.Name = "TextBoxIptvUtilisateur1"
        TextBoxIptvUtilisateur1.Size = New Size(125, 30)
        TextBoxIptvUtilisateur1.TabIndex = 72
        ' 
        ' TextBoxIptvUtilisateur2
        ' 
        TextBoxIptvUtilisateur2.Location = New Point(437, 92)
        TextBoxIptvUtilisateur2.Name = "TextBoxIptvUtilisateur2"
        TextBoxIptvUtilisateur2.Size = New Size(125, 30)
        TextBoxIptvUtilisateur2.TabIndex = 73
        ' 
        ' TextBoxIptvUtilisateur3
        ' 
        TextBoxIptvUtilisateur3.Location = New Point(437, 130)
        TextBoxIptvUtilisateur3.Name = "TextBoxIptvUtilisateur3"
        TextBoxIptvUtilisateur3.Size = New Size(125, 30)
        TextBoxIptvUtilisateur3.TabIndex = 74
        ' 
        ' TextBoxIptvMotDePasse1
        ' 
        TextBoxIptvMotDePasse1.Location = New Point(570, 54)
        TextBoxIptvMotDePasse1.Name = "TextBoxIptvMotDePasse1"
        TextBoxIptvMotDePasse1.Size = New Size(125, 30)
        TextBoxIptvMotDePasse1.TabIndex = 75
        ' 
        ' TextBoxIptvMotDePasse2
        ' 
        TextBoxIptvMotDePasse2.Location = New Point(570, 92)
        TextBoxIptvMotDePasse2.Name = "TextBoxIptvMotDePasse2"
        TextBoxIptvMotDePasse2.Size = New Size(125, 30)
        TextBoxIptvMotDePasse2.TabIndex = 76
        ' 
        ' TextBoxIptvMotDePasse3
        ' 
        TextBoxIptvMotDePasse3.Location = New Point(570, 130)
        TextBoxIptvMotDePasse3.Name = "TextBoxIptvMotDePasse3"
        TextBoxIptvMotDePasse3.Size = New Size(125, 30)
        TextBoxIptvMotDePasse3.TabIndex = 77
        ' 
        ' GroupBox8
        ' 
        GroupBox8.Controls.Add(DateTimePickerMajHeure)
        GroupBox8.Controls.Add(CheckBoxMajHeure)
        GroupBox8.Controls.Add(CheckBoxThemePro)
        GroupBox8.Controls.Add(LabelRelanceNuit)
        GroupBox8.Controls.Add(ComboBoxRelanceFrequence)
        GroupBox8.Controls.Add(ComboBoxRelanceNuit)
        GroupBox8.Controls.Add(CheckBoxRelanceNuit)
        GroupBox8.Controls.Add(CheckBox23)
        GroupBox8.Controls.Add(CheckBoxGardien)
        GroupBox8.Controls.Add(CheckBoxEcranDeVeille)
        GroupBox8.Controls.Add(CheckBoxAnnonceMinuterie)
        GroupBox8.Location = New Point(741, 524)
        GroupBox8.Margin = New Padding(3, 4, 3, 4)
        GroupBox8.Name = "GroupBox8"
        GroupBox8.Padding = New Padding(3, 4, 3, 4)
        GroupBox8.Size = New Size(811, 238)
        GroupBox8.TabIndex = 44
        GroupBox8.TabStop = False
        GroupBox8.Text = "Système"
        '
        ' CheckBoxMajHeure
        '
        CheckBoxMajHeure.AutoSize = True
        CheckBoxMajHeure.Location = New Point(18, 130)
        CheckBoxMajHeure.Margin = New Padding(3, 4, 3, 4)
        CheckBoxMajHeure.Name = "CheckBoxMajHeure"
        CheckBoxMajHeure.Size = New Size(560, 29)
        CheckBoxMajHeure.TabIndex = 902
        CheckBoxMajHeure.Text = "Chercher et installer les mises à jour de Slide chaque jour à"
        CheckBoxMajHeure.UseVisualStyleBackColor = True
        '
        ' DateTimePickerMajHeure
        '
        DateTimePickerMajHeure.Location = New Point(600, 127)
        DateTimePickerMajHeure.Margin = New Padding(3, 4, 3, 4)
        DateTimePickerMajHeure.Name = "DateTimePickerMajHeure"
        DateTimePickerMajHeure.ShowUpDown = True
        DateTimePickerMajHeure.Size = New Size(110, 30)
        DateTimePickerMajHeure.TabIndex = 903
        DateTimePickerMajHeure.CustomFormat = "HH:mm"
        DateTimePickerMajHeure.Format = DateTimePickerFormat.Custom
        ' 
        ' CheckBoxThemePro
        ' 
        CheckBoxThemePro.AutoSize = True
        CheckBoxThemePro.Location = New Point(18, 96)
        CheckBoxThemePro.Margin = New Padding(3, 4, 3, 4)
        CheckBoxThemePro.Name = "CheckBoxThemePro"
        CheckBoxThemePro.Size = New Size(760, 29)
        CheckBoxThemePro.TabIndex = 901
        CheckBoxThemePro.Text = "Apparence professionnelle sombre (au prochain lancement)"
        CheckBoxThemePro.UseVisualStyleBackColor = True
        ' 
        ' LabelRelanceNuit
        ' 
        LabelRelanceNuit.AutoSize = True
        LabelRelanceNuit.Location = New Point(460, 63)
        LabelRelanceNuit.Name = "LabelRelanceNuit"
        LabelRelanceNuit.Size = New Size(99, 25)
        LabelRelanceNuit.TabIndex = 95
        LabelRelanceNuit.Text = "à partir de"
        ' 
        ' ComboBoxRelanceFrequence
        ' 
        ComboBoxRelanceFrequence.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxRelanceFrequence.FormattingEnabled = True
        ComboBoxRelanceFrequence.Items.AddRange(New Object() {"une fois par semaine", "une fois par mois"})
        ComboBoxRelanceFrequence.Location = New Point(198, 58)
        ComboBoxRelanceFrequence.Margin = New Padding(3, 4, 3, 4)
        ComboBoxRelanceFrequence.Name = "ComboBoxRelanceFrequence"
        ComboBoxRelanceFrequence.Size = New Size(237, 33)
        ComboBoxRelanceFrequence.TabIndex = 96
        ' 
        ' ComboBoxRelanceNuit
        ' 
        ComboBoxRelanceNuit.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxRelanceNuit.FormattingEnabled = True
        ComboBoxRelanceNuit.Items.AddRange(New Object() {"00:00", "01:00", "02:00", "03:00", "04:00", "05:00", "06:00", "07:00", "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00", "21:00", "22:00", "23:00"})
        ComboBoxRelanceNuit.Location = New Point(572, 58)
        ComboBoxRelanceNuit.Margin = New Padding(3, 4, 3, 4)
        ComboBoxRelanceNuit.Name = "ComboBoxRelanceNuit"
        ComboBoxRelanceNuit.Size = New Size(105, 33)
        ComboBoxRelanceNuit.TabIndex = 94
        ' 
        ' CheckBoxRelanceNuit
        ' 
        CheckBoxRelanceNuit.AutoSize = True
        CheckBoxRelanceNuit.Location = New Point(18, 62)
        CheckBoxRelanceNuit.Margin = New Padding(3, 4, 3, 4)
        CheckBoxRelanceNuit.Name = "CheckBoxRelanceNuit"
        CheckBoxRelanceNuit.Size = New Size(156, 29)
        CheckBoxRelanceNuit.TabIndex = 93
        CheckBoxRelanceNuit.Text = "Relancer Slide"
        CheckBoxRelanceNuit.UseVisualStyleBackColor = True
        '
        ' CheckBoxGardien
        '
        CheckBoxGardien.AutoSize = True
        CheckBoxGardien.Location = New Point(340, 164)
        CheckBoxGardien.Margin = New Padding(3, 4, 3, 4)
        CheckBoxGardien.Name = "CheckBoxGardien"
        CheckBoxGardien.Size = New Size(440, 29)
        CheckBoxGardien.TabIndex = 904
        CheckBoxGardien.Text = "Relancer Slide s'il s'arrête (plantage)"
        CheckBoxGardien.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxAnnonceMinuterie
        ' 
        CheckBoxAnnonceMinuterie.AutoSize = True
        CheckBoxAnnonceMinuterie.Location = New Point(18, 198)
        CheckBoxAnnonceMinuterie.Margin = New Padding(3, 4, 3, 4)
        CheckBoxAnnonceMinuterie.Name = "CheckBoxAnnonceMinuterie"
        CheckBoxAnnonceMinuterie.Size = New Size(560, 29)
        CheckBoxAnnonceMinuterie.TabIndex = 47
        CheckBoxAnnonceMinuterie.Text = "Annoncer 30 s avant : tâches et enchaînement (barre)"
        CheckBoxAnnonceMinuterie.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxEcranDeVeille
        ' 
        CheckBoxEcranDeVeille.AutoSize = True
        CheckBoxEcranDeVeille.Location = New Point(18, 164)
        CheckBoxEcranDeVeille.Margin = New Padding(3, 4, 3, 4)
        CheckBoxEcranDeVeille.Name = "CheckBoxEcranDeVeille"
        CheckBoxEcranDeVeille.Size = New Size(300, 29)
        CheckBoxEcranDeVeille.TabIndex = 46
        CheckBoxEcranDeVeille.Text = "Écran de veille OFF (Screen saver)"
        CheckBoxEcranDeVeille.UseVisualStyleBackColor = True
        ' 
        ' CheckBox23
        ' 
        CheckBox23.AutoSize = True
        CheckBox23.Location = New Point(18, 28)
        CheckBox23.Margin = New Padding(3, 4, 3, 4)
        CheckBox23.Name = "CheckBox23"
        CheckBox23.Size = New Size(347, 29)
        CheckBox23.TabIndex = 43
        CheckBox23.Text = "Bloquer les mises à jour de Windows"
        CheckBox23.UseVisualStyleBackColor = True
        ' 
        ' GroupBox7
        ' 
        GroupBox7.Controls.Add(Label39)
        GroupBox7.Controls.Add(CheckBox20)
        GroupBox7.Location = New Point(741, 219)
        GroupBox7.Margin = New Padding(3, 4, 3, 4)
        GroupBox7.Name = "GroupBox7"
        GroupBox7.Padding = New Padding(3, 4, 3, 4)
        GroupBox7.Size = New Size(811, 70)
        GroupBox7.TabIndex = 43
        GroupBox7.TabStop = False
        GroupBox7.Text = "Internet"
        ' 
        ' Label39
        ' 
        Label39.Location = New Point(55, 31)
        Label39.Name = "Label39"
        Label39.Size = New Size(234, 28)
        Label39.TabIndex = 42
        Label39.Text = "Hors ligne, sans Internet"
        ' 
        ' CheckBox20
        ' 
        CheckBox20.AutoSize = True
        CheckBox20.Location = New Point(18, 34)
        CheckBox20.Margin = New Padding(3, 4, 3, 4)
        CheckBox20.Name = "CheckBox20"
        CheckBox20.Size = New Size(22, 21)
        CheckBox20.TabIndex = 43
        CheckBox20.UseVisualStyleBackColor = True
        ' 
        ' GroupBox6
        ' 
        GroupBox6.Controls.Add(CheckBox30)
        GroupBox6.Controls.Add(Button21)
        GroupBox6.Controls.Add(TextBox15)
        GroupBox6.Controls.Add(CheckBox15)
        GroupBox6.Controls.Add(LabelPosteDistribution)
        GroupBox6.Controls.Add(LabelNomPc)
        GroupBox6.Controls.Add(TextBoxPosteDistribution)
        GroupBox6.Location = New Point(741, 15)
        GroupBox6.Margin = New Padding(3, 4, 3, 4)
        GroupBox6.Name = "GroupBox6"
        GroupBox6.Padding = New Padding(3, 4, 3, 4)
        GroupBox6.Size = New Size(811, 196)
        GroupBox6.TabIndex = 42
        GroupBox6.TabStop = False
        GroupBox6.Text = "Répertoire réseau"
        '
        ' LabelPosteDistribution
        '
        LabelPosteDistribution.AutoSize = True
        LabelPosteDistribution.Location = New Point(18, 142)
        LabelPosteDistribution.Name = "LabelPosteDistribution"
        LabelPosteDistribution.Size = New Size(420, 25)
        LabelPosteDistribution.Text = "Poste de distribution des Minuteries collectives"
        '
        ' TextBoxPosteDistribution
        '
        TextBoxPosteDistribution.Location = New Point(470, 138)
        TextBoxPosteDistribution.Margin = New Padding(3, 4, 3, 4)
        TextBoxPosteDistribution.Name = "TextBoxPosteDistribution"
        TextBoxPosteDistribution.Size = New Size(323, 30)
        TextBoxPosteDistribution.TabIndex = 47
        '
        ' CheckBox30
        ' 
        CheckBox30.AutoSize = True
        CheckBox30.Location = New Point(260, 36)
        CheckBox30.Margin = New Padding(3, 4, 3, 4)
        CheckBox30.Name = "CheckBox30"
        CheckBox30.Size = New Size(201, 29)
        CheckBox30.TabIndex = 45
        CheckBox30.Text = "Contrôle à distance"
        CheckBox30.UseVisualStyleBackColor = True
        ' 
        ' Button21
        ' 
        Button21.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button21.Location = New Point(18, 76)
        Button21.Margin = New Padding(3, 4, 3, 4)
        Button21.Name = "Button21"
        Button21.Size = New Size(66, 44)
        Button21.TabIndex = 46
        Button21.Text = "..."
        Button21.UseVisualStyleBackColor = True
        ' 
        ' TextBox15
        ' 
        TextBox15.Font = New Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox15.Location = New Point(92, 76)
        TextBox15.Margin = New Padding(3, 4, 3, 4)
        TextBox15.Multiline = True
        TextBox15.Name = "TextBox15"
        TextBox15.Size = New Size(701, 44)
        TextBox15.TabIndex = 45
        ' 
        ' CheckBox15
        ' 
        CheckBox15.AutoSize = True
        CheckBox15.Location = New Point(18, 36)
        CheckBox15.Margin = New Padding(3, 4, 3, 4)
        CheckBox15.Name = "CheckBox15"
        CheckBox15.Size = New Size(207, 29)
        CheckBox15.TabIndex = 44
        CheckBox15.Text = "Minuterie en réseau"
        CheckBox15.UseVisualStyleBackColor = True
        ' 
        ' GroupBox5
        ' 
        GroupBox5.Controls.Add(LabelValeurOpaciteMontre)
        GroupBox5.Controls.Add(TrackBarOpaciteMontre)
        GroupBox5.Controls.Add(LabelOpaciteMontre)
        GroupBox5.Controls.Add(LabelValeurTailleMontre)
        GroupBox5.Controls.Add(TrackBarTailleMontre)
        GroupBox5.Controls.Add(LabelTailleMontre)
        GroupBox5.Controls.Add(CheckBox13)
        GroupBox5.Controls.Add(ComboMontreVersion)
        GroupBox5.Controls.Add(LabelTempTaille)
        GroupBox5.Controls.Add(TrackBarTempTaille)
        GroupBox5.Controls.Add(LabelValeurTempTaille)
        GroupBox5.Controls.Add(LabelTempPosition)
        GroupBox5.Controls.Add(NumericTempPosition)
        GroupBox5.Controls.Add(NumericTempPositionV)
        GroupBox5.Controls.Add(LabelTempPositionV)
        GroupBox5.Controls.Add(CheckBoxTempAuto)
        GroupBox5.Controls.Add(ButtonTempCouleur)
        GroupBox5.Controls.Add(ButtonTempOr)
        GroupBox5.Location = New Point(18, 399)
        GroupBox5.Margin = New Padding(3, 4, 3, 4)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Padding = New Padding(3, 4, 3, 4)
        GroupBox5.Size = New Size(704, 215)
        GroupBox5.TabIndex = 32
        GroupBox5.TabStop = False
        GroupBox5.Text = "Montre"
        ' 
        ' LabelValeurTailleMontre
        ' 
        LabelValeurTailleMontre.AutoSize = True
        LabelValeurTailleMontre.Location = New Point(345, 78)
        LabelValeurTailleMontre.Name = "LabelValeurTailleMontre"
        LabelValeurTailleMontre.Size = New Size(63, 25)
        LabelValeurTailleMontre.TabIndex = 48
        LabelValeurTailleMontre.Text = "100 %"
        '
        ' LabelOpaciteMontre
        '
        LabelOpaciteMontre.AutoSize = True
        LabelOpaciteMontre.Location = New Point(418, 78)
        LabelOpaciteMontre.Name = "LabelOpaciteMontre"
        LabelOpaciteMontre.Size = New Size(72, 25)
        LabelOpaciteMontre.TabIndex = 50
        LabelOpaciteMontre.Text = "Opacité"
        '
        ' TrackBarOpaciteMontre
        '
        TrackBarOpaciteMontre.AutoSize = False
        TrackBarOpaciteMontre.LargeChange = 10
        TrackBarOpaciteMontre.Location = New Point(496, 72)
        TrackBarOpaciteMontre.Margin = New Padding(3, 4, 3, 4)
        TrackBarOpaciteMontre.Maximum = 100
        TrackBarOpaciteMontre.Minimum = 20
        TrackBarOpaciteMontre.Name = "TrackBarOpaciteMontre"
        TrackBarOpaciteMontre.Size = New Size(130, 36)
        TrackBarOpaciteMontre.SmallChange = 5
        TrackBarOpaciteMontre.TabIndex = 51
        TrackBarOpaciteMontre.TickStyle = TickStyle.None
        TrackBarOpaciteMontre.Value = 75
        '
        ' LabelValeurOpaciteMontre
        '
        LabelValeurOpaciteMontre.AutoSize = True
        LabelValeurOpaciteMontre.Location = New Point(630, 78)
        LabelValeurOpaciteMontre.Name = "LabelValeurOpaciteMontre"
        LabelValeurOpaciteMontre.Size = New Size(63, 25)
        LabelValeurOpaciteMontre.TabIndex = 52
        LabelValeurOpaciteMontre.Text = "75 %"
        ' 
        ' TrackBarTailleMontre
        ' 
        TrackBarTailleMontre.AutoSize = False
        TrackBarTailleMontre.LargeChange = 25
        TrackBarTailleMontre.Location = New Point(88, 72)
        TrackBarTailleMontre.Margin = New Padding(3, 4, 3, 4)
        TrackBarTailleMontre.Maximum = 1000
        TrackBarTailleMontre.Minimum = 25
        TrackBarTailleMontre.Name = "TrackBarTailleMontre"
        TrackBarTailleMontre.Size = New Size(250, 36)
        TrackBarTailleMontre.SmallChange = 5
        TrackBarTailleMontre.TabIndex = 47
        TrackBarTailleMontre.TickStyle = TickStyle.None
        TrackBarTailleMontre.Value = 100
        ' 
        ' LabelTailleMontre
        ' 
        LabelTailleMontre.AutoSize = True
        LabelTailleMontre.Location = New Point(18, 78)
        LabelTailleMontre.Name = "LabelTailleMontre"
        LabelTailleMontre.Size = New Size(55, 25)
        LabelTailleMontre.TabIndex = 46
        LabelTailleMontre.Text = "Taille"
        '
        ' CheckBoxInclinerMontre
        '
        CheckBoxInclinerMontre.AutoSize = True
        CheckBoxInclinerMontre.Location = New Point(16, 104)
        CheckBoxInclinerMontre.Margin = New Padding(3, 4, 3, 4)
        CheckBoxInclinerMontre.Name = "CheckBoxInclinerMontre"
        CheckBoxInclinerMontre.Size = New Size(330, 29)
        CheckBoxInclinerMontre.TabIndex = 44
        CheckBoxInclinerMontre.Text = "Incliner les chiffres de l'horloge"
        CheckBoxInclinerMontre.UseVisualStyleBackColor = True
        '
        ' LabelAngleMontre
        '
        LabelAngleMontre.AutoSize = True
        LabelAngleMontre.Location = New Point(456, 105)
        LabelAngleMontre.Name = "LabelAngleMontre"
        LabelAngleMontre.Size = New Size(71, 25)
        LabelAngleMontre.TabIndex = 45
        LabelAngleMontre.Text = "Angle :"
        '
        ' NumericAngleMontre
        '
        NumericAngleMontre.Location = New Point(540, 101)
        NumericAngleMontre.Maximum = New Decimal(New Integer() {45, 0, 0, 0})
        NumericAngleMontre.Name = "NumericAngleMontre"
        NumericAngleMontre.Size = New Size(80, 31)
        NumericAngleMontre.TabIndex = 46
        NumericAngleMontre.Value = New Decimal(New Integer() {13, 0, 0, 0})
        '
        ' LabelDegresMontre
        '
        LabelDegresMontre.AutoSize = True
        LabelDegresMontre.Location = New Point(628, 105)
        LabelDegresMontre.Name = "LabelDegresMontre"
        LabelDegresMontre.Size = New Size(24, 25)
        LabelDegresMontre.TabIndex = 47
        LabelDegresMontre.Text = "°"
        '
        ' CheckBox13
        ' 
        CheckBox13.AutoSize = True
        CheckBox13.Location = New Point(18, 35)
        CheckBox13.Margin = New Padding(3, 4, 3, 4)
        CheckBox13.Name = "CheckBox13"
        CheckBox13.Size = New Size(300, 29)
        CheckBox13.TabIndex = 43
        CheckBox13.Text = "Afficher la montre analogique"
        CheckBox13.UseVisualStyleBackColor = True
        '
        ' ComboMontreVersion
        '
        ComboMontreVersion.DropDownStyle = ComboBoxStyle.DropDownList
        ComboMontreVersion.FormattingEnabled = True
        ComboMontreVersion.Items.AddRange(New Object() {"Version 1 : classique", "Version 2 : météo dans le cadran", "Version 3 : météo + Chabbat autour"})
        ComboMontreVersion.Location = New Point(330, 33)
        ComboMontreVersion.Margin = New Padding(3, 4, 3, 4)
        ComboMontreVersion.Name = "ComboMontreVersion"
        ComboMontreVersion.Size = New Size(360, 33)
        ComboMontreVersion.TabIndex = 52
        '
        ' LabelTempTaille
        '
        LabelTempTaille.AutoSize = True
        LabelTempTaille.Location = New Point(18, 134)
        LabelTempTaille.Name = "LabelTempTaille"
        LabelTempTaille.Size = New Size(120, 25)
        LabelTempTaille.TabIndex = 53
        LabelTempTaille.Text = "Degré : taille"
        '
        ' TrackBarTempTaille
        '
        TrackBarTempTaille.AutoSize = False
        TrackBarTempTaille.LargeChange = 25
        TrackBarTempTaille.Location = New Point(150, 128)
        TrackBarTempTaille.Margin = New Padding(3, 4, 3, 4)
        TrackBarTempTaille.Maximum = 300
        TrackBarTempTaille.Minimum = 30
        TrackBarTempTaille.Name = "TrackBarTempTaille"
        TrackBarTempTaille.Size = New Size(190, 36)
        TrackBarTempTaille.SmallChange = 5
        TrackBarTempTaille.TabIndex = 54
        TrackBarTempTaille.TickStyle = TickStyle.None
        TrackBarTempTaille.Value = 100
        '
        ' LabelValeurTempTaille
        '
        LabelValeurTempTaille.AutoSize = True
        LabelValeurTempTaille.Location = New Point(345, 134)
        LabelValeurTempTaille.Name = "LabelValeurTempTaille"
        LabelValeurTempTaille.Size = New Size(63, 25)
        LabelValeurTempTaille.TabIndex = 55
        LabelValeurTempTaille.Text = "100 %"
        '
        ' LabelTempPosition
        '
        LabelTempPosition.AutoSize = True
        LabelTempPosition.Location = New Point(412, 134)
        LabelTempPosition.Name = "LabelTempPosition"
        LabelTempPosition.Size = New Size(100, 25)
        LabelTempPosition.TabIndex = 56
        LabelTempPosition.Text = "Position ↔"
        '
        ' NumericTempPosition
        '
        NumericTempPosition.Location = New Point(534, 130)
        NumericTempPosition.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
        NumericTempPosition.Minimum = New Decimal(New Integer() {50, 0, 0, Integer.MinValue})
        NumericTempPosition.Name = "NumericTempPosition"
        NumericTempPosition.Size = New Size(62, 31)
        NumericTempPosition.TabIndex = 57
        '
        ' LabelTempPositionV
        '
        LabelTempPositionV.AutoSize = True
        LabelTempPositionV.Location = New Point(602, 134)
        LabelTempPositionV.Name = "LabelTempPositionV"
        LabelTempPositionV.Size = New Size(22, 25)
        LabelTempPositionV.TabIndex = 58
        LabelTempPositionV.Text = "↕"
        '
        ' NumericTempPositionV
        '
        NumericTempPositionV.Location = New Point(628, 130)
        NumericTempPositionV.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
        NumericTempPositionV.Minimum = New Decimal(New Integer() {50, 0, 0, Integer.MinValue})
        NumericTempPositionV.Name = "NumericTempPositionV"
        NumericTempPositionV.Size = New Size(66, 31)
        NumericTempPositionV.TabIndex = 58
        '
        ' CheckBoxTempAuto
        '
        CheckBoxTempAuto.AutoSize = True
        CheckBoxTempAuto.Checked = True
        CheckBoxTempAuto.CheckState = CheckState.Checked
        CheckBoxTempAuto.Location = New Point(18, 174)
        CheckBoxTempAuto.Margin = New Padding(3, 4, 3, 4)
        CheckBoxTempAuto.Name = "CheckBoxTempAuto"
        CheckBoxTempAuto.Size = New Size(380, 29)
        CheckBoxTempAuto.TabIndex = 59
        CheckBoxTempAuto.Text = "Couleur selon la température (bleu / or)"
        CheckBoxTempAuto.UseVisualStyleBackColor = True
        '
        ' ButtonTempCouleur
        '
        ButtonTempCouleur.BackColor = Color.FromArgb(255, 208, 64)
        ButtonTempCouleur.Location = New Point(418, 170)
        ButtonTempCouleur.Name = "ButtonTempCouleur"
        ButtonTempCouleur.Size = New Size(150, 36)
        ButtonTempCouleur.TabIndex = 60
        ButtonTempCouleur.Text = "Couleur fixe..."
        ButtonTempCouleur.UseVisualStyleBackColor = False
        '
        ' ButtonTempOr
        '
        ButtonTempOr.BackColor = Color.FromArgb(255, 208, 64)
        ButtonTempOr.Location = New Point(574, 170)
        ButtonTempOr.Name = "ButtonTempOr"
        ButtonTempOr.Size = New Size(80, 36)
        ButtonTempOr.TabIndex = 61
        ButtonTempOr.Text = "Or"
        ButtonTempOr.UseVisualStyleBackColor = False
        '
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(ButtonRadioOrdre)
        GroupBox4.Controls.Add(ButtonVerifierRadios)
        GroupBox4.Controls.Add(ButtonRadioSuivante)
        GroupBox4.Controls.Add(Label27)
        GroupBox4.Controls.Add(Label26)
        GroupBox4.Controls.Add(Button19)
        GroupBox4.Controls.Add(Button17)
        GroupBox4.Controls.Add(TextBox13)
        GroupBox4.Controls.Add(Button16)
        GroupBox4.Controls.Add(ComboBox2)
        GroupBox4.Location = New Point(700, 710)
        GroupBox4.Margin = New Padding(3, 4, 3, 4)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(3, 4, 3, 4)
        GroupBox4.Size = New Size(440, 218)
        GroupBox4.TabIndex = 41
        GroupBox4.TabStop = False
        GroupBox4.Text = "Radio"
        ' 
        ' Label27
        ' 
        Label27.Location = New Point(11, 99)
        Label27.Name = "Label27"
        Label27.Size = New Size(63, 32)
        Label27.TabIndex = 49
        Label27.Text = "URL"
        ' 
        ' Label26
        ' 
        Label26.Location = New Point(11, 52)
        Label26.Name = "Label26"
        Label26.Size = New Size(63, 32)
        Label26.TabIndex = 48
        Label26.Text = "Nom"
        ' 
        ' Button19
        ' 
        Button19.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        Button19.BackgroundImage = CType(resources.GetObject("Button19.BackgroundImage"), Image)
        Button19.BackgroundImageLayout = ImageLayout.Stretch
        Button19.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button19.ForeColor = SystemColors.ControlText
        Button19.ImageAlign = ContentAlignment.TopCenter
        Button19.Location = New Point(142, 142)
        Button19.Margin = New Padding(3, 4, 3, 4)
        Button19.Name = "Button19"
        Button19.Size = New Size(51, 52)
        Button19.TabIndex = 47
        ToolTip1.SetToolTip(Button19, "Ajouter une radio")
        Button19.UseVisualStyleBackColor = False
        ' 
        ' Button17
        ' 
        Button17.BackColor = Color.Red
        Button17.BackgroundImage = CType(resources.GetObject("Button17.BackgroundImage"), Image)
        Button17.BackgroundImageLayout = ImageLayout.Stretch
        Button17.Font = New Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button17.ForeColor = SystemColors.ControlText
        Button17.ImageAlign = ContentAlignment.TopCenter
        Button17.Location = New Point(204, 142)
        Button17.Margin = New Padding(3, 4, 3, 4)
        Button17.Name = "Button17"
        Button17.Size = New Size(51, 52)
        Button17.TabIndex = 45
        Button17.Text = "-"
        Button17.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button17, "Supprimer cette radio")
        Button17.UseVisualStyleBackColor = False
        ' 
        ' TextBox13
        ' 
        TextBox13.Location = New Point(80, 91)
        TextBox13.Margin = New Padding(3, 4, 3, 4)
        TextBox13.Name = "TextBox13"
        TextBox13.Size = New Size(302, 33)
        TextBox13.TabIndex = 44
        ' 
        ' Button16
        ' 
        Button16.BackgroundImage = CType(resources.GetObject("Button16.BackgroundImage"), Image)
        Button16.BackgroundImageLayout = ImageLayout.Stretch
        Button16.Location = New Point(80, 142)
        Button16.Margin = New Padding(3, 4, 3, 4)
        Button16.Name = "Button16"
        Button16.Size = New Size(51, 52)
        Button16.TabIndex = 43
        Button16.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button16, "Play")
        Button16.UseVisualStyleBackColor = True
        '
        ' ButtonRadioSuivante
        '
        ButtonRadioSuivante.Font = New Font("Segoe UI Symbol", 16.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ButtonRadioSuivante.Location = New Point(265, 142)
        ButtonRadioSuivante.Margin = New Padding(3, 4, 3, 4)
        ButtonRadioSuivante.Name = "ButtonRadioSuivante"
        ButtonRadioSuivante.Size = New Size(51, 52)
        ButtonRadioSuivante.TabIndex = 46
        ButtonRadioSuivante.Text = "⏭"
        ToolTip1.SetToolTip(ButtonRadioSuivante, "Radio suivante")
        ButtonRadioSuivante.UseVisualStyleBackColor = True
        '
        ' ButtonVerifierRadios
        '
        ButtonVerifierRadios.Font = New Font("Segoe UI Symbol", 16.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ButtonVerifierRadios.Location = New Point(326, 142)
        ButtonVerifierRadios.Margin = New Padding(3, 4, 3, 4)
        ButtonVerifierRadios.Name = "ButtonVerifierRadios"
        ButtonVerifierRadios.Size = New Size(51, 52)
        ButtonVerifierRadios.TabIndex = 47
        ButtonVerifierRadios.Text = "✔"
        ToolTip1.SetToolTip(ButtonVerifierRadios, "Vérifier que toutes les radios fonctionnent")
        ButtonVerifierRadios.UseVisualStyleBackColor = True
        '
        ' ButtonRadioOrdre
        '
        ButtonRadioOrdre.Font = New Font("Segoe UI Symbol", 14.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ButtonRadioOrdre.Location = New Point(390, 60)
        ButtonRadioOrdre.Margin = New Padding(3, 4, 3, 4)
        ButtonRadioOrdre.Name = "ButtonRadioOrdre"
        ButtonRadioOrdre.Size = New Size(40, 52)
        ButtonRadioOrdre.TabIndex = 48
        ButtonRadioOrdre.Text = "⇅"
        ToolTip1.SetToolTip(ButtonRadioOrdre, "Changer l'ordre des radios (liste à réorganiser)")
        ButtonRadioOrdre.UseVisualStyleBackColor = True
        '
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(80, 49)
        ComboBox2.Margin = New Padding(3, 4, 3, 4)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(301, 33)
        ComboBox2.TabIndex = 42
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label34)
        GroupBox3.Controls.Add(TextBox16)
        GroupBox3.Controls.Add(Label18)
        GroupBox3.Controls.Add(TextBox10)
        GroupBox3.Location = New Point(18, 270)
        GroupBox3.Margin = New Padding(3, 4, 3, 4)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(3, 4, 3, 4)
        GroupBox3.Size = New Size(704, 119)
        GroupBox3.TabIndex = 40
        GroupBox3.TabStop = False
        GroupBox3.Text = "Récepteur satellite et réseau"
        ' 
        ' Label34
        ' 
        Label34.Location = New Point(18, 78)
        Label34.Name = "Label34"
        Label34.Size = New Size(252, 32)
        Label34.TabIndex = 32
        Label34.Text = "Adresse IP du flux réseau"
        ' 
        ' TextBox16
        ' 
        TextBox16.Location = New Point(352, 75)
        TextBox16.Margin = New Padding(3, 4, 3, 4)
        TextBox16.Name = "TextBox16"
        TextBox16.Size = New Size(234, 33)
        TextBox16.TabIndex = 33
        ' 
        ' Label18
        ' 
        Label18.Location = New Point(18, 38)
        Label18.Name = "Label18"
        Label18.Size = New Size(252, 32)
        Label18.TabIndex = 30
        Label18.Text = "Adresse IP de la Dreambox"
        ' 
        ' TextBox10
        ' 
        TextBox10.Location = New Point(352, 35)
        TextBox10.Margin = New Padding(3, 4, 3, 4)
        TextBox10.Name = "TextBox10"
        TextBox10.Size = New Size(234, 33)
        TextBox10.TabIndex = 31
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(CheckBox27)
        GroupBox2.Controls.Add(ButtonYomTov)
        GroupBox2.Controls.Add(CheckBox26)
        GroupBox2.Controls.Add(CheckBox16)
        GroupBox2.Controls.Add(Label25)
        GroupBox2.Controls.Add(ComboBox1)
        GroupBox2.Controls.Add(ButtonChabbatPosition)
        GroupBox2.Controls.Add(Label24)
        GroupBox2.Controls.Add(CheckBox9)
        GroupBox2.Controls.Add(TrackBar8)
        GroupBox2.Controls.Add(Label22)
        GroupBox2.Controls.Add(TextBox12)
        GroupBox2.Controls.Add(Label23)
        GroupBox2.Location = New Point(18, 15)
        GroupBox2.Margin = New Padding(3, 4, 3, 4)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 4, 3, 4)
        GroupBox2.Size = New Size(704, 245)
        GroupBox2.TabIndex = 39
        GroupBox2.TabStop = False
        GroupBox2.Text = "Chabbat"
        ' 
        ' CheckBox27
        ' 
        CheckBox27.AutoSize = True
        CheckBox27.Location = New Point(44, 70)
        CheckBox27.Margin = New Padding(3, 4, 3, 4)
        CheckBox27.Name = "CheckBox27"
        CheckBox27.Size = New Size(227, 29)
        CheckBox27.TabIndex = 46
        CheckBox27.Text = "dans le cadran horaire"
        CheckBox27.UseVisualStyleBackColor = True
        '
        ' ButtonYomTov
        '
        ButtonYomTov.Location = New Point(352, 172)
        ButtonYomTov.Name = "ButtonYomTov"
        ButtonYomTov.Size = New Size(172, 44)
        ButtonYomTov.TabIndex = 20
        ButtonYomTov.Text = "Fêtes juives..."
        ButtonYomTov.UseVisualStyleBackColor = True
        ' 
        ' CheckBox26
        ' 
        CheckBox26.AutoSize = True
        CheckBox26.Location = New Point(352, 35)
        CheckBox26.Margin = New Padding(3, 4, 3, 4)
        CheckBox26.Name = "CheckBox26"
        CheckBox26.Size = New Size(317, 29)
        CheckBox26.TabIndex = 45
        CheckBox26.Text = "Afficher la vidéo Chabbat shalom"
        CheckBox26.UseVisualStyleBackColor = True
        ' 
        ' CheckBox16
        ' 
        CheckBox16.AutoSize = True
        CheckBox16.Location = New Point(352, 70)
        CheckBox16.Margin = New Padding(3, 4, 3, 4)
        CheckBox16.Name = "CheckBox16"
        CheckBox16.Size = New Size(285, 29)
        CheckBox16.TabIndex = 44
        CheckBox16.Text = "Afficher la vidéo Chavoua tov"
        CheckBox16.UseVisualStyleBackColor = True
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Enabled = True
        Label25.Location = New Point(539, 102)
        Label25.Name = "Label25"
        Label25.Size = New Size(0, 25)
        Label25.TabIndex = 42
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(352, 115)
        ComboBox1.Margin = New Padding(3, 4, 3, 4)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(172, 33)
        ComboBox1.TabIndex = 41
        ' 
        ' Label24
        ' 
        Label24.Location = New Point(594, 184)
        Label24.Name = "Label24"
        Label24.Size = New Size(80, 32)
        Label24.TabIndex = 38
        Label24.Text = "Minutes"
        ' 
        ' CheckBox9
        ' 
        CheckBox9.AutoSize = True
        CheckBox9.Location = New Point(18, 35)
        CheckBox9.Margin = New Padding(3, 4, 3, 4)
        CheckBox9.Name = "CheckBox9"
        CheckBox9.Size = New Size(267, 29)
        CheckBox9.TabIndex = 29
        CheckBox9.Text = "Afficher l'heure de Chabbat"
        CheckBox9.UseVisualStyleBackColor = True
        ' 
        ' TrackBar8
        ' 
        TrackBar8.AutoSize = False
        TrackBar8.LargeChange = 1
        TrackBar8.Location = New Point(352, 178)
        TrackBar8.Margin = New Padding(3, 4, 3, 4)
        TrackBar8.Maximum = 300
        TrackBar8.Name = "TrackBar8"
        TrackBar8.Size = New Size(174, 42)
        TrackBar8.TabIndex = 37
        TrackBar8.TickFrequency = 10
        ' 
        ' Label22
        ' 
        Label22.Location = New Point(18, 120)
        Label22.Name = "Label22"
        Label22.Size = New Size(277, 32)
        Label22.TabIndex = 32
        Label22.Text = "Ville"
        ' 
        ' TextBox12
        ' 
        TextBox12.Enabled = False
        TextBox12.Location = New Point(535, 180)
        TextBox12.Margin = New Padding(3, 4, 3, 4)
        TextBox12.Name = "TextBox12"
        TextBox12.Size = New Size(50, 33)
        TextBox12.TabIndex = 36
        TextBox12.Text = "15"
        ' 
        ' Label23
        ' 
        Label23.Location = New Point(18, 172)
        Label23.Name = "Label23"
        Label23.Size = New Size(319, 54)
        Label23.TabIndex = 35
        Label23.Text = "Bande défilante des horaires de Chabbat toutes les x minutes"
        ' 
        ' TabPage5
        ' 
        TabPage5.Controls.Add(ButtonMinuteries)
        TabPage5.Controls.Add(LabelVersionMinuterie)
        TabPage5.Controls.Add(Button30)
        TabPage5.Controls.Add(Button32)
        TabPage5.Controls.Add(Button29)
        TabPage5.Controls.Add(Button28)
        TabPage5.Controls.Add(Button25)
        TabPage5.Controls.Add(Button23)
        TabPage5.Controls.Add(Button22)
        TabPage5.Controls.Add(Button15)
        TabPage5.Controls.Add(Label13)
        TabPage5.Controls.Add(BarreTableauA)
        TabPage5.Controls.Add(BarreTableauB)
        TabPage5.Controls.Add(LabelTableauTuya)
        TabPage5.Controls.Add(CheckBoxTuyaMarche)
        TabPage5.Controls.Add(LabelMinuteriePrincipale)
        TabPage5.Controls.Add(CheckBoxPrincipaleMarche)
        TabPage5.Controls.Add(BadgeLignesInactifs)
        TabPage5.Controls.Add(BadgeLignesOptionnelle)
        TabPage5.Controls.Add(BadgeLignesPrincipal)
        TabPage5.Controls.Add(DataGridViewTuya)
        TabPage5.Controls.Add(DataGridView2)
        TabPage5.Controls.Add(Button14)
        TabPage5.Controls.Add(Button13)
        TabPage5.Controls.Add(Button9)
        TabPage5.Controls.Add(Button8)
        TabPage5.Controls.Add(DataGridView1)
        TabPage5.Controls.Add(Button6)
        TabPage5.Controls.Add(Button7)
        TabPage5.Location = New Point(4, 34)
        TabPage5.Margin = New Padding(3, 4, 3, 4)
        TabPage5.Name = "TabPage5"
        TabPage5.Size = New Size(1570, 970)
        TabPage5.TabIndex = 4
        TabPage5.Text = "Minuterie"
        TabPage5.UseVisualStyleBackColor = True
        ' 
        ' Button30
        ' 
        Button30.BackColor = Color.DodgerBlue
        Button30.BackgroundImage = CType(resources.GetObject("Button30.BackgroundImage"), Image)
        Button30.BackgroundImageLayout = ImageLayout.Zoom
        Button30.Font = New Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button30.ForeColor = SystemColors.ControlText
        Button30.ImageAlign = ContentAlignment.TopCenter
        Button30.Location = New Point(320, 10)
        Button30.Margin = New Padding(3, 4, 3, 4)
        Button30.Name = "Button30"
        Button30.Size = New Size(52, 52)
        Button30.TabIndex = 17
        Button30.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button30, "reccuper l'ancienne minuterie")
        Button30.UseVisualStyleBackColor = False
        ' 
        ' Button32
        ' 
        Button32.BackColor = Color.DodgerBlue
        Button32.BackgroundImage = CType(resources.GetObject("Button32.BackgroundImage"), Image)
        Button32.BackgroundImageLayout = ImageLayout.Zoom
        Button32.Location = New Point(381, 10)
        Button32.Margin = New Padding(3, 4, 3, 4)
        Button32.Name = "Button32"
        Button32.Size = New Size(52, 52)
        Button32.TabIndex = 18
        ToolTip1.SetToolTip(Button32, "Copier les lignes sélectionnées vers un autre jour")
        Button32.UseVisualStyleBackColor = False
        ' 
        ' Button29
        ' 
        Button29.BackColor = Color.Gainsboro
        Button29.ContextMenuStrip = ContextMenuStrip3
        Button29.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button29.ForeColor = SystemColors.ControlText
        Button29.ImageAlign = ContentAlignment.TopCenter
        Button29.Location = New Point(731, 10)
        Button29.Margin = New Padding(3, 4, 3, 4)
        Button29.Name = "Button29"
        Button29.Size = New Size(156, 52)
        Button29.TabIndex = 16
        Button29.Text = "PrimeVideo"
        ToolTip1.SetToolTip(Button29, "Repertoire Divx")
        Button29.UseVisualStyleBackColor = False
        ' 
        ' ContextMenuStrip3
        ' 
        ContextMenuStrip3.ImageScalingSize = New Size(29, 29)
        ContextMenuStrip3.Items.AddRange(New ToolStripItem() {StreamTestToolStripMenuItem})
        ContextMenuStrip3.Name = "ContextMenuStrip3"
        ContextMenuStrip3.Size = New Size(180, 36)
        ' 
        ' StreamTestToolStripMenuItem
        ' 
        StreamTestToolStripMenuItem.Name = "StreamTestToolStripMenuItem"
        StreamTestToolStripMenuItem.Size = New Size(179, 32)
        StreamTestToolStripMenuItem.Text = "Stream Test"
        ' 
        ' Button28
        ' 
        Button28.BackColor = Color.Gainsboro
        Button28.ContextMenuStrip = ContextMenuStrip3
        Button28.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button28.ForeColor = SystemColors.ControlText
        Button28.ImageAlign = ContentAlignment.TopCenter
        Button28.Location = New Point(566, 10)
        Button28.Margin = New Padding(3, 4, 3, 4)
        Button28.Name = "Button28"
        Button28.Size = New Size(156, 52)
        Button28.TabIndex = 15
        Button28.Text = "Netflix"
        ToolTip1.SetToolTip(Button28, "Repertoire Divx")
        Button28.UseVisualStyleBackColor = False
        ' 
        ' Button25
        ' 
        Button25.BackColor = Color.Gainsboro
        Button25.ContextMenuStrip = ContextMenuStrip3
        Button25.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button25.ForeColor = SystemColors.ControlText
        Button25.ImageAlign = ContentAlignment.TopCenter
        Button25.Location = New Point(896, 10)
        Button25.Margin = New Padding(3, 4, 3, 4)
        Button25.Name = "Button25"
        Button25.Size = New Size(156, 52)
        Button25.TabIndex = 14
        Button25.Text = "Nflix"
        ToolTip1.SetToolTip(Button25, "Repertoire Divx")
        Button25.UseVisualStyleBackColor = False
        ' 
        ' Button23
        ' 
        Button23.BackColor = Color.DodgerBlue
        Button23.BackgroundImage = CType(resources.GetObject("Button23.BackgroundImage"), Image)
        Button23.BackgroundImageLayout = ImageLayout.Zoom
        Button23.Font = New Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button23.ForeColor = SystemColors.ControlText
        Button23.ImageAlign = ContentAlignment.TopCenter
        Button23.Location = New Point(260, 10)
        Button23.Margin = New Padding(3, 4, 3, 4)
        Button23.Name = "Button23"
        Button23.Size = New Size(52, 52)
        Button23.TabIndex = 13
        Button23.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button23, "Coller")
        Button23.UseVisualStyleBackColor = False
        ' 
        ' Button22
        ' 
        Button22.BackColor = Color.DodgerBlue
        Button22.BackgroundImage = CType(resources.GetObject("Button22.BackgroundImage"), Image)
        Button22.BackgroundImageLayout = ImageLayout.Zoom
        Button22.Font = New Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button22.ForeColor = SystemColors.ControlText
        Button22.ImageAlign = ContentAlignment.TopCenter
        Button22.Location = New Point(199, 10)
        Button22.Margin = New Padding(3, 4, 3, 4)
        Button22.Name = "Button22"
        Button22.Size = New Size(52, 52)
        Button22.TabIndex = 12
        Button22.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button22, "Copier")
        Button22.UseVisualStyleBackColor = False
        ' 
        ' Button15
        ' 
        Button15.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Button15.BackColor = Color.DodgerBlue
        Button15.BackgroundImage = CType(resources.GetObject("Button15.BackgroundImage"), Image)
        Button15.BackgroundImageLayout = ImageLayout.Zoom
        Button15.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button15.ForeColor = SystemColors.ControlText
        Button15.ImageAlign = ContentAlignment.TopCenter
        Button15.Location = New Point(502, 10)
        Button15.Margin = New Padding(3, 4, 3, 4)
        Button15.Name = "Button15"
        Button15.Size = New Size(52, 52)
        Button15.TabIndex = 11
        Button15.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button15, "Imprimer")
        Button15.UseVisualStyleBackColor = False
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(9, 924)
        Label13.Name = "Label13"
        Label13.Size = New Size(64, 25)
        Label13.TabIndex = 10
        Label13.Text = "Inactif"
        ' 
        ' DataGridView2
        ' 
        DataGridView2.AllowUserToAddRows = False
        DataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView2.Columns.AddRange(New DataGridViewColumn() {Inactif, Jour2, Heure2, Type2, Action2, Play2, Durée2, Volume2, tri2, Argument2})
        DataGridView2.EditMode = DataGridViewEditMode.EditOnEnter
        DataGridView2.Location = New Point(7, 954)
        DataGridView2.Margin = New Padding(3, 4, 3, 4)
        DataGridView2.Name = "DataGridView2"
        DataGridView2.RowHeadersWidth = 82
        DataGridView2.RowTemplate.Height = 20
        DataGridView2.Size = New Size(1555, 197)
        DataGridView2.TabIndex = 9
        '
        ' BarreTableauA (poignee entre le tableau principal et la minuterie optionnelle)
        '
        BarreTableauA.BackColor = SystemColors.ControlDark
        BarreTableauA.Cursor = Cursors.HSplit
        BarreTableauA.Location = New Point(7, 490)
        BarreTableauA.Name = "BarreTableauA"
        BarreTableauA.Size = New Size(1555, 6)
        BarreTableauA.TabIndex = 22
        '
        ' BarreTableauB (poignee entre la minuterie optionnelle et les inactifs)
        '
        BarreTableauB.BackColor = SystemColors.ControlDark
        BarreTableauB.Cursor = Cursors.HSplit
        BarreTableauB.Location = New Point(7, 918)
        BarreTableauB.Name = "BarreTableauB"
        BarreTableauB.Size = New Size(1555, 6)
        BarreTableauB.TabIndex = 23
        '
        ' LabelTableauTuya
        '
        LabelTableauTuya.AutoSize = True
        LabelTableauTuya.Location = New Point(9, 496)
        LabelTableauTuya.Name = "LabelTableauTuya"
        LabelTableauTuya.Size = New Size(52, 25)
        LabelTableauTuya.TabIndex = 19
        LabelTableauTuya.Text = "Minuterie optionnelle"
        '
        ' CheckBoxTuyaMarche
        '
        CheckBoxTuyaMarche.AutoSize = True
        CheckBoxTuyaMarche.Checked = True
        CheckBoxTuyaMarche.CheckState = CheckState.Checked
        CheckBoxTuyaMarche.Location = New Point(300, 494)
        CheckBoxTuyaMarche.Name = "CheckBoxTuyaMarche"
        CheckBoxTuyaMarche.Size = New Size(520, 29)
        CheckBoxTuyaMarche.TabIndex = 20
        CheckBoxTuyaMarche.Text = "ON  (décoché = OFF : la minuterie tourne sans les lignes de ce tableau)"
        CheckBoxTuyaMarche.UseVisualStyleBackColor = True
        '
        ' LabelMinuteriePrincipale
        '
        LabelMinuteriePrincipale.AutoSize = True
        LabelMinuteriePrincipale.Location = New Point(9, 100)
        LabelMinuteriePrincipale.Name = "LabelMinuteriePrincipale"
        LabelMinuteriePrincipale.Size = New Size(52, 25)
        LabelMinuteriePrincipale.TabIndex = 24
        LabelMinuteriePrincipale.Text = "Minuterie principale"
        '
        ' CheckBoxPrincipaleMarche
        '
        CheckBoxPrincipaleMarche.AutoSize = True
        CheckBoxPrincipaleMarche.Checked = True
        CheckBoxPrincipaleMarche.CheckState = CheckState.Checked
        CheckBoxPrincipaleMarche.Location = New Point(300, 98)
        CheckBoxPrincipaleMarche.Name = "CheckBoxPrincipaleMarche"
        CheckBoxPrincipaleMarche.Size = New Size(520, 29)
        CheckBoxPrincipaleMarche.TabIndex = 25
        CheckBoxPrincipaleMarche.Text = "ON  (décoché = OFF : la minuterie tourne sans les lignes de ce tableau)"
        CheckBoxPrincipaleMarche.UseVisualStyleBackColor = True
        '
        ' BadgeLignesPrincipal : nombre de lignes remplies du tableau principal (en haut a droite)
        '
        BadgeLignesPrincipal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BadgeLignesPrincipal.Location = New Point(1531, 99)
        BadgeLignesPrincipal.Name = "BadgeLignesPrincipal"
        BadgeLignesPrincipal.Size = New Size(30, 30)
        '
        ' BadgeLignesOptionnelle : nombre de lignes remplies de la minuterie optionnelle
        '
        BadgeLignesOptionnelle.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BadgeLignesOptionnelle.Location = New Point(1530, 214)
        BadgeLignesOptionnelle.Name = "BadgeLignesOptionnelle"
        BadgeLignesOptionnelle.Size = New Size(34, 34)
        '
        ' BadgeLignesInactifs : nombre de lignes remplies du tableau des taches inactives
        '
        BadgeLignesInactifs.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BadgeLignesInactifs.Location = New Point(1522, 1078)
        BadgeLignesInactifs.Name = "BadgeLignesInactifs"
        BadgeLignesInactifs.Size = New Size(34, 34)
        '
        ' DataGridViewTuya
        '
        DataGridViewTuya.AllowUserToAddRows = False
        DataGridViewTuya.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewTuya.Columns.AddRange(New DataGridViewColumn() {ActifT, JourT, HeureT, TypeT, ActionT, PlayT, DuréeT, VolumeT, triT, ArgumentT})
        DataGridViewTuya.ContextMenuStrip = ContextMenuStripLigne
        DataGridViewTuya.EditMode = DataGridViewEditMode.EditOnEnter
        DataGridViewTuya.Location = New Point(7, 524)
        DataGridViewTuya.Margin = New Padding(3, 4, 3, 4)
        DataGridViewTuya.Name = "DataGridViewTuya"
        DataGridViewTuya.RowHeadersWidth = 35
        DataGridViewTuya.RowTemplate.Height = 20
        DataGridViewTuya.ScrollBars = ScrollBars.Vertical
        DataGridViewTuya.Size = New Size(1555, 394)
        DataGridViewTuya.TabIndex = 21
        ' 
        ' ActifT
        ' 
        DataGridViewCellStyleT1.Alignment = DataGridViewContentAlignment.MiddleCenter
        ActifT.DefaultCellStyle = DataGridViewCellStyleT1
        ActifT.Frozen = True
        ActifT.HeaderText = "Actif"
        ActifT.MinimumWidth = 10
        ActifT.Name = "Actif"
        ActifT.TrueValue = ""
        ActifT.Width = 30
        ' 
        ' JourT
        ' 
        JourT.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        JourT.HeaderText = "Jour"
        JourT.MinimumWidth = 10
        JourT.Name = "Jour"
        JourT.Width = 80
        ' 
        ' HeureT
        ' 
        DataGridViewCellStyleT2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyleT2.NullValue = Nothing
        HeureT.DefaultCellStyle = DataGridViewCellStyleT2
        HeureT.HeaderText = "Heure"
        HeureT.MinimumWidth = 10
        HeureT.Name = "Heure"
        HeureT.Resizable = DataGridViewTriState.True
        HeureT.SortMode = DataGridViewColumnSortMode.Automatic
        HeureT.Width = 50
        ' 
        ' TypeT
        ' 
        TypeT.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        TypeT.HeaderText = "Type"
        TypeT.MinimumWidth = 10
        TypeT.Name = "Type"
        TypeT.Width = 88
        ' 
        ' ActionT
        ' 
        ActionT.HeaderText = "Action"
        ActionT.MinimumWidth = 10
        ActionT.Name = "Action"
        ActionT.Resizable = DataGridViewTriState.True
        ActionT.Width = 344
        ' 
        ' PlayT
        ' 
        PlayT.HeaderText = "Play"
        PlayT.MinimumWidth = 10
        PlayT.Name = "Play"
        PlayT.Resizable = DataGridViewTriState.True
        PlayT.SortMode = DataGridViewColumnSortMode.Automatic
        PlayT.Width = 110
        ' 
        ' DuréeT
        ' 
        DuréeT.HeaderText = "Durée"
        DuréeT.MinimumWidth = 10
        DuréeT.Name = "Durée"
        DuréeT.ReadOnly = True
        DuréeT.Width = 50
        ' 
        ' VolumeT
        ' 
        DataGridViewCellStyleT3.NullValue = "100"
        VolumeT.DefaultCellStyle = DataGridViewCellStyleT3
        VolumeT.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        VolumeT.HeaderText = "Volume"
        VolumeT.MinimumWidth = 10
        VolumeT.Name = "Volume"
        VolumeT.Resizable = DataGridViewTriState.True
        VolumeT.SortMode = DataGridViewColumnSortMode.Automatic
        VolumeT.Width = 45
        ' 
        ' triT
        ' 
        triT.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        triT.HeaderText = "tri"
        triT.MinimumWidth = 2
        triT.Name = "tri"
        triT.Visible = False
        triT.Width = 2
        ' 
        ' ArgumentT
        ' 
        ArgumentT.HeaderText = "Argument"
        ArgumentT.MinimumWidth = 2
        ArgumentT.Name = "Argument"
        ArgumentT.Visible = False
        ArgumentT.Width = 2
        ' 
        ' CopierInactifToolStripMenuItem
        '
        CopierInactifToolStripMenuItem.Name = "CopierInactifToolStripMenuItem"
        CopierInactifToolStripMenuItem.Size = New Size(259, 38)
        CopierInactifToolStripMenuItem.Text = "Copier la ligne"
        '
        ' CollerInactifToolStripMenuItem
        '
        CollerInactifToolStripMenuItem.Name = "CollerInactifToolStripMenuItem"
        CollerInactifToolStripMenuItem.Size = New Size(259, 38)
        CollerInactifToolStripMenuItem.Text = "Coller la ligne"
        ' 
        ' Inactif
        ' 
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        Inactif.DefaultCellStyle = DataGridViewCellStyle1
        Inactif.Frozen = True
        Inactif.HeaderText = "Actif"
        Inactif.MinimumWidth = 10
        Inactif.Name = "Inactif"
        Inactif.TrueValue = ""
        Inactif.Width = 30
        ' 
        ' Jour2
        ' 
        Jour2.Frozen = True
        Jour2.HeaderText = "Jour"
        Jour2.MinimumWidth = 10
        Jour2.Name = "Jour2"
        Jour2.Resizable = DataGridViewTriState.True
        Jour2.SortMode = DataGridViewColumnSortMode.NotSortable
        Jour2.Width = 80
        ' 
        ' Heure2
        ' 
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.Format = "HH:mm"
        Heure2.DefaultCellStyle = DataGridViewCellStyle2
        Heure2.Frozen = True
        Heure2.HeaderText = "Heure"
        Heure2.MinimumWidth = 10
        Heure2.Name = "Heure2"
        Heure2.Resizable = DataGridViewTriState.True
        Heure2.Width = 50
        ' 
        ' Type2
        ' 
        Type2.Frozen = True
        Type2.HeaderText = "Type"
        Type2.MinimumWidth = 10
        Type2.Name = "Type2"
        Type2.Resizable = DataGridViewTriState.True
        Type2.SortMode = DataGridViewColumnSortMode.NotSortable
        Type2.Width = 70
        ' 
        ' Action2
        ' 
        Action2.Frozen = True
        Action2.HeaderText = "Action"
        Action2.MinimumWidth = 10
        Action2.Name = "Action2"
        Action2.Resizable = DataGridViewTriState.True
        Action2.Width = 288
        ' 
        ' Play2
        ' 
        Play2.Frozen = True
        Play2.HeaderText = "Play"
        Play2.MinimumWidth = 10
        Play2.Name = "Play2"
        Play2.Resizable = DataGridViewTriState.True
        Play2.Width = 110
        ' 
        ' Durée2
        ' 
        Durée2.Frozen = True
        Durée2.HeaderText = "Durée"
        Durée2.MinimumWidth = 10
        Durée2.Name = "Durée2"
        Durée2.ReadOnly = True
        Durée2.Width = 50
        ' 
        ' Volume2
        ' 
        DataGridViewCellStyle3.NullValue = "100"
        Volume2.DefaultCellStyle = DataGridViewCellStyle3
        Volume2.Frozen = True
        Volume2.HeaderText = "Volume"
        Volume2.MinimumWidth = 10
        Volume2.Name = "Volume2"
        Volume2.Resizable = DataGridViewTriState.True
        Volume2.Width = 50
        ' 
        ' tri2
        ' 
        tri2.Frozen = True
        tri2.HeaderText = "tri"
        tri2.MinimumWidth = 10
        tri2.Name = "tri2"
        tri2.Visible = False
        tri2.Width = 200
        ' 
        ' Argument2
        ' 
        Argument2.Frozen = True
        Argument2.HeaderText = "Argument2"
        Argument2.MinimumWidth = 10
        Argument2.Name = "Argument2"
        Argument2.Visible = False
        Argument2.Width = 200
        ' 
        ' Button14
        ' 
        Button14.BackColor = Color.DodgerBlue
        Button14.BackgroundImage = CType(resources.GetObject("Button14.BackgroundImage"), Image)
        Button14.BackgroundImageLayout = ImageLayout.Zoom
        Button14.Font = New Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button14.ForeColor = SystemColors.ControlText
        Button14.ImageAlign = ContentAlignment.TopCenter
        Button14.Location = New Point(139, 10)
        Button14.Margin = New Padding(3, 4, 3, 4)
        Button14.Name = "Button14"
        Button14.Size = New Size(52, 52)
        Button14.TabIndex = 8
        Button14.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button14, "Raffraichir le tableau")
        Button14.UseVisualStyleBackColor = False
        ' 
        ' Button13
        ' 
        Button13.BackColor = Color.Gainsboro
        Button13.ContextMenuStrip = ContextMenuStrip3
        Button13.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button13.ForeColor = SystemColors.ControlText
        Button13.Location = New Point(1391, 10)
        Button13.Margin = New Padding(3, 4, 3, 4)
        Button13.Name = "Button13"
        Button13.Size = New Size(156, 52)
        Button13.TabIndex = 7
        Button13.Text = "Free"
        ToolTip1.SetToolTip(Button13, "Repertoire VU dreambox")
        Button13.UseVisualStyleBackColor = False
        ' 
        ' Button9
        ' 
        Button9.BackColor = Color.Gainsboro
        Button9.ContextMenuStrip = ContextMenuStrip3
        Button9.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button9.ForeColor = SystemColors.ControlText
        Button9.ImageAlign = ContentAlignment.TopCenter
        Button9.Location = New Point(1226, 10)
        Button9.Margin = New Padding(3, 4, 3, 4)
        Button9.Name = "Button9"
        Button9.Size = New Size(156, 52)
        Button9.TabIndex = 6
        Button9.Text = "Vu+"
        ToolTip1.SetToolTip(Button9, "Repertoire VU dreambox")
        Button9.UseVisualStyleBackColor = False
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.Gainsboro
        Button8.ContextMenuStrip = ContextMenuStrip3
        Button8.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button8.ForeColor = SystemColors.ControlText
        Button8.ImageAlign = ContentAlignment.TopCenter
        Button8.Location = New Point(1061, 10)
        Button8.Margin = New Padding(3, 4, 3, 4)
        Button8.Name = "Button8"
        Button8.Size = New Size(156, 52)
        Button8.TabIndex = 5
        Button8.Text = "Divx"
        ToolTip1.SetToolTip(Button8, "Repertoire Divx")
        Button8.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Actif, Jour, Heure, Type, Action, Play, Durée, Volume, tri, Argument})
        DataGridView1.ContextMenuStrip = ContextMenuStripLigne
        DataGridView2.ContextMenuStrip = ContextMenuStripInactifs
        DataGridView1.EditMode = DataGridViewEditMode.EditOnEnter
        DataGridView1.Location = New Point(7, 130)
        DataGridView1.Margin = New Padding(3, 4, 3, 4)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 35
        DataGridView1.RowTemplate.Height = 20
        DataGridView1.ScrollBars = ScrollBars.Vertical
        DataGridView1.Size = New Size(1555, 360)
        DataGridView1.TabIndex = 4
        ' 
        ' Actif
        ' 
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter
        Actif.DefaultCellStyle = DataGridViewCellStyle4
        Actif.Frozen = True
        Actif.HeaderText = "Actif"
        Actif.MinimumWidth = 10
        Actif.Name = "Actif"
        Actif.TrueValue = ""
        Actif.Width = 30
        ' 
        ' Jour
        ' 
        Jour.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        Jour.HeaderText = "Jour"
        Jour.MinimumWidth = 10
        Jour.Name = "Jour"
        Jour.Width = 80
        ' 
        ' Heure
        ' 
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.NullValue = Nothing
        Heure.DefaultCellStyle = DataGridViewCellStyle5
        Heure.HeaderText = "Heure"
        Heure.MinimumWidth = 10
        Heure.Name = "Heure"
        Heure.Resizable = DataGridViewTriState.True
        Heure.SortMode = DataGridViewColumnSortMode.Automatic
        Heure.Width = 50
        ' 
        ' Type
        ' 
        Type.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        Type.HeaderText = "Type"
        Type.MinimumWidth = 10
        Type.Name = "Type"
        Type.Width = 88
        ' 
        ' Action
        ' 
        Action.HeaderText = "Action"
        Action.MinimumWidth = 10
        Action.Name = "Action"
        Action.Resizable = DataGridViewTriState.True
        Action.Width = 344
        ' 
        ' Play
        ' 
        Play.HeaderText = "Play"
        Play.MinimumWidth = 10
        Play.Name = "Play"
        Play.Resizable = DataGridViewTriState.True
        Play.SortMode = DataGridViewColumnSortMode.Automatic
        Play.Width = 110
        ' 
        ' Durée
        ' 
        Durée.HeaderText = "Durée"
        Durée.MinimumWidth = 10
        Durée.Name = "Durée"
        Durée.ReadOnly = True
        Durée.Width = 50
        ' 
        ' Volume
        ' 
        DataGridViewCellStyle6.NullValue = "100"
        Volume.DefaultCellStyle = DataGridViewCellStyle6
        Volume.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        Volume.HeaderText = "Volume"
        Volume.MinimumWidth = 10
        Volume.Name = "Volume"
        Volume.Resizable = DataGridViewTriState.True
        Volume.SortMode = DataGridViewColumnSortMode.Automatic
        Volume.Width = 45
        ' 
        ' tri
        ' 
        tri.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        tri.HeaderText = "tri"
        tri.MinimumWidth = 2
        tri.Name = "tri"
        tri.Visible = False
        tri.Width = 2
        ' 
        ' Argument
        ' 
        Argument.HeaderText = "Argument"
        Argument.MinimumWidth = 2
        Argument.Name = "Argument"
        Argument.Visible = False
        Argument.Width = 2
        ' 
        ' ContextMenuStripInactifs
        ' 
        ContextMenuStripInactifs.ImageScalingSize = New Size(26, 26)
        ContextMenuStripInactifs.Items.AddRange(New ToolStripItem() {CopierInactifToolStripMenuItem, CollerInactifToolStripMenuItem, SupprimerLaLigneInactiveToolStripMenuItem})
        ContextMenuStripInactifs.Name = "ContextMenuStripInactifs"
        ContextMenuStripInactifs.Size = New Size(260, 120)
        ' 
        ' SupprimerLaLigneInactiveToolStripMenuItem
        ' 
        SupprimerLaLigneInactiveToolStripMenuItem.Name = "SupprimerLaLigneInactiveToolStripMenuItem"
        SupprimerLaLigneInactiveToolStripMenuItem.Size = New Size(259, 38)
        SupprimerLaLigneInactiveToolStripMenuItem.Text = "Supprimer la ligne"
        ' ContextMenuStripLigne
        ' 
        ContextMenuStripLigne.ImageScalingSize = New Size(26, 26)
        ContextMenuStripLigne.Items.AddRange(New ToolStripItem() {AjouterUneLigneToolStripMenuItem, ModifierLesOptionsToolStripMenuItem, SeparateurOptionsToolStripMenuItem, CopierLaLigneToolStripMenuItem, CollerLaLigneToolStripMenuItem, SupprimerLesLignesToolStripMenuItem, SauterAujourdhuiToolStripMenuItem, CouperLaLigneToolStripMenuItem, AjouterAuBootToolStripMenuItem, MemeVolumeToolStripMenuItem, VolumeToolStripMenuItem})
        ContextMenuStripLigne.Name = "ContextMenuStripLigne"
        ContextMenuStripLigne.Size = New Size(452, 132)
        '
        ' ModifierLesOptionsToolStripMenuItem
        '
        AjouterUneLigneToolStripMenuItem.Name = "AjouterUneLigneToolStripMenuItem"
        AjouterUneLigneToolStripMenuItem.Size = New Size(451, 32)
        AjouterUneLigneToolStripMenuItem.Text = "Ajouter une ligne"
        ModifierLesOptionsToolStripMenuItem.Name = "ModifierLesOptionsToolStripMenuItem"
        ModifierLesOptionsToolStripMenuItem.Size = New Size(451, 32)
        ModifierLesOptionsToolStripMenuItem.Text = "Modifier les options de la tâche..."
        '
        ' ChangerDeFilmToolStripMenuItem
        '
        ChangerDeFilmToolStripMenuItem.Name = "ChangerDeFilmToolStripMenuItem"
        ChangerDeFilmToolStripMenuItem.Size = New Size(451, 32)
        ChangerDeFilmToolStripMenuItem.Text = "Changer de film"
        '
        ' ConvertirSansPubToolStripMenuItem
        '
        ConvertirSansPubToolStripMenuItem.Name = "ConvertirSansPubToolStripMenuItem"
        ConvertirSansPubToolStripMenuItem.Size = New Size(451, 32)
        ConvertirSansPubToolStripMenuItem.Text = "Convertir un fichier sans publicité..."
        '
        ' EnchainerToolStripMenuItem
        '
        EnchainerToolStripMenuItem.Name = "EnchainerToolStripMenuItem"
        EnchainerToolStripMenuItem.Size = New Size(451, 32)
        EnchainerToolStripMenuItem.Text = "Enchaîner avec la ligne précédente (sans attendre)"
        '
        ' SeparateurOptionsToolStripMenuItem
        '
        SeparateurOptionsToolStripMenuItem.Name = "SeparateurOptionsToolStripMenuItem"
        SeparateurOptionsToolStripMenuItem.Size = New Size(448, 6)
        '
        ' CopierLaLigneToolStripMenuItem
        ' 
        CopierLaLigneToolStripMenuItem.Name = "CopierLaLigneToolStripMenuItem"
        CopierLaLigneToolStripMenuItem.Size = New Size(451, 32)
        CopierLaLigneToolStripMenuItem.Text = "Copier la ligne"
        ' 
        ' CollerLaLigneToolStripMenuItem
        ' 
        CollerLaLigneToolStripMenuItem.Name = "CollerLaLigneToolStripMenuItem"
        CollerLaLigneToolStripMenuItem.Size = New Size(451, 32)
        CollerLaLigneToolStripMenuItem.Text = "Coller la ligne"
        ' 
        SupprimerLesLignesToolStripMenuItem.Name = "SupprimerLesLignesToolStripMenuItem"
        SupprimerLesLignesToolStripMenuItem.Size = New Size(451, 32)
        SupprimerLesLignesToolStripMenuItem.Text = "Supprimer la ligne"
        ' 
        ' SauterAujourdhuiToolStripMenuItem
        ' 
        SauterAujourdhuiToolStripMenuItem.Name = "SauterAujourdhuiToolStripMenuItem"
        SauterAujourdhuiToolStripMenuItem.Size = New Size(451, 32)
        SauterAujourdhuiToolStripMenuItem.Text = "Sauter cet évènement (prochain passage)"
        ' 
        ' CouperLaLigneToolStripMenuItem
        ' 
        CouperLaLigneToolStripMenuItem.Name = "CouperLaLigneToolStripMenuItem"
        CouperLaLigneToolStripMenuItem.Size = New Size(451, 32)
        CouperLaLigneToolStripMenuItem.Text = "Couper la ligne"
        ' 
        ' AjouterAuBootToolStripMenuItem
        ' 
        AjouterAuBootToolStripMenuItem.Name = "AjouterAuBootToolStripMenuItem"
        AjouterAuBootToolStripMenuItem.Size = New Size(451, 32)
        AjouterAuBootToolStripMenuItem.Text = "Mettre au BOOT"
        ' 
        ' MemeVolumeToolStripMenuItem
        ' 
        MemeVolumeToolStripMenuItem.Name = "MemeVolumeToolStripMenuItem"
        MemeVolumeToolStripMenuItem.Size = New Size(451, 32)
        MemeVolumeToolStripMenuItem.Text = "Même volume pour les lignes sélectionnées"
        ' 
        ' VolumeToolStripMenuItem
        ' 
        VolumeToolStripMenuItem.Name = "VolumeToolStripMenuItem"
        VolumeToolStripMenuItem.Size = New Size(451, 32)
        VolumeToolStripMenuItem.Text = "Volume"
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        Button6.BackgroundImage = CType(resources.GetObject("Button6.BackgroundImage"), Image)
        Button6.BackgroundImageLayout = ImageLayout.Zoom
        Button6.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button6.ForeColor = SystemColors.ControlText
        Button6.ImageAlign = ContentAlignment.TopCenter
        Button6.Location = New Point(18, 10)
        Button6.Margin = New Padding(3, 4, 3, 4)
        Button6.Name = "Button6"
        Button6.Size = New Size(52, 52)
        Button6.TabIndex = 1
        ToolTip1.SetToolTip(Button6, "Ajouter une ligne")
        Button6.UseVisualStyleBackColor = False
        ' 
        ' Button7
        ' 
        Button7.BackColor = Color.Red
        Button7.BackgroundImage = CType(resources.GetObject("Button7.BackgroundImage"), Image)
        Button7.BackgroundImageLayout = ImageLayout.Zoom
        Button7.Font = New Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button7.ForeColor = SystemColors.ControlText
        Button7.ImageAlign = ContentAlignment.TopCenter
        Button7.Location = New Point(78, 10)
        Button7.Margin = New Padding(3, 4, 3, 4)
        Button7.Name = "Button7"
        Button7.Size = New Size(52, 52)
        Button7.TabIndex = 3
        Button7.TextAlign = ContentAlignment.TopCenter
        ToolTip1.SetToolTip(Button7, "Supprimer une ligne")
        Button7.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Button3.Location = New Point(1370, 1238)
        Button3.Margin = New Padding(3, 4, 3, 4)
        Button3.Name = "Button3"
        Button3.Size = New Size(188, 44)
        Button3.TabIndex = 1
        Button3.Text = "OK"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Button4.Location = New Point(1170, 1238)
        Button4.Margin = New Padding(3, 4, 3, 4)
        Button4.Name = "Button4"
        Button4.Size = New Size(188, 44)
        Button4.TabIndex = 2
        Button4.Text = "Annuler"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' ToolTip1
        ' 
        ToolTip1.ToolTipIcon = ToolTipIcon.Info
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(24, 24)
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {HeureProchaineMinuteToolStripMenuItem, HeurePlus1MinuteToolStripMenuItem, HeureSuivanteToolStripMenuItem, ModifierHoraireSourceToolStripMenuItem, HoraireChabbatReglesToolStripMenuItem, HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem, Horaire1mnAvantEntréeDeShabbatToolStripMenuItem, HoraireSortieDeShabatToolStripMenuItem, LancerAuBOOTToolStripMenuItem, LancerAuSHUTDOWNToolStripMenuItem})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(448, 260)
        ' 
        ' HeureProchaineMinuteToolStripMenuItem
        ' 
        HeureProchaineMinuteToolStripMenuItem.Name = "HeureProchaineMinuteToolStripMenuItem"
        HeureProchaineMinuteToolStripMenuItem.Size = New Size(447, 32)
        HeureProchaineMinuteToolStripMenuItem.Text = "Heure maintenant"
        ' 
        ' HeurePlus1MinuteToolStripMenuItem
        ' 
        HeurePlus1MinuteToolStripMenuItem.Name = "HeurePlus1MinuteToolStripMenuItem"
        HeurePlus1MinuteToolStripMenuItem.Size = New Size(447, 32)
        HeurePlus1MinuteToolStripMenuItem.Text = "Heure maintenant + 1 minute"
        ' 
        ' HeureSuivanteToolStripMenuItem
        ' 
        HeureSuivanteToolStripMenuItem.Name = "HeureSuivanteToolStripMenuItem"
        HeureSuivanteToolStripMenuItem.Size = New Size(447, 32)
        HeureSuivanteToolStripMenuItem.Text = "Horaire à la suite"
        ' 
        ' HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem
        ' 
        HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem.Name = "HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem"
        HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem.Size = New Size(447, 32)
        HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem.Text = "Heure arrondi au 5 minute les plus proches"
        ' 
        ' ModifierHoraireSourceToolStripMenuItem
        ' 
        ModifierHoraireSourceToolStripMenuItem.Name = "ModifierHoraireSourceToolStripMenuItem"
        ModifierHoraireSourceToolStripMenuItem.Size = New Size(447, 32)
        ModifierHoraireSourceToolStripMenuItem.Text = "Modifier horaire source"
        ' 
        ' Horaire1mnAvantEntréeDeShabbatToolStripMenuItem
        ' 
        Horaire1mnAvantEntréeDeShabbatToolStripMenuItem.Name = "Horaire1mnAvantEntréeDeShabbatToolStripMenuItem"
        Horaire1mnAvantEntréeDeShabbatToolStripMenuItem.Size = New Size(447, 32)
        Horaire1mnAvantEntréeDeShabbatToolStripMenuItem.Text = "Horaire 1mn avant Entrée de Chabbat"
        ' 
        ' HoraireSortieDeShabatToolStripMenuItem
        ' 
        HoraireSortieDeShabatToolStripMenuItem.Name = "HoraireSortieDeShabatToolStripMenuItem"
        HoraireSortieDeShabatToolStripMenuItem.Size = New Size(447, 32)
        HoraireSortieDeShabatToolStripMenuItem.Text = "Horaire 1mn avant Sortie de Chabbat"
        '
        ' HoraireChabbatReglesToolStripMenuItem
        '
        HoraireChabbatReglesToolStripMenuItem.Name = "HoraireChabbatReglesToolStripMenuItem"
        HoraireChabbatReglesToolStripMenuItem.Size = New Size(447, 32)
        HoraireChabbatReglesToolStripMenuItem.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        HoraireChabbatReglesToolStripMenuItem.Text = "Heure paramétrée..."
        '
        ' LancerAuBOOTToolStripMenuItem
        ' 
        LancerAuBOOTToolStripMenuItem.Name = "LancerAuBOOTToolStripMenuItem"
        LancerAuBOOTToolStripMenuItem.Size = New Size(447, 32)
        LancerAuBOOTToolStripMenuItem.Text = "Lancer au BOOT"
        '
        ' LancerAuSHUTDOWNToolStripMenuItem
        '
        LancerAuSHUTDOWNToolStripMenuItem.Name = "LancerAuSHUTDOWNToolStripMenuItem"
        LancerAuSHUTDOWNToolStripMenuItem.Size = New Size(447, 32)
        LancerAuSHUTDOWNToolStripMenuItem.Text = "Lancer au SHUTDOWN (Ctrl + Quitter)"
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' ContextMenuStrip2
        ' 
        ContextMenuStrip2.ImageScalingSize = New Size(26, 26)
        ContextMenuStrip2.Items.AddRange(New ToolStripItem() {OptionToolStripMenuItem, CollerToolStripMenuItem})
        ContextMenuStrip2.Name = "ContextMenuStrip2"
        ContextMenuStrip2.Size = New Size(279, 100)
        ' 
        ' OptionToolStripMenuItem
        ' 
        OptionToolStripMenuItem.Name = "OptionToolStripMenuItem"
        OptionToolStripMenuItem.Size = New Size(278, 32)
        OptionToolStripMenuItem.Text = "Option Replay"
        ' 
        ' CollerToolStripMenuItem
        ' 
        CollerToolStripMenuItem.Name = "CollerToolStripMenuItem"
        CollerToolStripMenuItem.Size = New Size(278, 32)
        CollerToolStripMenuItem.Text = "Coller"
        ' 
        ' Button24
        ' 
        Button24.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Button24.Location = New Point(13, 1238)
        Button24.Margin = New Padding(3, 4, 3, 4)
        Button24.Name = "Button24"
        Button24.Size = New Size(210, 44)
        Button24.TabIndex = 4
        Button24.Text = "Quitter le programme"
        Button24.UseVisualStyleBackColor = True
        ' 
        ' DataGridViewTextBoxColumn1
        ' 
        DataGridViewTextBoxColumn1.Frozen = True
        DataGridViewTextBoxColumn1.HeaderText = "Action"
        DataGridViewTextBoxColumn1.MinimumWidth = 10
        DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        DataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn1.SortMode = DataGridViewColumnSortMode.NotSortable
        DataGridViewTextBoxColumn1.Width = 80
        ' 
        ' DataGridViewTextBoxColumn2
        ' 
        DataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle7
        DataGridViewTextBoxColumn2.Frozen = True
        DataGridViewTextBoxColumn2.HeaderText = "Volume"
        DataGridViewTextBoxColumn2.MaxInputLength = 3
        DataGridViewTextBoxColumn2.MinimumWidth = 10
        DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        DataGridViewTextBoxColumn2.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn2.Width = 50
        ' 
        ' DataGridViewTextBoxColumn3
        ' 
        DataGridViewTextBoxColumn3.Frozen = True
        DataGridViewTextBoxColumn3.HeaderText = "Type"
        DataGridViewTextBoxColumn3.MinimumWidth = 10
        DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        DataGridViewTextBoxColumn3.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn3.SortMode = DataGridViewColumnSortMode.NotSortable
        DataGridViewTextBoxColumn3.Width = 70
        ' 
        ' DataGridViewTextBoxColumn4
        ' 
        DataGridViewTextBoxColumn4.Frozen = True
        DataGridViewTextBoxColumn4.HeaderText = "Action"
        DataGridViewTextBoxColumn4.MinimumWidth = 10
        DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        DataGridViewTextBoxColumn4.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn4.Width = 305
        ' 
        ' DataGridViewTextBoxColumn5
        ' 
        DataGridViewTextBoxColumn5.Frozen = True
        DataGridViewTextBoxColumn5.HeaderText = "Play"
        DataGridViewTextBoxColumn5.MinimumWidth = 10
        DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        DataGridViewTextBoxColumn5.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn5.Width = 110
        ' 
        ' DataGridViewTextBoxColumn6
        ' 
        DataGridViewTextBoxColumn6.Frozen = True
        DataGridViewTextBoxColumn6.HeaderText = "Durée"
        DataGridViewTextBoxColumn6.MinimumWidth = 10
        DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        DataGridViewTextBoxColumn6.ReadOnly = True
        DataGridViewTextBoxColumn6.Width = 50
        ' 
        ' DataGridViewTextBoxColumn7
        ' 
        DataGridViewCellStyle8.NullValue = "100"
        DataGridViewTextBoxColumn7.DefaultCellStyle = DataGridViewCellStyle8
        DataGridViewTextBoxColumn7.Frozen = True
        DataGridViewTextBoxColumn7.HeaderText = "Volume"
        DataGridViewTextBoxColumn7.MinimumWidth = 10
        DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        DataGridViewTextBoxColumn7.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn7.Width = 50
        ' 
        ' DataGridViewTextBoxColumn8
        ' 
        DataGridViewTextBoxColumn8.Frozen = True
        DataGridViewTextBoxColumn8.HeaderText = "tri"
        DataGridViewTextBoxColumn8.MinimumWidth = 10
        DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        DataGridViewTextBoxColumn8.Visible = False
        DataGridViewTextBoxColumn8.Width = 200
        ' 
        ' DataGridViewTextBoxColumn9
        ' 
        DataGridViewTextBoxColumn9.Frozen = True
        DataGridViewTextBoxColumn9.HeaderText = "Action"
        DataGridViewTextBoxColumn9.MinimumWidth = 10
        DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        DataGridViewTextBoxColumn9.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn9.Visible = False
        DataGridViewTextBoxColumn9.Width = 305
        ' 
        ' CalendarColumn1
        ' 
        DataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle9.NullValue = Nothing
        CalendarColumn1.DefaultCellStyle = DataGridViewCellStyle9
        CalendarColumn1.HeaderText = "Heure"
        CalendarColumn1.MinimumWidth = 10
        CalendarColumn1.Name = "CalendarColumn1"
        CalendarColumn1.Resizable = DataGridViewTriState.True
        CalendarColumn1.SortMode = DataGridViewColumnSortMode.Automatic
        CalendarColumn1.Width = 50
        ' 
        ' DataGridViewTextBoxColumn10
        ' 
        DataGridViewTextBoxColumn10.Frozen = True
        DataGridViewTextBoxColumn10.HeaderText = "Durée"
        DataGridViewTextBoxColumn10.MinimumWidth = 10
        DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        DataGridViewTextBoxColumn10.ReadOnly = True
        DataGridViewTextBoxColumn10.Resizable = DataGridViewTriState.True
        DataGridViewTextBoxColumn10.Width = 50
        ' 
        ' DataGridViewTextBoxColumn11
        ' 
        DataGridViewTextBoxColumn11.Frozen = True
        DataGridViewTextBoxColumn11.HeaderText = "tri"
        DataGridViewTextBoxColumn11.MinimumWidth = 10
        DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        DataGridViewTextBoxColumn11.ReadOnly = True
        DataGridViewTextBoxColumn11.Visible = False
        DataGridViewTextBoxColumn11.Width = 200
        ' 
        ' DataGridViewTextBoxColumn12
        ' 
        DataGridViewTextBoxColumn12.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DataGridViewTextBoxColumn12.HeaderText = "tri"
        DataGridViewTextBoxColumn12.MinimumWidth = 2
        DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        DataGridViewTextBoxColumn12.Visible = False
        DataGridViewTextBoxColumn12.Width = 2
        ' 
        ' DataGridViewTextBoxColumn13
        ' 
        DataGridViewTextBoxColumn13.HeaderText = "Argument"
        DataGridViewTextBoxColumn13.MinimumWidth = 2
        DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        DataGridViewTextBoxColumn13.Visible = False
        DataGridViewTextBoxColumn13.Width = 2
        ' 
        ' CalendarColumn2
        ' 
        DataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle10.NullValue = Nothing
        CalendarColumn2.DefaultCellStyle = DataGridViewCellStyle10
        CalendarColumn2.HeaderText = "Heure"
        CalendarColumn2.MinimumWidth = 10
        CalendarColumn2.Name = "CalendarColumn2"
        CalendarColumn2.Resizable = DataGridViewTriState.True
        CalendarColumn2.SortMode = DataGridViewColumnSortMode.Automatic
        CalendarColumn2.Width = 200
        ' 
        ' CalendarColumn3
        ' 
        DataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle11.NullValue = Nothing
        CalendarColumn3.DefaultCellStyle = DataGridViewCellStyle11
        CalendarColumn3.HeaderText = "Heure"
        CalendarColumn3.MinimumWidth = 10
        CalendarColumn3.Name = "CalendarColumn3"
        CalendarColumn3.Resizable = DataGridViewTriState.True
        CalendarColumn3.SortMode = DataGridViewColumnSortMode.Automatic
        CalendarColumn3.Width = 200
        ' 
        ' CalendarColumn4
        ' 
        DataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle12.NullValue = Nothing
        CalendarColumn4.DefaultCellStyle = DataGridViewCellStyle12
        CalendarColumn4.HeaderText = "Heure"
        CalendarColumn4.MinimumWidth = 10
        CalendarColumn4.Name = "CalendarColumn4"
        CalendarColumn4.Resizable = DataGridViewTriState.True
        CalendarColumn4.SortMode = DataGridViewColumnSortMode.Automatic
        CalendarColumn4.Width = 200
        ' 
        ' CalendarColumn5
        ' 
        DataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle13.NullValue = Nothing
        CalendarColumn5.DefaultCellStyle = DataGridViewCellStyle13
        CalendarColumn5.HeaderText = "Heure"
        CalendarColumn5.MinimumWidth = 10
        CalendarColumn5.Name = "CalendarColumn5"
        CalendarColumn5.Resizable = DataGridViewTriState.True
        CalendarColumn5.SortMode = DataGridViewColumnSortMode.Automatic
        CalendarColumn5.Width = 200
        ' 
        ' CalendarColumn6
        ' 
        DataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle14.NullValue = Nothing
        CalendarColumn6.DefaultCellStyle = DataGridViewCellStyle14
        CalendarColumn6.HeaderText = "Heure"
        CalendarColumn6.MinimumWidth = 10
        CalendarColumn6.Name = "CalendarColumn6"
        CalendarColumn6.Resizable = DataGridViewTriState.True
        CalendarColumn6.SortMode = DataGridViewColumnSortMode.Automatic
        CalendarColumn6.Width = 200
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = Button4
        ClientSize = New Size(1586, 1309)
        Controls.Add(LabelHeureFixe)
        Controls.Add(Button20)
        Controls.Add(Button24)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(TabControl1)
        Margin = New Padding(3, 4, 3, 4)
        Name = "Form4"
        Text = "Option"
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        PanelSourceLieu.ResumeLayout(False)
        PanelSourceLieu.PerformLayout()
        CType(TrackBar6, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar5, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBarTailleLegende, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBarTailleBandes, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        CType(TrackBar11, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar4, ComponentModel.ISupportInitialize).EndInit()
        TabPage4.ResumeLayout(False)
        TabPage4.PerformLayout()
        CType(TrackBar12, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar10, ComponentModel.ISupportInitialize).EndInit()
        GroupBox9.ResumeLayout(False)
        GroupBox9.PerformLayout()
        GroupBoxDeezer.ResumeLayout(False)
        GroupBoxDeezer.PerformLayout()
        CType(TrackBarVolumeDeezer, ComponentModel.ISupportInitialize).EndInit()
        GroupBoxPochette.ResumeLayout(False)
        GroupBoxPochette.PerformLayout()
        CType(TrackBarDeezerCarte, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericDeezerCarteSecondes, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar9, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar7, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar3, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar2, ComponentModel.ISupportInitialize).EndInit()
        CType(TrackBar1, ComponentModel.ISupportInitialize).EndInit()
        TabPage6.ResumeLayout(False)
        GroupBox12.ResumeLayout(False)
        GroupBox12.PerformLayout()
        GroupBox11.ResumeLayout(False)
        GroupBox11.PerformLayout()
        GroupBox10.ResumeLayout(False)
        GroupBox10.PerformLayout()
        GroupBox8.ResumeLayout(False)
        GroupBox8.PerformLayout()
        GroupBox7.ResumeLayout(False)
        GroupBox7.PerformLayout()
        GroupBox6.ResumeLayout(False)
        GroupBox6.PerformLayout()
        GroupBox5.ResumeLayout(False)
        GroupBox5.PerformLayout()
        CType(TrackBarTailleMontre, ComponentModel.ISupportInitialize).EndInit()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(TrackBar8, ComponentModel.ISupportInitialize).EndInit()
        TabPage5.ResumeLayout(False)
        TabPage5.PerformLayout()
        ContextMenuStrip3.ResumeLayout(False)
        CType(DataGridView2, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridViewTuya, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ContextMenuStripLigne.ResumeLayout(False)
        ContextMenuStrip1.ResumeLayout(False)
        ContextMenuStrip2.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents Source As System.Windows.Forms.ColumnHeader
    Friend WithEvents NBphotos As System.Windows.Forms.ColumnHeader
    Friend WithEvents NBvideos As System.Windows.Forms.ColumnHeader
    Friend WithEvents NBmusic As System.Windows.Forms.ColumnHeader
    Friend WithEvents MenuSources As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents CocherSelectionToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DecocherSelectionToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SeparateurSources1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents PhotosNonToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PhotosOuiToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents VideosNonToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents VideosOuiToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MusiqueNonToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MusiqueOuiToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SeparateurSources2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents SupprimerSelectionToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LabelAideSources As System.Windows.Forms.Label
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage5 As System.Windows.Forms.TabPage
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents CheckBox2 As System.Windows.Forms.CheckBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents CheckBox3 As System.Windows.Forms.CheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents CheckBox4 As System.Windows.Forms.CheckBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents CheckBox5 As System.Windows.Forms.CheckBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents CheckBox6 As System.Windows.Forms.CheckBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Button7 As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents CalendarColumn1 As slide.CalendarColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CalendarColumn2 As slide.CalendarColumn
    Friend WithEvents CalendarColumn3 As slide.CalendarColumn
    Friend WithEvents CalendarColumn4 As slide.CalendarColumn
    Friend WithEvents CalendarColumn5 As slide.CalendarColumn
    Friend WithEvents CalendarColumn6 As slide.CalendarColumn
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Button9 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Button11 As Button
    Friend WithEvents Button10 As Button
    Friend WithEvents Button12 As Button
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Button13 As Button
    Friend WithEvents Button14 As Button
    Friend WithEvents Label13 As Label
    Friend WithEvents LabelTableauTuya As Label
    Friend WithEvents CheckBoxTuyaMarche As CheckBox
    Friend WithEvents LabelMinuteriePrincipale As Label
    Friend WithEvents CheckBoxPrincipaleMarche As CheckBox
    Friend WithEvents DataGridViewTuya As DataGridView
    Friend WithEvents BarreTableauA As Panel
    Friend WithEvents BarreTableauB As Panel
    Friend WithEvents ActifT As DataGridViewCheckBoxColumn
    Friend WithEvents JourT As DataGridViewComboBoxColumn
    Friend WithEvents HeureT As CalendarColumn
    Friend WithEvents TypeT As DataGridViewComboBoxColumn
    Friend WithEvents ActionT As DataGridViewTextBoxColumn
    Friend WithEvents PlayT As DataGridViewButtonColumn
    Friend WithEvents DuréeT As DataGridViewTextBoxColumn
    Friend WithEvents VolumeT As DataGridViewComboBoxColumn
    Friend WithEvents triT As DataGridViewTextBoxColumn
    Friend WithEvents ArgumentT As DataGridViewTextBoxColumn
    Friend WithEvents CopierInactifToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CollerInactifToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents TrackBar1 As TrackBar
    Friend WithEvents TrackBar3 As TrackBar
    Friend WithEvents TrackBar2 As TrackBar
    Friend WithEvents TrackBar4 As TrackBar
    Friend WithEvents TrackBar5 As TrackBar
    Friend WithEvents LabelTailleLegende As Label
    Friend WithEvents TrackBarTailleLegende As TrackBar
    Friend WithEvents LabelValeurTailleLegende As Label
    Friend WithEvents LabelCoinLegende As Label
    Friend WithEvents ComboBoxCoinLegende As ComboBox
    Friend WithEvents LabelPositionBandes As Label
    Friend WithEvents ComboBoxPositionBandes As ComboBox
    Friend WithEvents CheckBoxLegendeSousPip As CheckBox
    Friend WithEvents CheckBoxBandesActives As CheckBox
    Friend WithEvents LabelVersion As Label
    Friend WithEvents LabelVersionMinuterie As Label
    Friend WithEvents LabelTailleBandes As Label
    Friend WithEvents TrackBarTailleBandes As TrackBar
    Friend WithEvents LabelValeurTailleBandes As Label
    Friend WithEvents TrackBar6 As TrackBar
    Friend WithEvents CheckBox7 As CheckBox
    Friend WithEvents Label17 As Label
    Friend WithEvents CheckBox8 As CheckBox
    Friend WithEvents CheckBoxAfficheLieu As CheckBox
    Friend WithEvents PanelSourceLieu As Panel
    Friend WithEvents RadioLieuHorsLigne As RadioButton
    Friend WithEvents RadioLieuEnLigne As RadioButton
    Friend WithEvents Label19 As Label
    Friend WithEvents TrackBar7 As TrackBar
    Friend WithEvents TextBox11 As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents HeureProchaineMinuteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HeurePlus1MinuteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HeureArrondiAu5MinuteLesPlusProchesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HeureSuivanteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ModifierHoraireSourceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button15 As Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents TabPage6 As TabPage
    Friend WithEvents TextBox10 As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents CheckBox9 As CheckBox
    Friend WithEvents Label22 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label24 As Label
    Friend WithEvents TrackBar8 As TrackBar
    Friend WithEvents TextBox12 As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label25 As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents Button16 As Button
    Friend WithEvents ButtonRadioSuivante As Button
    Friend WithEvents ButtonVerifierRadios As Button
    Friend WithEvents ButtonRadioOrdre As Button
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Button17 As Button
    Friend WithEvents TextBox13 As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Button19 As Button
    Friend WithEvents Button20 As Button
    Friend WithEvents TrackBar9 As TrackBar
    Friend WithEvents TextBox14 As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Inactif As DataGridViewCheckBoxColumn
    Friend WithEvents Jour2 As DataGridViewTextBoxColumn
    Friend WithEvents Heure2 As DataGridViewTextBoxColumn
    Friend WithEvents Type2 As DataGridViewTextBoxColumn
    Friend WithEvents Action2 As DataGridViewTextBoxColumn
    Friend WithEvents Play2 As DataGridViewTextBoxColumn
    Friend WithEvents Durée2 As DataGridViewTextBoxColumn
    Friend WithEvents Volume2 As DataGridViewTextBoxColumn
    Friend WithEvents tri2 As DataGridViewTextBoxColumn
    Friend WithEvents Argument2 As DataGridViewTextBoxColumn
    Friend WithEvents CheckBox11 As CheckBox
    Friend WithEvents Label30 As Label
    Friend WithEvents CheckBox12 As CheckBox
    Friend WithEvents Label31 As Label
    Friend WithEvents CheckBox13 As CheckBox
    Friend WithEvents ComboMontreVersion As ComboBox
    Friend WithEvents LabelTempTaille As Label
    Friend WithEvents TrackBarTempTaille As TrackBar
    Friend WithEvents LabelValeurTempTaille As Label
    Friend WithEvents LabelTempPosition As Label
    Friend WithEvents NumericTempPosition As NumericUpDown
    Friend WithEvents NumericTempPositionV As NumericUpDown
    Friend WithEvents LabelTempPositionV As Label
    Friend WithEvents CheckBoxTempAuto As CheckBox
    Friend WithEvents ButtonTempCouleur As Button
    Friend WithEvents ButtonTempOr As Button
    Friend WithEvents LabelTailleMontre As Label
    Friend WithEvents TrackBarTailleMontre As TrackBar
    Friend WithEvents LabelOpaciteMontre As Label
    Friend WithEvents TrackBarOpaciteMontre As TrackBar
    Friend WithEvents LabelValeurOpaciteMontre As Label
    Friend WithEvents LabelValeurTailleMontre As Label
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents TextBox15 As TextBox
    Friend WithEvents CheckBox15 As CheckBox
    Friend WithEvents LabelPosteDistribution As Label
    Friend WithEvents LabelNomPc As Label
    Friend WithEvents TextBoxPosteDistribution As TextBox
    Friend WithEvents Button21 As Button
    Friend WithEvents Button23 As Button
    Friend WithEvents Button22 As Button
    Friend WithEvents HoraireSortieDeShabatToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HoraireChabbatReglesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label34 As Label
    Friend WithEvents TextBox16 As TextBox
    Friend WithEvents Label35 As Label
    Friend WithEvents CheckBox17 As CheckBox
    Friend WithEvents Label37 As Label
    Friend WithEvents CheckBox18 As CheckBox
    Friend WithEvents Label38 As Label
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents OptionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button24 As Button
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents Label39 As Label
    Friend WithEvents CheckBox20 As CheckBox
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents RadioButton3 As CheckBox
    Friend WithEvents RadioButton4 As CheckBox
    Friend WithEvents LabelAlternance As Label
    Friend WithEvents NumericAlternance As NumericUpDown
    Friend WithEvents LabelAlternanceMin As Label
    Friend WithEvents CheckBox21 As CheckBox
    Friend WithEvents TrackBar10 As TrackBar
    Friend WithEvents TextBox17 As TextBox
    Friend WithEvents Label41 As Label
    Friend WithEvents TrackBar11 As TrackBar
    Friend WithEvents TextBox18 As TextBox
    Friend WithEvents Label43 As Label
    Friend WithEvents CheckBox16 As CheckBox
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents LabelPoliceBandes As Label
    Friend WithEvents CheckBoxReliefBandes As CheckBox
    Friend WithEvents CheckBoxInclinerMontre As CheckBox
    Friend WithEvents GroupBoxPhotosAffichage As GroupBox
    Friend WithEvents GroupBoxPhotosDurees As GroupBox
    Friend WithEvents GroupBoxPhotosLocalite As GroupBox
    Friend WithEvents GroupBoxPhotosHorloge As GroupBox
    Friend WithEvents GroupBoxPhotosAnimation As GroupBox
    Friend WithEvents GroupBoxVideosDuree As GroupBox
    Friend WithEvents GroupBoxVideosDossiers As GroupBox
    Friend WithEvents GroupBoxVideosAnimation As GroupBox
    Friend WithEvents GroupBoxVideosOptions As GroupBox
    Friend WithEvents GroupBoxAudioSon As GroupBox
    Friend WithEvents GroupBoxAudioVolumes As GroupBox
    Friend WithEvents GroupBoxAudioOptions As GroupBox
    Friend WithEvents LabelAngleMontre As Label
    Friend WithEvents NumericAngleMontre As NumericUpDown
    Friend WithEvents LabelDegresMontre As Label
    Friend WithEvents ComboBoxPoliceBandes As ComboBox
    Friend WithEvents CheckBox23 As CheckBox
    Friend WithEvents CheckBoxEcranDeVeille As CheckBox
    Friend WithEvents CheckBoxAnnonceMinuterie As CheckBox
    Friend WithEvents GroupBoxMeteo As GroupBox
    Friend WithEvents CheckBoxMeteoActif As CheckBox
    Friend WithEvents CheckBoxMeteoChabbat As CheckBox
    Friend WithEvents LabelMeteoVille As Label
    Friend WithEvents LabelMeteoDisposition As Label
    Friend WithEvents ComboBoxMeteoDisposition As ComboBox
    Friend WithEvents ListeMeteoVilles As CheckedListBox
    Friend WithEvents LabelMeteoRotation As Label
    Friend WithEvents CheckBoxMeteoJours As CheckBox
    Friend WithEvents NumericMeteoJours As NumericUpDown
    Friend WithEvents NumericMeteoRotation As NumericUpDown
    Friend WithEvents LabelMeteoPas As Label
    Friend WithEvents ComboBoxMeteoPas As ComboBox
    Friend WithEvents CheckBoxMeteoHeures As CheckBox
    Friend WithEvents NumericMeteoNombre As NumericUpDown
    Friend WithEvents LabelMeteoTaille As Label
    Friend WithEvents TrackBarMeteoTaille As TrackBar
    Friend WithEvents LabelMeteoTailleValeur As Label
    Friend WithEvents LabelMeteoTransparence As Label
    Friend WithEvents TrackBarMeteoTransparence As TrackBar
    Friend WithEvents LabelMeteoTransparenceValeur As Label
    Friend WithEvents CheckBoxMeteoTemporaire As CheckBox
    Friend WithEvents CheckBoxMeteoActuel As CheckBox
    Friend WithEvents CheckBoxMeteoMaintenant As CheckBox
    Friend WithEvents NumericMeteoTemporaire As NumericUpDown
    Friend WithEvents LabelMeteoTemporaire As Label
    Friend WithEvents ButtonMeteoPosition As Button
    Friend WithEvents ButtonChabbatPosition As Button
    Friend WithEvents GroupBox10 As GroupBox
    Friend WithEvents Button25 As Button
    Friend WithEvents CheckBox25 As CheckBox
    Friend WithEvents Label47 As Label
    Friend WithEvents Button26 As Button
    Friend WithEvents TextBox21 As TextBox
    Friend WithEvents Label48 As Label
    Friend WithEvents Button27 As Button
    Friend WithEvents LabelIptvNom As Label
    Friend WithEvents TextBoxIptvNom1 As TextBox
    Friend WithEvents TextBoxIptvNom2 As TextBox
    Friend WithEvents TextBoxIptvNom3 As TextBox
    Friend WithEvents TextBoxIptvUrl2 As TextBox
    Friend WithEvents TextBoxIptvUrl3 As TextBox
    Friend WithEvents ButtonIptvMaj2 As Button
    Friend WithEvents ButtonIptvMaj3 As Button
    Friend WithEvents ButtonIptvToutMaj As Button
    Friend WithEvents LabelIptvUtilisateur As Label
    Friend WithEvents LabelIptvMotDePasse As Label
    Friend WithEvents TextBoxIptvUtilisateur1 As TextBox
    Friend WithEvents TextBoxIptvUtilisateur2 As TextBox
    Friend WithEvents TextBoxIptvUtilisateur3 As TextBox
    Friend WithEvents TextBoxIptvMotDePasse1 As TextBox
    Friend WithEvents TextBoxIptvMotDePasse2 As TextBox
    Friend WithEvents TextBoxIptvMotDePasse3 As TextBox
    Friend WithEvents CheckBox26 As CheckBox
    Friend WithEvents Actif As DataGridViewCheckBoxColumn
    Friend WithEvents Jour As DataGridViewComboBoxColumn
    Friend WithEvents Heure As CalendarColumn
    Friend WithEvents Type As DataGridViewComboBoxColumn
    Friend WithEvents Action As DataGridViewTextBoxColumn
    Friend WithEvents Play As DataGridViewButtonColumn
    Friend WithEvents Durée As DataGridViewTextBoxColumn
    Friend WithEvents Volume As DataGridViewComboBoxColumn
    Friend WithEvents tri As DataGridViewTextBoxColumn
    Friend WithEvents Argument As DataGridViewTextBoxColumn
    Friend WithEvents LancerAuBOOTToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LancerAuSHUTDOWNToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Horaire1mnAvantEntréeDeShabbatToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip3 As ContextMenuStrip
    Friend WithEvents StreamTestToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RadioButton5 As RadioButton
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents CheckBox27 As CheckBox
    Friend WithEvents ButtonYomTov As Button
    Friend WithEvents Button29 As Button
    Friend WithEvents Button28 As Button
    Friend WithEvents CollerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AjouterUneLigneToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStripLigne As ContextMenuStrip
    Friend WithEvents ContextMenuStripInactifs As ContextMenuStrip
    Friend WithEvents SupprimerLaLigneInactiveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ModifierLesOptionsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangerDeFilmToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConvertirSansPubToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnchainerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SeparateurOptionsToolStripMenuItem As ToolStripSeparator
    Friend WithEvents CopierLaLigneToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CollerLaLigneToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MemeVolumeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AjouterAuBootToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SupprimerLesLignesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SauterAujourdhuiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CouperLaLigneToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VolumeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupBox11 As GroupBox
    Friend WithEvents TabPageTuya As TabPage
    Friend WithEvents TabPageBlink As TabPage
    Friend WithEvents GroupBoxDejaVu As GroupBox
    Friend WithEvents LabelDejaVuPhotos As Label
    Friend WithEvents ProgressBarDejaVuPhotos As ProgressBar
    Friend WithEvents LabelDejaVuVideos As Label
    Friend WithEvents ProgressBarDejaVuVideos As ProgressBar
    Friend WithEvents TimerDejaVu As Timer
    Friend WithEvents ButtonMinuteries As Button
    Friend WithEvents LabelHeureFixe As Label
    Friend WithEvents TimerHeureFixe As Timer
    Friend WithEvents PanneauBlinkCompte1 As PanneauBlinkCompte
    Friend WithEvents PanneauBlinkAuto1 As PanneauBlinkAuto
    Friend WithEvents GroupBoxBlink As GroupBox
    Friend WithEvents GroupBoxCameraIp As GroupBox
    Friend WithEvents PanneauCameraIp1 As PanneauCameraIp
    Friend WithEvents Label51 As Label
    Friend WithEvents TextBox24 As TextBox
    Friend WithEvents TrackBar12 As TrackBar
    Friend WithEvents TextBox25 As TextBox
    Friend WithEvents Label52 As Label
    Friend WithEvents CheckBox28 As CheckBox
    Friend WithEvents Label53 As Label
    Friend WithEvents LabelLisserSon As Label
    Friend WithEvents CheckBoxLisserSon As CheckBox
    Friend WithEvents CheckBoxRelanceNuit As CheckBox
    Friend WithEvents CheckBoxGardien As CheckBox
    Friend WithEvents CheckBoxAnimerPhotos As CheckBox
    Friend WithEvents LabelAnimerVideos As Label
    Friend WithEvents CheckBoxAnimerVideos As CheckBox
    Friend WithEvents LabelAnimationVideo As Label
    Friend WithEvents ComboBoxAnimationVideo As ComboBox
    Friend WithEvents LabelAnimationVideoMouvement As Label
    Friend WithEvents ComboBoxAnimationVideoMouvement As ComboBox
    Friend WithEvents LabelAnimationArrivee As Label
    Friend WithEvents ComboBoxAnimationArrivee As ComboBox
    Friend WithEvents LabelAnimationMouvement As Label
    Friend WithEvents ComboBoxAnimationMouvement As ComboBox
    Friend WithEvents LabelAnimationPhotoForce As Label
    Friend WithEvents ComboBoxAnimationPhotoForce As ComboBox
    Friend WithEvents LabelAnimationVideoForce As Label
    Friend WithEvents ComboBoxAnimationVideoForce As ComboBox
    Friend WithEvents LabelAnimationPhotoCouleurs As Label
    Friend WithEvents ComboBoxAnimationPhotoCouleurs As ComboBox
    Friend WithEvents LabelAnimationVideoCouleurs As Label
    Friend WithEvents ComboBoxAnimationVideoCouleurs As ComboBox
    Friend WithEvents LabelAnimationVideoBandes As Label
    Friend WithEvents ComboBoxAnimationVideoBandes As ComboBox
    Friend WithEvents CheckBoxFondFlouVideo As CheckBox
    Friend WithEvents ButtonHasardPhotos As Button
    Friend WithEvents ButtonHasardVideos As Button
    Friend WithEvents ComboBoxRelanceNuit As ComboBox
    Friend WithEvents LabelRelanceNuit As Label
    Friend WithEvents ComboBoxRelanceFrequence As ComboBox
    Friend WithEvents CheckBoxMajHeure As CheckBox
    Friend WithEvents DateTimePickerMajHeure As DateTimePicker
    Friend WithEvents ButtonRazLissage As Button
    Friend WithEvents CheckBox29 As CheckBox
    Friend WithEvents LabelAlbumNombre As Label
    Friend WithEvents NumericAlbumNombre As NumericUpDown
    Friend WithEvents CheckBoxAlbumAleatoire As CheckBox
    Friend WithEvents Label54 As Label
    Friend WithEvents RadioButton6 As CheckBox
    Friend WithEvents GroupBoxDeezer As GroupBox
    Friend WithEvents GroupBoxPochette As GroupBox
    Friend WithEvents CheckBoxDeezerInterne As CheckBox
    Friend WithEvents LabelDeezerLogin As Label
    Friend WithEvents TextBoxDeezerLogin As TextBox
    Friend WithEvents LabelDeezerMotDePasse As Label
    Friend WithEvents TextBoxDeezerMotDePasse As TextBox
    Friend WithEvents ButtonDeezerOuvrir As Button
    Friend WithEvents LabelDeezerAide As Label
    Friend WithEvents LabelVolumeDeezer As Label
    Friend WithEvents TextBoxVolumeDeezer As TextBox
    Friend WithEvents TrackBarVolumeDeezer As TrackBar
    Friend WithEvents LabelDeezerPlaylist As Label
    Friend WithEvents TextBoxDeezerPlaylist As TextBox
    Friend WithEvents CheckBoxDeezerPlaylistOK As CheckBox
    Friend WithEvents CheckBoxDeezerCarte As CheckBox
    Friend WithEvents CheckBoxDeezerIconeSource As CheckBox
    Friend WithEvents LabelDeezerIconeTaille As Label
    Friend WithEvents TrackBarDeezerIcone As TrackBar
    Friend WithEvents LabelValeurDeezerIcone As Label
    Friend WithEvents ControlTuya1 As ControlTuya
    Friend WithEvents LabelDeezerCartePlace As Label
    Friend WithEvents ComboBoxDeezerCarteCoin As ComboBox
    Friend WithEvents LabelDeezerCarteTaille As Label
    Friend WithEvents LabelValeurDeezerCarte As Label
    Friend WithEvents TrackBarDeezerCarte As TrackBar
    Friend WithEvents LabelDeezerCarteDuree As Label
    Friend WithEvents RadioDeezerCarteToujours As RadioButton
    Friend WithEvents RadioDeezerCarteDuree As RadioButton
    Friend WithEvents NumericDeezerCarteSecondes As NumericUpDown
    Friend WithEvents LabelDeezerCarteSecondes As Label
    Friend WithEvents CheckBox30 As CheckBox
    Friend WithEvents GroupBox12 As GroupBox
    Friend WithEvents Label57 As Label
    Friend WithEvents TextBox26 As TextBox
    Friend WithEvents Label56 As Label
    Friend WithEvents CheckBox31 As CheckBox
    Friend WithEvents Label58 As Label
    Friend WithEvents TextBox27 As TextBox
    Friend WithEvents TextBox28 As TextBox
    Friend WithEvents CheckBox32 As CheckBox
    Friend WithEvents Button30 As Button
    Friend WithEvents Button32 As Button
    Friend WithEvents CheckBox10 As CheckBox
    Friend WithEvents Button31 As Button
    Friend WithEvents LabelPartiePhotos1 As Label
    Friend WithEvents LabelPartiePhotos2 As Label
    Friend WithEvents LabelPartiePhotos3 As Label
    Friend WithEvents LabelPartiePhotos4 As Label
    Friend WithEvents LabelPartieVideos1 As Label
    Friend WithEvents LabelPartieVideos2 As Label
    Friend WithEvents LabelPartieVideos3 As Label
    Friend WithEvents LabelPartieVideos4 As Label
    Friend WithEvents LabelPartieAudio1 As Label
    Friend WithEvents LabelPartieAudio2 As Label
    Friend WithEvents LabelPartieAudio3 As Label
    Friend WithEvents CheckBoxThemePro As CheckBox
    Friend WithEvents BadgeLignesPrincipal As BadgeNombre
    Friend WithEvents BadgeLignesOptionnelle As BadgeNombre
    Friend WithEvents BadgeLignesInactifs As BadgeNombre
End Class
