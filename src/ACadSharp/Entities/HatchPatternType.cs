namespace ACadSharp.Entities
{
	/// <summary>
	/// Source of the hatch pattern definition (DXF group 76).
	/// </summary>
	public enum HatchPatternType
	{
		/// <summary>
		/// User-defined pattern.
		/// </summary>
		UserDefined = 0,
		/// <summary>
		/// Predefined pattern.
		/// </summary>
		Predefined = 1,
		/// <summary>
		/// Custom hatch pattern from a pattern file.
		/// </summary>
		Custom = 2,

		/// <summary>Legacy name for <see cref="UserDefined"/>.</summary>
		PatternFill = UserDefined,
		/// <summary>Legacy name for <see cref="Predefined"/>. Use <see cref="Hatch.IsSolid"/> to check for a solid fill.</summary>
		SolidFill = Predefined,
	}
}
