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
	/// MultiplayerHUDPresentationDataCollectorEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IMultiplayerHUDPresentationDataCollectorEntityData :
		IPresentationDataCollectorEntityData
	{
		/// <remarks>
		/// Categories: 'GameModeCategory[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IGameModeCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
