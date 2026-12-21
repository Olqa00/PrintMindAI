using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

internal sealed record DefectRule(string Cause, string Check, string Source)
{
    internal static DefectRule? Find(string category, bool pl) => category switch
    {
        nameof(DefectCategory.PoorBedAdhesion) => new(
            pl ? "Pierwsza warstwa może być drukowana zbyt szybko dla tej powierzchni." : "First layer speed may exceed the surface profile.",
            pl ? "Porównaj prędkość pierwszej warstwy i kalibrację stołu z profilem drukarki." : "Check first-layer speed and bed calibration against the printer profile.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/not-sticking-to-the-bed/"),
        nameof(DefectCategory.UnderExtrusion) => new(
            pl ? "Średnica filamentu w slicerze może być błędna." : "The slicer may assume the wrong filament diameter.",
            pl ? "Porównaj średnicę podaną na szpuli z profilem." : "Compare the spool diameter specification with the profile.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/under-extrusion/"),
        nameof(DefectCategory.OverExtrusion) => new(
            pl ? "Profil może podawać za dużo materiału." : "The profile may request excess material.",
            pl ? "Sprawdź mnożnik ekstruzji i średnicę w profilu filamentu." : "Compare the extrusion multiplier and diameter with the filament profile.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/over-extrusion/"),
        nameof(DefectCategory.Stringing) => new(
            pl ? "Wypływanie materiału podczas przejazdu może zostawiać nitki." : "Oozing during travel may leave strands.",
            pl ? "Sprawdź przejazdy i retrakcję w profilu materiału." : "Check travel paths and retraction against the material preset.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/stringing-or-oozing/"),
        nameof(DefectCategory.LayerShifting) => new(
            pl ? "Ruch może przekraczać możliwości układu napędowego." : "Motion limits may be exceeded.",
            pl ? "Porównaj ustawienia ruchu z profilem drukarki i zapisz oś przesunięcia." : "Compare motion settings with the printer preset and note the affected axis.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/layer-shifting/"),
        nameof(DefectCategory.LayerSeparation) => new(
            pl ? "Warstwy mogą słabo się łączyć przy wybranej wysokości." : "Layers may not bond at the selected height.",
            pl ? "Sprawdź dopuszczalną wysokość warstwy dla zamontowanej dyszy." : "Verify the allowed layer height for the installed nozzle.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/layer-separation-and-splitting/"),
        nameof(DefectCategory.SurfaceDefects) => new(
            pl ? "Miejscowe zgrubienia mogą pokrywać się z początkiem szwu." : "Localized bumps may coincide with seam starts.",
            pl ? "Porównaj położenie zgrubień ze szwem w podglądzie slicera." : "Compare bump locations with seam markers in the slicer preview.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/blobs-and-zits/"),
        nameof(DefectCategory.ZBanding) => new(
            pl ? "Cykliczne zmiany ekstruzji lub ruchu mogą powodować prążki." : "Periodic changes in extrusion or motion may leave bands.",
            pl ? "Zmierz odstępy prążków i porównaj je z wykresem temperatury." : "Measure band spacing and compare it with the temperature graph.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/lines-on-the-side-of-print/"),
        nameof(DefectCategory.Warping) => new(
            pl ? "Nierównomierny skurcz może unosić narożniki." : "Uneven contraction may lift corners.",
            pl ? "Sprawdź profile stołu i chłodzenia oraz powierzchnię styku." : "Check bed and cooling profiles and preview the contact area.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/warping/"),
        nameof(DefectCategory.Supports) => new(
            pl ? "Duża szczelina nad podporą może pogarszać spód modelu." : "A large support gap may leave a rough underside.",
            pl ? "Sprawdź w podglądzie warstwę kontaktową i odstęp pionowy podpór." : "Inspect the support interface and vertical gap in the preview.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/poor-surface-above-supports/"),
        nameof(DefectCategory.Bridging) => new(
            pl ? "Slicer mógł nie wykryć mostu." : "The slicer may have missed the bridge.",
            pl ? "Sprawdź ścieżki mostu i ich kierunek w podglądzie." : "Verify bridge paths and their direction in the preview.",
            "https://www.simplify3d.com/resources/print-quality-troubleshooting/poor-bridging/"),
        nameof(DefectCategory.ElephantFoot) => new(
            pl ? "Ściśnięcie pierwszej warstwy może poszerzyć podstawę." : "First-layer compression may widen the base.",
            pl ? "Porównaj szerokość podstawy i wyższych warstw oraz sprawdź kompensację pierwszej warstwy." : "Compare base and upper widths and check first-layer compensation.",
            "https://help.prusa3d.com/article/elephant-foot-compensation_114487"),
        _ => null
    };
}
