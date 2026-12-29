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
	/// GameplayGlobalsEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IGameplayGlobalsEntityData :
		IEntityData
	{
		/// <remarks>
		/// DefaultGlobalsData: 'GlobalsData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { InputDisplayMetadata: null, DriftZoneSharedData: null, GameModeDefaultSharedData: null, GadgetGlobalData: null, SpeedTrapSharedData: null, GameModeGlobals: null, HotLapSharedData: null, SpeedRunSharedData: null, LongJumpSharedData: null } in Excalibur.<br/>
		/// </remarks>
		IGlobalsData DefaultGlobalsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SessionTypeOverrides: 'SessionTypeData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ISessionTypeData> SessionTypeOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
