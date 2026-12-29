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
	/// ManualDataAsset, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IManualDataAsset :
		IAsset
	{
		/// <remarks>
		/// Entries: 'ManualDataEntry[]' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IManualDataEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
