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
	/// SphereWeaponTriggerComponentData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface ISphereWeaponTriggerComponentData :
		IWeaponTriggerComponentData
	{
		/// <remarks>
		/// Radius: 'RadiusAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 8.0, High: 8.0 } in Jupiter.<br/>
		/// </remarks>
		IRadiusAbilityRange Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumTriggerDistance: 'MinimumTriggerDistanceRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 5.0, High: 5.0 } in Jupiter.<br/>
		/// </remarks>
		IMinimumTriggerDistanceRange MinimumTriggerDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
