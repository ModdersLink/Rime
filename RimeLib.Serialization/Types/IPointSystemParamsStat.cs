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
	/// PointSystemParamsStat, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPointSystemParamsStat
	{
		/// <summary>
		/// The type of PointSystemParamsStat.StatEvent, which differs between games.
		/// </summary>
		/// <remarks>
		/// StatEvent: 'StatEvent' from PVZGW2.<br/>
		/// IStatEventData?: 'StatEventData' from PVZGW3.<br/>
		/// </remarks>
		public union StatEventUnion(StatEvent, IStatEventData?);

		/// <remarks>
		/// StatName: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string StatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEvent: 'StatEvent' in PVZGW2, 'StatEventData' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, none in PVZGW3.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		StatEventUnion StatEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
