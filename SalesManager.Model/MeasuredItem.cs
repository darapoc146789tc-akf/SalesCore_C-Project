using System.ComponentModel;

namespace SalesManager.Model
{
    public abstract class MeasuredItem
    {
        [Browsable(false)] public string UnitOfMeasure { get; set; } = "Piece";
        [Browsable(false)] public string? ContentUnit { get; set; }
        [Browsable(false)] public int? UnitsPerPackage { get; set; }
        [Browsable(false)] public bool IsPackage => UnitOfMeasure is "Box" or "Pack";
        [Browsable(false)] public bool NeedsSetup => IsPackage && (UnitsPerPackage is not > 0 || ContentUnit == null);
        [Browsable(false)] public string SellingUnit => !IsPackage ? UnitOfMeasure : NeedsSetup
            ? $"{UnitOfMeasure} - setup required" : $"{UnitOfMeasure} of {Contents(1)}";

        protected abstract int UnitCount { get; }

        [DisplayName("Selling unit")]
        public string UnitLabel => !IsPackage || NeedsSetup ? SellingUnit : $"{SellingUnit} ({Contents(UnitCount)} total)";

        public string Contents(int quantity)
        {
            long total = (long)quantity * (UnitsPerPackage ?? 1);
            return $"{total:N0} {(ContentUnit ?? UnitOfMeasure).ToLowerInvariant()}{(total == 1 ? "" : "s")}";
        }
    }
}
