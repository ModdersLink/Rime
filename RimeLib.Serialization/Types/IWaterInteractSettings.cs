///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// WaterInteractSettings, declared in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "WaterInteract" in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWaterInteractSettings :
		ISystemSettings
	{
		/// <remarks>
		/// LowDetailDistance: 'QualityScalableFloat' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Low: 8.0, Medium: 16.0, High: 32.0, Ultra: 64.0 } in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat LowDetailDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PcGridResolutionMultiplier: 'QualityScalableFloat' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Warsaw, Whiteshark, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: 0.5, Medium: 1.0, High: 1.0, Ultra: 2.0 } in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Warsaw, Whiteshark, { Low: 0.5, Medium: 1.0, High: 1.0, Ultra: 2.0, Cinematic: 2.0 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat PcGridResolutionMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractInjectNoiseStrength: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float InteractInjectNoiseStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderOcclusionCullJobCount: 'UInt32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 6 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint RenderOcclusionCullJobCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractMaxSlope: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float InteractMaxSlope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterQualityLevel: 'QualityLevel' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		QualityLevel WaterQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderOcclusionGridHeight: 'UInt32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 8 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint RenderOcclusionGridHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLiveEditingVisibleWaterSurfaceCount: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: 8 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		uint MaxLiveEditingVisibleWaterSurfaceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmbientSimulationResolution: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: 128 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		uint MaxAmbientSimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderFixedAimDistance: 'Float32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 30.0 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RenderFixedAimDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualHeightfieldAtlasSize: 'Int32' in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 256 in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int VirtualHeightfieldAtlasSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSimulationCount: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		uint MaxSimulationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAmbientSimulationResolution: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: 32 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		uint MinAmbientSimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLiveEditingSimulationCount: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: 8 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		uint MaxLiveEditingSimulationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationJobCount: 'UInt32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 6 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint SimulationJobCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveGridCount: 'UInt32' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 16 in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, 15 in Glacier.<br/>
		/// </remarks>
		uint InteractiveGridCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderProjectorFarPlane: 'Float32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 5000.0 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RenderProjectorFarPlane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractUpdateFrequency: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 60.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float InteractUpdateFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVisibleWaterSurfaceCount: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		uint MaxVisibleWaterSurfaceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGridHeight: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 128 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint RenderGridHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualHeightfieldIndirectionSize: 'Int32' in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 128 in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int VirtualHeightfieldIndirectionSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualHeightfieldQuantizationRange: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float VirtualHeightfieldQuantizationRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveMinGridSize: 'UInt32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 4 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint InteractiveMinGridSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGridWidth: 'UInt32' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 256 in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint RenderGridWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderOcclusionGridWidth: 'UInt32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 8 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint RenderOcclusionGridWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDisturbs: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableDisturbs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSimulation: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderPatchLowDetail: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool RenderPatchLowDetail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderDebugFreezeViewEnable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RenderDebugFreezeViewEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderPatchHighDetail: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool RenderPatchHighDetail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightFieldCacheClampToNearestTick: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool HeightFieldCacheClampToNearestTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderDebugTexturesEnable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, true in DAI, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RenderDebugTexturesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableJobs: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGenerateDisplacementMipmaps: 'Boolean' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		bool RenderGenerateDisplacementMipmaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderPatchForceSimple: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool RenderPatchForceSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderDebugSimulationEnable: 'Boolean' in Beyond, Contact, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, true in Contact.<br/>
		/// </remarks>
		bool RenderDebugSimulationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGenerateGradientMipmaps: 'Boolean' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		bool RenderGenerateGradientMipmaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawPatchesEnable: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool DebugDrawPatchesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawEnable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderMotionVectorsEnable: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, true in Roboto.<br/>
		/// </remarks>
		bool RenderMotionVectorsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderDebugEnable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RenderDebugEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderOcclusionCullEnable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RenderOcclusionCullEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawUpdateEnable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawUpdateEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderPatchSimple: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool RenderPatchSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractivePrioAheadDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float InteractivePrioAheadDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OceanVisualCpuSimulationEnable: 'Boolean' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool OceanVisualCpuSimulationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGridEnable: 'Boolean' in Casablanca, Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Tunguska, true in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawGridEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaytraceEnable: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool RaytraceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLOD: 'Boolean' in Casablanca, Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCounterFovScale: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool EnableCounterFovScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxGridScale: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 16.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float MaxGridScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinGridScale: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 4.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float MinGridScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterSimulationLevel: 'QualityLevel' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		QualityLevel WaterSimulationLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSPUJobs: 'Boolean' in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: true in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool EnableSPUJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePS3CellMemoryBuffers: 'Boolean' in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: false in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool UsePS3CellMemoryBuffers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightfieldCacheSize: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 32 in Glacier.<br/>
		/// </remarks>
		uint HeightfieldCacheSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightfieldCacheFutureTickCount: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4 in Glacier.<br/>
		/// </remarks>
		uint HeightfieldCacheFutureTickCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugFreezeWaterSimulationTime: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1.0 in Glacier.<br/>
		/// </remarks>
		float DebugFreezeWaterSimulationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveMaxSimDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 100.0 in Glacier.<br/>
		/// </remarks>
		float InteractiveMaxSimDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightfieldCacheUpdateHistory: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool HeightfieldCacheUpdateHistory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseNewFFTAlg: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool UseNewFFTAlg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPatchTrianglePixelSize: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 32 in Talladega.<br/>
		/// </remarks>
		uint TargetPatchTrianglePixelSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveMaxGridSize: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 16 in Whiteshark.<br/>
		/// </remarks>
		uint InteractiveMaxGridSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
