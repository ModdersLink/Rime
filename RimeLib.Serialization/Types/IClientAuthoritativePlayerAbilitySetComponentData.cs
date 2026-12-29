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
	/// ClientAuthoritativePlayerAbilitySetComponentData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IClientAuthoritativePlayerAbilitySetComponentData :
		IPlayerAbilitySetComponentData
	{
		/// <remarks>
		/// Abilities: 'PlayerAbilityAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IPlayerAbilityAsset?> Abilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
