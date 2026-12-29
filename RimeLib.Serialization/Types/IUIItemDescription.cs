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
	/// UIItemDescription, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIItemDescription :
		IDataContainer
	{
		/// <remarks>
		/// ItemIds: 'UInt32[]' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<uint> ItemIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryId: 'CString' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		string TelemetryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreBuild: 'Boolean' in DAI, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool IgnoreBuild
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiddenInProgressionIds: 'UInt32[]' in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<uint> HiddenInProgressionIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
