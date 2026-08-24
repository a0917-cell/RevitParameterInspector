using Autodesk.Revit.DB;

namespace RevitParameterInspector.Revit.Compatibility;

/// <summary>
/// Single seam for Revit-version differences (HANDOFF Section 7).
///
/// Revit 2024 widened ElementId storage to 64-bit and added <c>ElementId.Value</c> plus the
/// <c>ElementId(long)</c> constructor; 2023 has only <c>IntegerValue</c> and
/// <c>ElementId(int)</c>. Everything else this add-in touches (GetGroupTypeId, GetDataType,
/// GetUnitTypeId, LabelUtils.GetLabelForGroup) already exists in 2023, so that pair is the
/// whole 2023 delta. Future version-specific quirks belong here rather than scattered across
/// readers/builders.
/// </summary>
public static class RevitCompatibility
{
#if REVIT2023
    // int widens to long implicitly; ids stay in int range on 2023 by construction.
    public static long GetIdValue(ElementId id) => id.IntegerValue;

    public static ElementId CreateElementId(long value) => new((int)value);
#else
    public static long GetIdValue(ElementId id) => id.Value;

    public static ElementId CreateElementId(long value) => new(value);
#endif
}
