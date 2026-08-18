using System.ComponentModel;

namespace CreditRewards.UI.Helpers;

/// <summary>
/// Provides responsive/relative sizing based on window dimensions.
/// All sizes scale proportionally to window size, clamped between min and max values.
/// Reference design size: 900w x 700h.
/// </summary>
public class ResponsiveHelper : INotifyPropertyChanged
{
    private double _width = 900;
    private double _height = 700;

    // Reference design dimensions
    private const double RefW = 900.0;
    private const double RefH = 700.0;

    /// <summary>
    /// Call this from OnSizeAllocated to recalculate all responsive sizes.
    /// </summary>
    public void Update(double width, double height)
    {
        if (width <= 0 || height <= 0) return;
        _width = width;
        _height = height;
        // Notify all properties changed at once
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    // ── Scaling helpers ──────────────────────────────────────
    // Sc  = scale by BOTH width & height (min of both ratios) — for square elements
    // ScW = scale by width only — for fonts and horizontal sizes
    // ScH = scale by height only — for vertical sizes

    private double Sc(double design, double min, double max) =>
        Math.Clamp(design * Math.Min(_width / RefW, _height / RefH), min, max);

    private double ScW(double design, double min, double max) =>
        Math.Clamp(design * (_width / RefW), min, max);

    private double ScH(double design, double min, double max) =>
        Math.Clamp(design * (_height / RefH), min, max);

    // ══════════════════════════════════════════════════════════
    //  LOGIN PAGE
    // ══════════════════════════════════════════════════════════

    /// <summary>App logo size (design: 120, range: 80–180)</summary>
    public double LogoSize => Sc(120, 80, 180);

    /// <summary>App title "Credit Reward" (design: 32)</summary>
    public double TitleFont => ScW(32, 26, 42);

    /// <summary>Subtitle text (design: 14)</summary>
    public double SubtitleFont => ScW(14, 14, 18);

    /// <summary>Login button height (design: 54)</summary>
    public double LoginButtonHeight => ScH(54, 48, 66);

    /// <summary>Login button text font (design: 15)</summary>
    public double LoginButtonFont => ScW(15, 15, 18);

    /// <summary>Google icon inside login button (design: 20)</summary>
    public double GoogleIconSize => Sc(20, 20, 26);

    /// <summary>Margin for login button to create spacing (design: 40 top, range: 24–60)</summary>
    public Thickness LoginButtonMargin => new Thickness(30, ScH(0, 0, 0), 30, ScH(60, 40, 80));

    // ══════════════════════════════════════════════════════════
    //  DASHBOARD PAGE
    // ══════════════════════════════════════════════════════════

    /// <summary>"Credit Rewards" header (design: 24)</summary>
    public double HeaderFont => ScW(24, 22, 30);

    /// <summary>Small logo next to title (design: 30)</summary>
    public double LogoSmall => Sc(30, 26, 38);

    /// <summary>"Optimize Your Rewards" subheader (design: 20)</summary>
    public double SubHeaderFont => ScW(16, 15, 22);

    /// <summary>"Your Credit Cards" section title (design: 20)</summary>
    public double SectionTitleFont => ScW(16, 16, 22);

    /// <summary>Credit card exact ratio width</summary>
    public double CardWidth => _width < 600 ? _width - 40 : ScW(340, 300, 420);

    /// <summary>Credit card height based on 1.75 ratio</summary>
    public double CardHeight => CardWidth / 1.75;

    /// <summary>Card name like "Amazon Pay ICICI" (design: 16)</summary>
    public double CardTitleFont => ScW(20, 18, 28);

    /// <summary>Bank name subtitle (design: 13)</summary>
    public double CardSubtitleFont => ScW(16, 15, 20);

    /// <summary>Category label "Shopping", "Movies" (design: 13)</summary>
    public double CategoryLabelFont => ScW(13, 13, 16);

    /// <summary>Category card square size</summary>
    public double CategoryCardSize => Sc(85, 75, 110);

    /// <summary>Category emoji (design: 24)</summary>
    public double EmojiFont => Sc(24, 22, 32);

    /// <summary>Top-right icon buttons (design: 36)</summary>
    public double IconButtonSize => Sc(36, 42, 46);

    /// <summary>Icon button inner font (design: 14)</summary>
    public double IconButtonFont => Sc(14, 18, 22);

    /// <summary>Credit card icon circle (design: 40)</summary>
    public double CardIconSize => Sc(40, 38, 52);

    /// <summary>Credit card emoji font (design: 18)</summary>
    public double CardIconFont => Sc(18, 18, 24);

    /// <summary>Small card icon circle size</summary>
    public double CardSmallIconSize => Sc(26, 24, 32);

    /// <summary>Small card icon emoji size</summary>
    public double CardSmallIconFont => Sc(14, 14, 18);

    /// <summary>Small icon button size for eye icon</summary>
    public double IconButtonSmallSize => Sc(36, 36, 44);

    /// <summary>Eye icon emoji size</summary>
    public double EyeIconFont => Sc(20, 20, 24);

    /// <summary>Delete button size (design: 28)</summary>
    public double DeleteButtonSize => Sc(36, 36, 44);

    /// <summary>Delete icon font (design: 13)</summary>
    public double DeleteFont => Sc(20, 20, 24);

    /// <summary>Floating Action Button (design: 56)</summary>
    public double FabSize => Sc(56, 56, 72);

    /// <summary>FAB "+" icon font (design: 26)</summary>
    public double FabFont => Sc(26, 28, 34);

    // ══════════════════════════════════════════════════════════
    //  ADD CARDS OVERLAY (embedded in Dashboard)
    // ══════════════════════════════════════════════════════════

    /// <summary>Add Card Dialog Width</summary>
    public double AddCardWidth => _width < 600 ? _width - 40 : 500;

    /// <summary>"Add New Card" title (design: 24)</summary>
    public double DialogTitleFont => ScW(24, 20, 30);

    /// <summary>Picker font size (design: 15)</summary>
    public double PickerFont => ScW(15, 14, 18);

    /// <summary>Button text font (design: 14)</summary>
    public double ButtonFont => ScW(14, 14, 17);

    /// <summary>Action button height (design: 44)</summary>
    public double ButtonHeight => ScH(44, 44, 54);

    /// <summary>Refresh button height (design: 46)</summary>
    public double RefreshButtonHeight => ScH(46, 46, 56);

    // ── INotifyPropertyChanged ───────────────────────────────

    public event PropertyChangedEventHandler? PropertyChanged;
}
