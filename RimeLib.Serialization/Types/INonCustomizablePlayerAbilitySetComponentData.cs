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
	/// NonCustomizablePlayerAbilitySetComponentData, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface INonCustomizablePlayerAbilitySetComponentData :
		IPlayerAbilitySetComponentData
	{
		/// <remarks>
		/// Abilities: 'PlayerAbilityAsset[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityAsset?> Abilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
