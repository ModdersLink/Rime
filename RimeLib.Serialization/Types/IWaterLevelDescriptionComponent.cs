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
	/// WaterLevelDescriptionComponent, declared in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWaterLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <summary>
		/// The type of WaterLevelDescriptionComponent.MinAmbientSimulationResolution, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union MinAmbientSimulationResolutionUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of WaterLevelDescriptionComponent.RenderGridHeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union RenderGridHeightUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of WaterLevelDescriptionComponent.MaxVisibleWaterSurfaceCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union MaxVisibleWaterSurfaceCountUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of WaterLevelDescriptionComponent.MaxAmbientSimulationResolution, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union MaxAmbientSimulationResolutionUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of WaterLevelDescriptionComponent.MaxSimulationCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union MaxSimulationCountUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of WaterLevelDescriptionComponent.RenderGridWidth, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union RenderGridWidthUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of WaterLevelDescriptionComponent.Enabled, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Warsaw.<br/>
		/// </remarks>
		public union EnabledUnion(bool, IPlatformScalableBool);

		/// <remarks>
		/// MinAmbientSimulationResolution: 'PlatformScalableInt' in Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Warsaw, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 32, Default: 32, Stadia: 32, Osx: 32, Xb1: 32, Ps5: 32, Xbsx: 32, Nx: 32, Ps4: 32, Android: 32, Linux: 32 } in Beyond, Excalibur, Kingston, Talladega, { Default: 32, Xenon: 32, Ps3: 32, Gen4a: 32, Gen4b: 32, Android: 32, iOS: 32, OSX: 32, Linux: 32 } in Contact, PVZGW2, Walrus, { Low: 32, Medium: 32, High: 32, Ultra: 32 } in DAI, { Xb1: 32, Ios: 32, Ps5: 32, Default: 32, Xbsx: 32, Linux: 32, Sprout: 32, Android: 32, Nx: 32, Ps4: 32, Osx: 32 } in Glacier, { Default: 32, Xenon: 32, Ps3: 32, Gen4a: 32, Gen4b: 32 } in Havana, PVZGW1, Warsaw, { Ios: 32, Nx: 32, Default: 32, Stadia: 32, Android: 32, Ps5: 32, Xbsx: 32, Osx: 32, Ps4: 32, Linux: 32, Xb1: 32 } in Morrison, { Xenon: 32, Ps3: 32, Gen4a: 32, iOS: 32, Default: 32, Gen4b: 32, OSX: 32, Android: 32, Linux: 32, Nx: 32 } in PVZGW3, { Nx: 32, Gen4a: 32, Linux: 32, Ps3: 32, iOS: 32, Android: 32, Xenon: 32, Gen4b: 32, OSX: 32, Default: 32 } in Roboto.<br/>
		/// </remarks>
		MinAmbientSimulationResolutionUnion MinAmbientSimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGridHeight: 'PlatformScalableInt' in Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Warsaw, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 128, Default: 128, Stadia: 128, Osx: 128, Xb1: 128, Ps5: 128, Xbsx: 128, Nx: 128, Ps4: 128, Android: 128, Linux: 128 } in Beyond, Excalibur, Kingston, Talladega, { Default: 128, Xenon: 128, Ps3: 128, Gen4a: 128, Gen4b: 128, Android: 128, iOS: 128, OSX: 128, Linux: 128 } in Contact, PVZGW2, Walrus, { Low: 128, Medium: 128, High: 128, Ultra: 128 } in DAI, { Xb1: 128, Ios: 128, Ps5: 128, Default: 128, Xbsx: 128, Linux: 128, Sprout: 128, Android: 128, Nx: 128, Ps4: 128, Osx: 128 } in Glacier, { Default: 128, Xenon: 128, Ps3: 128, Gen4a: 128, Gen4b: 128 } in Havana, PVZGW1, Warsaw, { Ios: 128, Nx: 128, Default: 128, Stadia: 128, Android: 128, Ps5: 128, Xbsx: 128, Osx: 128, Ps4: 128, Linux: 128, Xb1: 128 } in Morrison, { Xenon: 128, Ps3: 128, Gen4a: 128, iOS: 128, Default: 128, Gen4b: 128, OSX: 128, Android: 128, Linux: 128, Nx: 128 } in PVZGW3, { Nx: 128, Gen4a: 128, Linux: 128, Ps3: 128, iOS: 128, Android: 128, Xenon: 128, Gen4b: 128, OSX: 128, Default: 128 } in Roboto.<br/>
		/// </remarks>
		RenderGridHeightUnion RenderGridHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVisibleWaterSurfaceCount: 'PlatformScalableInt' in Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Warsaw, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 1, Default: 2, Stadia: 2, Osx: 1, Xb1: 2, Ps5: 2, Xbsx: 2, Nx: 1, Ps4: 2, Android: 1, Linux: 2 } in Beyond, Excalibur, Kingston, Talladega, { Default: 2, Xenon: 1, Ps3: 1, Gen4a: 2, Gen4b: 2, Android: 1, iOS: 1, OSX: 1, Linux: 2 } in Contact, PVZGW2, Walrus, { Low: 1, Medium: 2, High: 2, Ultra: 2 } in DAI, { Xb1: 2, Ios: 1, Ps5: 2, Default: 2, Xbsx: 2, Linux: 2, Sprout: 1, Android: 1, Nx: 1, Ps4: 2, Osx: 1 } in Glacier, { Default: 2, Xenon: 1, Ps3: 1, Gen4a: 2, Gen4b: 2 } in Havana, PVZGW1, Warsaw, { Ios: 1, Nx: 1, Default: 2, Stadia: 2, Android: 1, Ps5: 2, Xbsx: 2, Osx: 1, Ps4: 2, Linux: 2, Xb1: 2 } in Morrison, { Xenon: 1, Ps3: 1, Gen4a: 2, iOS: 1, Default: 2, Gen4b: 2, OSX: 1, Android: 1, Linux: 2, Nx: 1 } in PVZGW3, { Nx: 2, Gen4a: 2, Linux: 2, Ps3: 1, iOS: 1, Android: 1, Xenon: 1, Gen4b: 2, OSX: 1, Default: 2 } in Roboto.<br/>
		/// </remarks>
		MaxVisibleWaterSurfaceCountUnion MaxVisibleWaterSurfaceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmbientSimulationResolution: 'PlatformScalableInt' in Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Warsaw, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 64, Default: 128, Stadia: 128, Osx: 64, Xb1: 128, Ps5: 128, Xbsx: 128, Nx: 64, Ps4: 128, Android: 64, Linux: 128 } in Beyond, Excalibur, Kingston, Talladega, { Default: 128, Xenon: 64, Ps3: 64, Gen4a: 128, Gen4b: 128, Android: 64, iOS: 64, OSX: 64, Linux: 128 } in Contact, PVZGW2, Walrus, { Low: 64, Medium: 128, High: 128, Ultra: 128 } in DAI, { Xb1: 128, Ios: 64, Ps5: 128, Default: 128, Xbsx: 128, Linux: 128, Sprout: 64, Android: 64, Nx: 64, Ps4: 128, Osx: 64 } in Glacier, { Default: 128, Xenon: 64, Ps3: 64, Gen4a: 128, Gen4b: 128 } in Havana, PVZGW1, Warsaw, { Ios: 64, Nx: 64, Default: 128, Stadia: 128, Android: 64, Ps5: 128, Xbsx: 128, Osx: 64, Ps4: 128, Linux: 128, Xb1: 128 } in Morrison, { Xenon: 64, Ps3: 64, Gen4a: 128, iOS: 64, Default: 128, Gen4b: 128, OSX: 64, Android: 64, Linux: 128, Nx: 64 } in PVZGW3, { Nx: 128, Gen4a: 128, Linux: 128, Ps3: 64, iOS: 64, Android: 64, Xenon: 64, Gen4b: 128, OSX: 64, Default: 128 } in Roboto.<br/>
		/// </remarks>
		MaxAmbientSimulationResolutionUnion MaxAmbientSimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSimulationCount: 'PlatformScalableInt' in Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Warsaw, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 2, Default: 2, Stadia: 2, Osx: 2, Xb1: 2, Ps5: 2, Xbsx: 2, Nx: 2, Ps4: 2, Android: 2, Linux: 2 } in Beyond, Excalibur, Kingston, Talladega, { Default: 2, Xenon: 2, Ps3: 2, Gen4a: 2, Gen4b: 2, Android: 2, iOS: 2, OSX: 2, Linux: 2 } in Contact, PVZGW2, Walrus, { Low: 2, Medium: 2, High: 2, Ultra: 2 } in DAI, { Xb1: 4, Ios: 4, Ps5: 4, Default: 4, Xbsx: 4, Linux: 4, Sprout: 4, Android: 4, Nx: 4, Ps4: 4, Osx: 4 } in Glacier, { Default: 2, Xenon: 2, Ps3: 2, Gen4a: 2, Gen4b: 2 } in Havana, PVZGW1, Warsaw, { Ios: 2, Nx: 2, Default: 2, Stadia: 2, Android: 2, Ps5: 2, Xbsx: 2, Osx: 2, Ps4: 2, Linux: 2, Xb1: 2 } in Morrison, { Xenon: 2, Ps3: 2, Gen4a: 2, iOS: 2, Default: 2, Gen4b: 2, OSX: 2, Android: 2, Linux: 2, Nx: 2 } in PVZGW3, { Nx: 2, Gen4a: 2, Linux: 2, Ps3: 2, iOS: 2, Android: 2, Xenon: 2, Gen4b: 2, OSX: 2, Default: 2 } in Roboto.<br/>
		/// </remarks>
		MaxSimulationCountUnion MaxSimulationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGridWidth: 'PlatformScalableInt' in Beyond, Contact, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Warsaw, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 256, Default: 256, Stadia: 256, Osx: 256, Xb1: 256, Ps5: 256, Xbsx: 256, Nx: 256, Ps4: 256, Android: 256, Linux: 256 } in Beyond, Excalibur, Kingston, Talladega, { Default: 256, Xenon: 256, Ps3: 256, Gen4a: 256, Gen4b: 256, Android: 256, iOS: 256, OSX: 256, Linux: 256 } in Contact, PVZGW2, Walrus, { Low: 256, Medium: 256, High: 256, Ultra: 256 } in DAI, { Xb1: 256, Ios: 256, Ps5: 256, Default: 256, Xbsx: 256, Linux: 256, Sprout: 256, Android: 256, Nx: 256, Ps4: 256, Osx: 256 } in Glacier, { Default: 256, Xenon: 256, Ps3: 256, Gen4a: 256, Gen4b: 256 } in Havana, PVZGW1, Warsaw, { Ios: 256, Nx: 256, Default: 256, Stadia: 256, Android: 256, Ps5: 256, Xbsx: 256, Osx: 256, Ps4: 256, Linux: 256, Xb1: 256 } in Morrison, { Xenon: 256, Ps3: 256, Gen4a: 256, iOS: 256, Default: 256, Gen4b: 256, OSX: 256, Android: 256, Linux: 256, Nx: 256 } in PVZGW3, { Nx: 256, Gen4a: 256, Linux: 256, Ps3: 256, iOS: 256, Android: 256, Xenon: 256, Gen4b: 256, OSX: 256, Default: 256 } in Roboto.<br/>
		/// </remarks>
		RenderGridWidthUnion RenderGridWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, 'PlatformScalableBool' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier, Warsaw.<br/>
		/// Default: true in Beyond, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, { Default: true, Xenon: true, Ps3: true, Gen4a: true, Gen4b: true } in Warsaw.<br/>
		/// </remarks>
		EnabledUnion Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Override: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool Override
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
