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
	/// BackwardConeWeaponTriggerComponentData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IBackwardConeWeaponTriggerComponentData :
		IWeaponTriggerComponentData
	{
		/// <remarks>
		/// ConeLength: 'BkwdConeLengthAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 10.0, High: 10.0 } in Jupiter.<br/>
		/// </remarks>
		IBkwdConeLengthAbilityRange ConeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConeWidth: 'BkwdConeWidthAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 7.0, High: 7.0 } in Jupiter.<br/>
		/// </remarks>
		IBkwdConeWidthAbilityRange ConeWidth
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
