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
	/// StatsCategoryVehicleStateTypeData, declared in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IStatsCategoryVehicleStateTypeData :
		IStatsCategoryBaseData
	{
		/// <summary>
		/// The type of StatsCategoryVehicleStateTypeData.States, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;VehicleStateType&gt;: 'VehicleStateType[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// </remarks>
		public union StatesUnion(IList<VehicleStateType>, IList<int>);

		/// <remarks>
		/// States: 'VehicleStateType[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'Int32[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		StatesUnion States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
