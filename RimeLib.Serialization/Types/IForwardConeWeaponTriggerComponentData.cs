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
	/// ForwardConeWeaponTriggerComponentData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IForwardConeWeaponTriggerComponentData :
		IWeaponTriggerComponentData
	{
		/// <remarks>
		/// ConeLength: 'FwdConeLengthAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 20.0, High: 20.0 } in Jupiter.<br/>
		/// </remarks>
		IFwdConeLengthAbilityRange ConeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConeWidth: 'FwdConeWidthAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 5.0, High: 5.0 } in Jupiter.<br/>
		/// </remarks>
		IFwdConeWidthAbilityRange ConeWidth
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
