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
	/// PointSystemParamsBoast, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPointSystemParamsBoast
	{
		/// <remarks>
		/// TriggerStat: 'PointSystemParamsStat' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { StatName: "", StatEvent: 0 } in PVZGW2, { StatEvent: null, StatName: "" } in PVZGW3.<br/>
		/// </remarks>
		IPointSystemParamsStat TriggerStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayStat: 'PointSystemParamsStat' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { StatName: "", StatEvent: 0 } in PVZGW2, { StatEvent: null, StatName: "" } in PVZGW3.<br/>
		/// </remarks>
		IPointSystemParamsStat DisplayStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
