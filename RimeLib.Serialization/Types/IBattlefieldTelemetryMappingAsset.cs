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
	/// BattlefieldTelemetryMappingAsset, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IBattlefieldTelemetryMappingAsset :
		IAsset
	{
		/// <remarks>
		/// SpottingTypeMapping: 'TelemetryHashPair[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ITelemetryHashPair> SpottingTypeMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
