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
	/// ResolveElementalDamageEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IResolveElementalDamageEntityData :
		IEntityData
	{
		/// <remarks>
		/// DamageInfo: 'ElementalDamageData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ResistanceNegation: { Provider: null, Formula: null, DefaultValue: 0.0 }, Damage: { Provider: null, Formula: null, DefaultValue: 1.0 }, DamageType: 0 } in Morrison.<br/>
		/// </remarks>
		IElementalDamageData DamageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
