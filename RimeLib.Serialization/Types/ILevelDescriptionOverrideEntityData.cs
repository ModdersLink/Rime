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
	/// LevelDescriptionOverrideEntityData, declared in Casablanca, Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ILevelDescriptionOverrideEntityData :
		IEntityData
	{
		/// <remarks>
		/// Components: 'LevelDescriptionComponent[]' in Casablanca, Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ILevelDescriptionComponent?> Components
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
