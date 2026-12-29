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
	/// PVZPointSystemParamsAsset, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZPointSystemParamsAsset :
		IPointSystemParamsAsset
	{
		/// <remarks>
		/// EndOfRoundStats: 'PVZPointSystemParamsEndOfRoundStats' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// Default: { Stats: null, Boasts: null } in PVZGW1.<br/>
		/// </remarks>
		new IPVZPointSystemParamsEndOfRoundStats EndOfRoundStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoredStats: 'StatEvent[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		new IList<StatEvent> ScoredStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
