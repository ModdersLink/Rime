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
	/// SessionTypeData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface ISessionTypeData
	{
		/// <remarks>
		/// GlobalsData: 'GlobalsData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { InputDisplayMetadata: null, DriftZoneSharedData: null, GameModeDefaultSharedData: null, GadgetGlobalData: null, SpeedTrapSharedData: null, GameModeGlobals: null, HotLapSharedData: null, SpeedRunSharedData: null, LongJumpSharedData: null } in Excalibur.<br/>
		/// </remarks>
		IGlobalsData GlobalsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameSessionType: 'GameSessionType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		GameSessionType GameSessionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
