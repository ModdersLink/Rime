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
	/// HitTypeAngles, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IHitTypeAngles :
		IDataContainer
	{
		/// <remarks>
		/// MaxHitAngleForGlancingHit: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 15.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float MaxHitAngleForGlancingHit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHitAngleForCriticalHit: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 85.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float MinHitAngleForCriticalHit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
