using ACadSharp.Attributes;
using CSMath;

namespace ACadSharp.Entities;

/// <summary>
/// The kind of a standard AutoCAD light entity.
/// </summary>
public enum LightType : short
{
	Distant = 1,
	Point = 2,
	Spot = 3,
}

/// <summary>
/// Attenuation mode for a point or spot light.
/// </summary>
public enum LightAttenuationType : short
{
	None = 0,
	InverseLinear = 1,
	InverseSquare = 2,
}

/// <summary>
/// Represents a standard DXF LIGHT entity.
/// </summary>
[DxfName(DxfFileToken.EntityLight)]
[DxfSubClass(DxfSubclassMarker.Light)]
public class Light : Entity
{
	[DxfCodeValue(90)]
	public int Version { get; set; }

	[DxfCodeValue(1)]
	public string Name { get; set; } = string.Empty;

	[DxfCodeValue(70)]
	public LightType Type { get; set; }

	[DxfCodeValue(290)]
	public bool IsOn { get; set; } = true;

	[DxfCodeValue(291)]
	public bool PlotGlyph { get; set; }

	[DxfCodeValue(40)]
	public double Intensity { get; set; } = 1.0;

	[DxfCodeValue(10, 20, 30)]
	public XYZ Position { get; set; }

	[DxfCodeValue(11, 21, 31)]
	public XYZ Target { get; set; }

	[DxfCodeValue(72)]
	public LightAttenuationType Attenuation { get; set; }

	[DxfCodeValue(292)]
	public bool UseAttenuationLimits { get; set; }

	[DxfCodeValue(41)]
	public double AttenuationStartLimit { get; set; }

	[DxfCodeValue(42)]
	public double AttenuationEndLimit { get; set; }

	[DxfCodeValue(DxfReferenceType.IsAngle, 50)]
	public double HotspotAngle { get; set; }

	[DxfCodeValue(DxfReferenceType.IsAngle, 51)]
	public double FalloffAngle { get; set; }

	[DxfCodeValue(293)]
	public bool CastShadows { get; set; }

	[DxfCodeValue(73)]
	public short ShadowType { get; set; }

	[DxfCodeValue(91)]
	public int ShadowMapSize { get; set; }

	[DxfCodeValue(280)]
	public short ShadowMapSoftness { get; set; }

	public override string ObjectName => DxfFileToken.EntityLight;

	public override ObjectType ObjectType => ObjectType.UNLISTED;

	public override string SubclassMarker => DxfSubclassMarker.Light;

	public override void ApplyTransform(Transform transform)
	{
		this.Position = transform.ApplyTransform(this.Position);
		this.Target = transform.ApplyTransform(this.Target);
	}

	public override BoundingBox GetBoundingBox() => BoundingBox.Null;
}
