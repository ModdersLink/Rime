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
	/// GolfSimulationAISelectionInfo, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSimulationAISelectionInfo :
		IDataContainer
	{
		/// <remarks>
		/// SelectionTours: 'GolfSimulationAIElectedTours' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { ElectedTours: null } in Talladega.<br/>
		/// </remarks>
		IGolfSimulationAIElectedTours SelectionTours
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumGolfersToSelect: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int NumGolfersToSelect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionCriteria: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int SelectionCriteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
