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
	/// AIDifficultyOverride, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IAIDifficultyOverride :
		IDataContainer
	{
		/// <summary>
		/// The type of AIDifficultyOverride.Difficulty, which differs between games.
		/// </summary>
		/// <remarks>
		/// Difficulty: 'Difficulty' from PVZGW2.<br/>
		/// PVZDifficulty: 'PVZDifficulty' from PVZGW3.<br/>
		/// </remarks>
		public union DifficultyUnion(Difficulty, PVZDifficulty);

		/// <remarks>
		/// Difficulty: 'Difficulty' in PVZGW2, 'PVZDifficulty' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		DifficultyUnion Difficulty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIData: 'AIDifficultyData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAIDifficultyData? AIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
