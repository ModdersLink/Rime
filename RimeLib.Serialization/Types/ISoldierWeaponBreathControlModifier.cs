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
	/// SoldierWeaponBreathControlModifier, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISoldierWeaponBreathControlModifier :
		IWeaponModifierBase
	{
		/// <remarks>
		/// EnableBreathControl: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool EnableBreathControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierWeaponBreathControlModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt SoldierWeaponBreathControlModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
