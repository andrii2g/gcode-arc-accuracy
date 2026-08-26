namespace GCodeArcAccuracyAuditor.Reporting.Svg;

public readonly record struct SvgScale(double DomainMinimum, double DomainMaximum, double RangeMinimum, double RangeMaximum)
{
    public double Map(double value)
    {
        if (Math.Abs(DomainMaximum - DomainMinimum) <= double.Epsilon)
        {
            return (RangeMinimum + RangeMaximum) / 2;
        }

        double fraction = (value - DomainMinimum) / (DomainMaximum - DomainMinimum);
        return RangeMinimum + (fraction * (RangeMaximum - RangeMinimum));
    }
}
