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
	/// WaterInteractLevelSettings, declared in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IWaterInteractLevelSettings
	{
		/// <remarks>
		/// MinAmbientSimulationResolution: 'PlatformScalableInt' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 32, Default: 32, Stadia: 32, Osx: 32, Xb1: 32, Ps5: 32, Xbsx: 32, Nx: 32, Ps4: 32, Android: 32, Linux: 32 } in Beyond, Excalibur, Kingston, { Xb1: 32, Ios: 32, Ps5: 32, Default: 32, Xbsx: 32, Linux: 32, Sprout: 32, Android: 32, Nx: 32, Ps4: 32, Osx: 32 } in Glacier, { Ios: 32, Nx: 32, Default: 32, Stadia: 32, Android: 32, Ps5: 32, Xbsx: 32, Osx: 32, Ps4: 32, Linux: 32, Xb1: 32 } in Morrison, { Xenon: 32, Ps3: 32, Gen4a: 32, iOS: 32, Default: 32, Gen4b: 32, OSX: 32, Android: 32, Linux: 32, Nx: 32 } in PVZGW3, { Nx: 32, Gen4a: 32, Linux: 32, Ps3: 32, iOS: 32, Android: 32, Xenon: 32, Gen4b: 32, OSX: 32, Default: 32 } in Roboto, { Ios: 0, Default: 0, Stadia: 32, Osx: 32, Xb1: 32, Ps5: 32, Xbsx: 32, Nx: 32, Ps4: 32, Android: 32, Linux: 32 } in Talladega, { Default: 32, Xenon: 32, Ps3: 32, Gen4a: 32, Gen4b: 32, Android: 32, iOS: 32, OSX: 32, Linux: 32 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt MinAmbientSimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGridHeight: 'PlatformScalableInt' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 128, Default: 128, Stadia: 128, Osx: 128, Xb1: 128, Ps5: 128, Xbsx: 128, Nx: 128, Ps4: 128, Android: 128, Linux: 128 } in Beyond, Excalibur, Kingston, Talladega, { Xb1: 128, Ios: 128, Ps5: 128, Default: 128, Xbsx: 128, Linux: 128, Sprout: 128, Android: 128, Nx: 128, Ps4: 128, Osx: 128 } in Glacier, { Ios: 128, Nx: 128, Default: 128, Stadia: 128, Android: 128, Ps5: 128, Xbsx: 128, Osx: 128, Ps4: 128, Linux: 128, Xb1: 128 } in Morrison, { Xenon: 128, Ps3: 128, Gen4a: 128, iOS: 128, Default: 128, Gen4b: 128, OSX: 128, Android: 128, Linux: 128, Nx: 128 } in PVZGW3, { Nx: 128, Gen4a: 128, Linux: 128, Ps3: 128, iOS: 128, Android: 128, Xenon: 128, Gen4b: 128, OSX: 128, Default: 128 } in Roboto, { Default: 128, Xenon: 128, Ps3: 128, Gen4a: 128, Gen4b: 128, Android: 128, iOS: 128, OSX: 128, Linux: 128 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt RenderGridHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVisibleWaterSurfaceCount: 'PlatformScalableInt' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 1, Default: 2, Stadia: 2, Osx: 1, Xb1: 2, Ps5: 2, Xbsx: 2, Nx: 1, Ps4: 2, Android: 1, Linux: 2 } in Beyond, Excalibur, Kingston, Talladega, { Xb1: 2, Ios: 1, Ps5: 2, Default: 2, Xbsx: 2, Linux: 2, Sprout: 1, Android: 1, Nx: 1, Ps4: 2, Osx: 1 } in Glacier, { Ios: 1, Nx: 1, Default: 2, Stadia: 2, Android: 1, Ps5: 2, Xbsx: 2, Osx: 1, Ps4: 2, Linux: 2, Xb1: 2 } in Morrison, { Xenon: 1, Ps3: 1, Gen4a: 2, iOS: 1, Default: 2, Gen4b: 2, OSX: 1, Android: 1, Linux: 2, Nx: 1 } in PVZGW3, { Nx: 2, Gen4a: 2, Linux: 2, Ps3: 1, iOS: 1, Android: 1, Xenon: 1, Gen4b: 2, OSX: 1, Default: 2 } in Roboto, { Default: 2, Xenon: 1, Ps3: 1, Gen4a: 2, Gen4b: 2, Android: 1, iOS: 1, OSX: 1, Linux: 2 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt MaxVisibleWaterSurfaceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmbientSimulationResolution: 'PlatformScalableInt' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 64, Default: 128, Stadia: 128, Osx: 64, Xb1: 128, Ps5: 128, Xbsx: 128, Nx: 64, Ps4: 128, Android: 64, Linux: 128 } in Beyond, Excalibur, Kingston, Talladega, { Xb1: 128, Ios: 64, Ps5: 128, Default: 128, Xbsx: 128, Linux: 128, Sprout: 64, Android: 64, Nx: 64, Ps4: 128, Osx: 64 } in Glacier, { Ios: 64, Nx: 64, Default: 128, Stadia: 128, Android: 64, Ps5: 128, Xbsx: 128, Osx: 64, Ps4: 128, Linux: 128, Xb1: 128 } in Morrison, { Xenon: 64, Ps3: 64, Gen4a: 128, iOS: 64, Default: 128, Gen4b: 128, OSX: 64, Android: 64, Linux: 128, Nx: 64 } in PVZGW3, { Nx: 128, Gen4a: 128, Linux: 128, Ps3: 64, iOS: 64, Android: 64, Xenon: 64, Gen4b: 128, OSX: 64, Default: 128 } in Roboto, { Default: 128, Xenon: 64, Ps3: 64, Gen4a: 128, Gen4b: 128, Android: 64, iOS: 64, OSX: 64, Linux: 128 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt MaxAmbientSimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSimulationCount: 'PlatformScalableInt' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 2, Default: 2, Stadia: 2, Osx: 2, Xb1: 2, Ps5: 2, Xbsx: 2, Nx: 2, Ps4: 2, Android: 2, Linux: 2 } in Beyond, Excalibur, Kingston, Talladega, { Xb1: 4, Ios: 4, Ps5: 4, Default: 4, Xbsx: 4, Linux: 4, Sprout: 4, Android: 4, Nx: 4, Ps4: 4, Osx: 4 } in Glacier, { Ios: 2, Nx: 2, Default: 2, Stadia: 2, Android: 2, Ps5: 2, Xbsx: 2, Osx: 2, Ps4: 2, Linux: 2, Xb1: 2 } in Morrison, { Xenon: 2, Ps3: 2, Gen4a: 2, iOS: 2, Default: 2, Gen4b: 2, OSX: 2, Android: 2, Linux: 2, Nx: 2 } in PVZGW3, { Nx: 2, Gen4a: 2, Linux: 2, Ps3: 2, iOS: 2, Android: 2, Xenon: 2, Gen4b: 2, OSX: 2, Default: 2 } in Roboto, { Default: 2, Xenon: 2, Ps3: 2, Gen4a: 2, Gen4b: 2, Android: 2, iOS: 2, OSX: 2, Linux: 2 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt MaxSimulationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderGridWidth: 'PlatformScalableInt' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Ios: 256, Default: 256, Stadia: 256, Osx: 256, Xb1: 256, Ps5: 256, Xbsx: 256, Nx: 256, Ps4: 256, Android: 256, Linux: 256 } in Beyond, Excalibur, Kingston, Talladega, { Xb1: 256, Ios: 256, Ps5: 256, Default: 256, Xbsx: 256, Linux: 256, Sprout: 256, Android: 256, Nx: 256, Ps4: 256, Osx: 256 } in Glacier, { Ios: 256, Nx: 256, Default: 256, Stadia: 256, Android: 256, Ps5: 256, Xbsx: 256, Osx: 256, Ps4: 256, Linux: 256, Xb1: 256 } in Morrison, { Xenon: 256, Ps3: 256, Gen4a: 256, iOS: 256, Default: 256, Gen4b: 256, OSX: 256, Android: 256, Linux: 256, Nx: 256 } in PVZGW3, { Nx: 256, Gen4a: 256, Linux: 256, Ps3: 256, iOS: 256, Android: 256, Xenon: 256, Gen4b: 256, OSX: 256, Default: 256 } in Roboto, { Default: 256, Xenon: 256, Ps3: 256, Gen4a: 256, Gen4b: 256, Android: 256, iOS: 256, OSX: 256, Linux: 256 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt RenderGridWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool Enabled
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
