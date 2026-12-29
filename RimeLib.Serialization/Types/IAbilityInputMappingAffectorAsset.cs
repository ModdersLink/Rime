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
	/// AbilityInputMappingAffectorAsset, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IAbilityInputMappingAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// EntryInputActionMap: 'PlayerAbilityEntryInputContainer[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityEntryInputContainer> EntryInputActionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
