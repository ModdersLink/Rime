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
	/// PlayerAbilityCollection, declared in Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityCollection :
		IDataContainer
	{
		/// <remarks>
		/// Abilities: 'PlayerAbilityAsset[]' in Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityAsset?> Abilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
