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
	/// AimingScaleDataProviderEntityData, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAimingScaleDataProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// ScalePriority: 'Int32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 10 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		int ScalePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingScale: 'AimingScaleData' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston, Tunguska.<br/>
		/// Default: { YawScale: 1.0, PitchScale: 1.0 } in Casablanca, Incom, Kingston, Tunguska, Walrus, { PitchScale: 1.0, YawScale: 1.0 } in Glacier.<br/>
		/// </remarks>
		IAimingScaleData AimingScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
