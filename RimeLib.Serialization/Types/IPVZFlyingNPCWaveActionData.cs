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
	/// PVZFlyingNPCWaveActionData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// Default of PVZCommanderActionBaseData.ActionType: 4 in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZFlyingNPCWaveActionData :
		IPVZCommanderActionBaseData
	{
		/// <remarks>
		/// GunshipPrefabBlueprint: 'PrefabBlueprint' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IPrefabBlueprint? GunshipPrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
