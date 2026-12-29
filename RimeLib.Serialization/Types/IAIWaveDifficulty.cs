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
	/// AIWaveDifficulty, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IAIWaveDifficulty :
		IDataContainer
	{
		/// <remarks>
		/// SoldierMods: 'DynamicDifficultyModifiers' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2.<br/>
		/// Default: { GlobalResistance: 1.0, GlobalDamage: 1.0 } in PVZGW1, { GlobalResistance: 1.0, GlobalDamage: 1.0, GlobalHealth: 1.0 } in PVZGW2.<br/>
		/// </remarks>
		IDynamicDifficultyModifiers SoldierMods
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
