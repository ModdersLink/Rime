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
	/// HighValueTargetActionData, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Tunguska, Warsaw.<br/>
	/// Default of CommanderActionBaseData.ActionType: 14 in PVZGW1, Warsaw, 13 in Tunguska.<br/>
	/// </remarks>
	public interface IHighValueTargetActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// HVTPrefabBlueprint: 'PrefabBlueprint' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPrefabBlueprint? HVTPrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
