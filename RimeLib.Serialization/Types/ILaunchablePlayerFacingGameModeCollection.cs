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
	/// LaunchablePlayerFacingGameModeCollection, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILaunchablePlayerFacingGameModeCollection :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// StreamableGameModeDatas: 'StreamableGameModeData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IStreamableGameModeData> StreamableGameModeDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModes: 'LaunchableGameModeData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILaunchableGameModeData?> GameModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
