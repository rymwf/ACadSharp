using ACadSharp.Attributes;
using CSMath;
using CSMath.Extensions;
using CSUtilities.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ACadSharp.Entities;

public partial class HatchPattern
{
	public static HatchPattern Solid { get { return new HatchPattern("SOLID"); } }

	/// <summary>
	/// Description for this pattern.
	/// </summary>
	/// <remarks>
	/// The description is not saved in dxf or dwg files, its only used in the .pat files.
	/// </remarks>
	public string Description { get; set; }

	/// <summary>
	/// Gets or sets the collection of <see cref="Line"/> objects.
	/// </summary>
	/// <remarks>This property allows adding, removing, or modifying the lines in the collection. Changes to this
	/// collection directly affect the associated context.</remarks>
	[DxfCodeValue(DxfReferenceType.Count, 79)]
	public List<Line> Lines { get; set; } = new List<Line>();

	/// <summary>
	/// Name for this pattern.
	/// </summary>
	[DxfCodeValue(2)]
	public string Name { get; set; }

	/// <summary>
	/// Default constructor of a hatch pattern.
	/// </summary>
	/// <param name="name"></param>
	public HatchPattern(string name)
	{
		this.Name = name;
	}

	/// <summary>
	/// Load a collection of patterns from a .pat file.
	/// </summary>
	/// <param name="path"></param>
	/// <returns></returns>
	public static IEnumerable<HatchPattern> LoadFrom(string path)
	{
		List<HatchPattern> patterns = new List<HatchPattern>();
		HatchPattern current = null;
		int lineNumber = 0;

		foreach (string record in File.ReadLines(path))
		{
			lineNumber++;
			int comment = record.IndexOf(';');
			string line = (comment < 0 ? record : record.Substring(0, comment)).Trim();
			if (line.Length == 0)
				continue;

			if (line[0] == '*')
			{
				int comma = line.IndexOf(',');
				int nameEnd = comma < 0 ? line.Length : comma;
				string name = line.Substring(1, nameEnd - 1).Trim();
				if (name.Length == 0)
					throw new FormatException($"PAT line {lineNumber}: pattern name is empty.");
				current = new HatchPattern(name) { Description = comma < 0 ? null : line.Substring(comma + 1).Trim() };
				patterns.Add(current);
				continue;
			}

			string[] data = line.Split(',');
			if (current == null || data.Length < 5)
				throw new FormatException($"PAT line {lineNumber}: expected a pattern header followed by angle, origin, and offsets.");

			double Number(int column)
			{
				if (!double.TryParse(data[column], NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
					double.IsInfinity(value) || double.IsNaN(value))
					throw new FormatException($"PAT line {lineNumber}: invalid number in column {column + 1}.");
				return value;
			}

			Line definition = new Line
			{
				Angle = MathHelper.DegToRad(Number(0)),
				BasePoint = new XY(Number(1), Number(2))
			};
			// PAT delta-x and delta-y are relative to the line; DXF stores an OCS vector.
			double shift = Number(3);
			double spacing = Number(4);
			double cos = Math.Cos(definition.Angle);
			double sin = Math.Sin(definition.Angle);
			definition.Offset = new XY(shift * cos - spacing * sin, shift * sin + spacing * cos);
			for (int i = 5; i < data.Length; i++)
				definition.DashLengths.Add(Number(i));
			current.Lines.Add(definition);
		}

		return patterns;
	}

	/// <summary>
	/// Write a pattern or a collection of patterns into a .pat file.
	/// </summary>
	/// <param name="filename"></param>
	/// <param name="patterns"></param>
	public static void SavePatterns(string filename, params HatchPattern[] patterns)
	{
		using StreamWriter writer = File.CreateText(filename);

		foreach (HatchPattern p in patterns)
		{
			writer.Write($"*{p.Name}");

			if (!p.Description.IsNullOrEmpty())
			{
				writer.Write($",{p.Description}");
			}

			writer.WriteLine();

			foreach (Line line in p.Lines)
			{
				StringBuilder sb = new StringBuilder();

				double angle = MathHelper.DegToRad(line.Angle);
				double cos = Math.Cos(0.0 - line.Angle);
				double sin = Math.Sin(0.0 - line.Angle);

				var v = new XY(line.Offset.X * cos - line.Offset.Y * sin, line.Offset.X * sin + line.Offset.Y * cos);

				sb.Append(angle.ToString(CultureInfo.InvariantCulture));
				sb.Append(",");
				sb.Append(line.BasePoint.ToString(CultureInfo.InvariantCulture));
				sb.Append(",");
				sb.Append(v.ToString(CultureInfo.InvariantCulture));

				if (line.DashLengths.Count > 0)
				{
					sb.Append(",");
					sb.Append(line.DashLengths[0].ToString(CultureInfo.InvariantCulture));
					for (int i = 1; i < line.DashLengths.Count; i++)
					{
						sb.Append(",");
						sb.Append(line.DashLengths[i].ToString(CultureInfo.InvariantCulture));
					}
				}

				writer.WriteLine(sb.ToString());
			}
		}
	}

	/// <summary>
	/// Clones the current pattern.
	/// </summary>
	/// <returns></returns>
	public HatchPattern Clone()
	{
		HatchPattern clone = (HatchPattern)this.MemberwiseClone();

		clone.Lines = new List<Line>();
		foreach (var item in this.Lines)
		{
			clone.Lines.Add(item.Clone());
		}

		return clone;
	}

	/// <inheritdoc/>
	public override string ToString()
	{
		return $"{this.Name}";
	}

	/// <summary>
	/// Update the pattern geometry with a translation, rotation and scale.
	/// </summary>
	/// <param name="translation"></param>
	/// <param name="rotation"></param>
	/// <param name="scale"></param>
	public void Update(XY translation, double rotation, double scale)
	{
		var tr = Transform.CreateTranslation(translation.Convert<XYZ>());
		var sc = Transform.CreateScaling(new XYZ(scale));
		var rot = Transform.CreateRotation(XYZ.AxisZ, rotation);

		var transform = new Transform(tr.Matrix * sc.Matrix * rot.Matrix);

		foreach (var line in Lines)
		{
			line.Angle += rotation;
			line.BasePoint = transform.ApplyTransform(line.BasePoint.Convert<XYZ>()).Convert<XY>();
			line.Offset = transform.ApplyTransform(line.Offset.Convert<XYZ>()).Convert<XY>();
			line.DashLengths = line.DashLengths.Select(d => d * scale).ToList();
		}
	}
}
