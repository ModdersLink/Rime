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
	/// UICharacterClassDataAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUICharacterClassDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CharacterClasses: 'CharacterClassUIData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ICharacterClassUIData> CharacterClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
