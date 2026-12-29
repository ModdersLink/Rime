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
	/// BFServerConfiguration, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IBFServerConfiguration :
		IDataContainer
	{
		/// <remarks>
		/// Schedules: 'BFServerConfigurationSchedule[]' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IBFServerConfigurationSchedule> Schedules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
