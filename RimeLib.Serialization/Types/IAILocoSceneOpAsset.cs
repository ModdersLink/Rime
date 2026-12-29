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
	/// AILocoSceneOpAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAILocoSceneOpAsset :
		ISceneOpAsset
	{
		/// <remarks>
		/// MovementModeGameState: 'GameStateEnumerationAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IGameStateEnumerationAsset? MovementModeGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMovementRequestedGameState: 'AntAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAntAsset? IsMovementRequestedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
