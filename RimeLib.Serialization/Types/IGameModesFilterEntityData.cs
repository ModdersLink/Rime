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
	/// GameModesFilterEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IGameModesFilterEntityData :
		IEntityData
	{
		/// <remarks>
		/// Filters: 'GameModeInformationAsset[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IGameModeInformationAsset?> Filters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModes: 'GameModesListInformationAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IGameModesListInformationAsset? GameModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
