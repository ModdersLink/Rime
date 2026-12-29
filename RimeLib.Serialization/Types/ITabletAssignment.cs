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
	/// TabletAssignment, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface ITabletAssignment
	{
		/// <remarks>
		/// AssignmentAwardData: 'TabletAwardData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { AwardCode: "", Name: "", Description: "", ImageName: "", Score: 0.0, TimesTakenCount: 0, Group: 0 } in Havana.<br/>
		/// </remarks>
		ITabletAwardData AssignmentAwardData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dependencies: 'TabletAwardData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletAwardData> Dependencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criterias: 'TabletAwardCriteria[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletAwardCriteria> Criterias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DogTags: 'TabletDogTagData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletDogTagData> DogTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
