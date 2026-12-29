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
	/// FifaDebugIndividualCrowdSpawnerData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IFifaDebugIndividualCrowdSpawnerData :
		IDataContainer
	{
		/// <remarks>
		/// SpawnerData: 'FifaDebugIndividualCrowdData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IFifaDebugIndividualCrowdData?> SpawnerData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
