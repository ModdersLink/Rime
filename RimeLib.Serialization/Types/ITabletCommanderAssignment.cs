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
	/// TabletCommanderAssignment, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderAssignment
	{
		/// <remarks>
		/// AssignmentAwardData: 'TabletCommanderAwardData' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { AwardCode: "", Name: "", Description: "", ImageName: "", Score: 0.0, TimesTakenCount: 0, Group: 0 } in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ITabletCommanderAwardData AssignmentAwardData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dependencies: 'TabletCommanderAwardData[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderAwardData> Dependencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criterias: 'TabletCommanderAwardCriteria[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderAwardCriteria> Criterias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DogTags: 'TabletCommanderDogTagData[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderDogTagData> DogTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
