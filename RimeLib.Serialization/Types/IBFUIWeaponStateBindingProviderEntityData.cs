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
	/// BFUIWeaponStateBindingProviderEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of BFRemotePlayerAbilityWeaponStateEntityData.EnableContinousQueryWhileAbilitySet: true in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIWeaponStateBindingProviderEntityData :
		IBFRemotePlayerAbilityWeaponStateEntityData
	{
		/// <remarks>
		/// _field_0xaa68f825: 'PackedEnumerationInt[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPackedEnumerationInt> _field_0xaa68f825
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
