using ACadSharp.Entities;
using ACadSharp.IO;
using CSMath;
using System;
using System.IO;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace ACadSharp.Tests.IO.DXF;

public class DxfWriterSingleObjectTests : WriterSingleObjectTests
{
	public DxfWriterSingleObjectTests(ITestOutputHelper output) : base(output) { }

	[Theory()]
	[MemberData(nameof(Data))]
	public void WriteCasesAC1015(SingleCaseGenerator data)
	{
		this.writeDxfFile(data, ACadVersion.AC1015);
	}

	[Theory()]
	[MemberData(nameof(Data))]
	public void WriteCasesAC1018(SingleCaseGenerator data)
	{
		this.writeDxfFile(data, ACadVersion.AC1018);
	}

	[Theory()]
	[MemberData(nameof(Data))]
	public void WriteCasesAC1021(SingleCaseGenerator data)
	{
		this.writeDxfFile(data, ACadVersion.AC1021);
	}

	[Theory()]
	[MemberData(nameof(Data))]
	public void WriteCasesAC1024(SingleCaseGenerator data)
	{
		this.writeDxfFile(data, ACadVersion.AC1024);
	}

	[Theory()]
	[MemberData(nameof(Data))]
	public void WriteCasesAC1027(SingleCaseGenerator data)
	{
		this.writeDxfFile(data, ACadVersion.AC1027);
	}

	[Theory()]
	[MemberData(nameof(Data))]
	public void WriteCasesAC1032(SingleCaseGenerator data)
	{
		this.writeDxfFile(data, ACadVersion.AC1032);
	}

	[Fact]
	public void LightEntityRoundTripsAllStandardLightingProperties()
	{
		CadDocument document = new CadDocument();
		Light light = new Light
		{
			Name = "TaskLight",
			Type = LightType.Spot,
			IsOn = true,
			PlotGlyph = true,
			Intensity = 240.0,
			Position = new XYZ(1.0, 2.0, 3.0),
			Target = new XYZ(4.0, 5.0, 6.0),
			Attenuation = LightAttenuationType.InverseSquare,
			UseAttenuationLimits = true,
			AttenuationStartLimit = 7.0,
			AttenuationEndLimit = 80.0,
			HotspotAngle = Math.PI / 6.0,
			FalloffAngle = Math.PI / 4.0,
			CastShadows = true,
			ShadowType = 1,
			ShadowMapSize = 512,
			ShadowMapSoftness = 2,
		};
		document.Entities.Add(light);

		using MemoryStream output = new MemoryStream();
		DxfWriter.Write(output, document);
		using MemoryStream input = new MemoryStream(output.ToArray());
		CadDocument read = DxfReader.Read(input);
		Light roundTrip = Assert.Single(read.Entities.OfType<Light>());

		Assert.Equal(light.Name, roundTrip.Name);
		Assert.Equal(light.Type, roundTrip.Type);
		Assert.Equal(light.IsOn, roundTrip.IsOn);
		Assert.Equal(light.PlotGlyph, roundTrip.PlotGlyph);
		Assert.Equal(light.Intensity, roundTrip.Intensity, 8);
		Assert.Equal(light.Position, roundTrip.Position);
		Assert.Equal(light.Target, roundTrip.Target);
		Assert.Equal(light.Attenuation, roundTrip.Attenuation);
		Assert.Equal(light.UseAttenuationLimits, roundTrip.UseAttenuationLimits);
		Assert.Equal(light.AttenuationStartLimit, roundTrip.AttenuationStartLimit, 8);
		Assert.Equal(light.AttenuationEndLimit, roundTrip.AttenuationEndLimit, 8);
		Assert.Equal(light.HotspotAngle, roundTrip.HotspotAngle, 8);
		Assert.Equal(light.FalloffAngle, roundTrip.FalloffAngle, 8);
		Assert.Equal(light.CastShadows, roundTrip.CastShadows);
		Assert.Equal(light.ShadowType, roundTrip.ShadowType);
		Assert.Equal(light.ShadowMapSize, roundTrip.ShadowMapSize);
		Assert.Equal(light.ShadowMapSoftness, roundTrip.ShadowMapSoftness);
	}

	protected virtual void writeDxfFile(SingleCaseGenerator data, ACadVersion version)
	{
		Assert.True(data.HasExecuted, $"The writer has failed during it's execution.");

		string path = this.getPath(data.Name, "dxf", version);
		data.Document.Header.Version = version;

		if (TestVariables.SaveOutputInStream)
		{
			MemoryStream ms = new MemoryStream();
			DxfWriter.Write(ms, data.Document, false, notification: this.onNotification);
			data.Stream = new MemoryStream(ms.ToArray());
		}
		else
		{
			DxfWriter.Write(path, data.Document, false, notification: this.onNotification);
		}

		if (TestVariables.SelfCheckOutput)
		{
			this._output.WriteLine("--- starting read ---");

			DxfReaderConfiguration readConfiguration = new DxfReaderConfiguration()
			{
			};

			CadDocument doc = null;
			if (TestVariables.SaveOutputInStream)
			{
				doc = DxfReader.Read(data.Stream, readConfiguration, this.onNotification);
			}
			else
			{
				doc = DxfReader.Read(path, readConfiguration, this.onNotification);
			}

			data.Format = CadFileFormat.DXF;
			data.AssertRoundtrip?.Invoke(doc);
		}
	}
}
