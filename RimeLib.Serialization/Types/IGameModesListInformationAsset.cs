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
	/// GameModesListInformationAsset, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IGameModesListInformationAsset :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// GameModes: 'GameModeInformationAsset[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IGameModeInformationAsset?> GameModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
