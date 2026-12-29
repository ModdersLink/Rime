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
	/// BTSelectWeaponNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTSelectWeaponNode :
		IBTTaskNode
	{
		/// <remarks>
		/// FindAbilityData: 'AIFindAbilityData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Categories: null, AbilityEffectiveness: null, AbilityType: null, _field_0x0236f40d: true, _field_0x579d85ad: true } in Glacier.<br/>
		/// </remarks>
		IAIFindAbilityData FindAbilityData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tags: 'PackedEnumerationInt[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IPackedEnumerationInt> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
