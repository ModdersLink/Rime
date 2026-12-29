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
	/// ServerGameModeScoreAddOnDebugData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IServerGameModeScoreAddOnDebugData
	{
		/// <remarks>
		/// PersistedEntrantData: 'GameModeScoreAddOnPersistedEntrantDebugData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IGameModeScoreAddOnPersistedEntrantDebugData> PersistedEntrantData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScorePhaseId: 'UInt8' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		byte ScorePhaseId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
