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
	/// EarlyWarningActionData, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Tunguska, Warsaw.<br/>
	/// Default of CommanderActionBaseData.ActionType: 9 in PVZGW1, Warsaw, 8 in Tunguska.<br/>
	/// </remarks>
	public interface IEarlyWarningActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// WarningPrefabBlueprint: 'PrefabBlueprint' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPrefabBlueprint? WarningPrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLive: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 30.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float TimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
