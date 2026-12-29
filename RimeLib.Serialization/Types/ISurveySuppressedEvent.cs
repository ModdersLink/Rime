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
	/// SurveySuppressedEvent, declared in Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISurveySuppressedEvent :
		IMetricEvent
	{
		/// <remarks>
		/// SuppressReason: 'CString' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string SuppressReason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
