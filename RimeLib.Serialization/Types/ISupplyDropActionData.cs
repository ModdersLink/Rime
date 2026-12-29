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
	/// SupplyDropActionData, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Tunguska, Warsaw.<br/>
	/// Default of CommanderActionBaseData.ActionType: 3 in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISupplyDropActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// CratePrefabBlueprint: 'PrefabBlueprint' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPrefabBlueprint? CratePrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrateTimeToLive: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 300.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float CrateTimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
