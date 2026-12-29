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
	/// WeaponFireLogicCombinableModifier, declared in Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Incom, Kingston, Walrus.<br/>
	/// Default of WeaponFireLogicModifier.BoltActionTime: -1.0 in Glacier.<br/>
	/// Default of WeaponFireLogicModifier.BoltActionTimeCompletedFraction: -1.0 in Glacier.<br/>
	/// Default of WeaponFireLogicModifier.BoltActionTimeCompletedFractionZoom: -1.0 in Glacier.<br/>
	/// Default of WeaponFireLogicModifier.BoltActionSpeed: -1.0 in Glacier.<br/>
	/// </remarks>
	public interface IWeaponFireLogicCombinableModifier :
		IWeaponFireLogicModifier
	{
		/// <remarks>
		/// WeaponFireLogicCombinableModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponFireLogicCombinableModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
