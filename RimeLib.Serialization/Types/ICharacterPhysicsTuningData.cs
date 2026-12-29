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
	/// CharacterPhysicsTuningData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface ICharacterPhysicsTuningData :
		IAsset
	{
		/// <remarks>
		/// ConditionData: 'PVZCharacterStateConditionData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MaxInAirJumps: 0 } in PVZGW3.<br/>
		/// </remarks>
		IPVZCharacterStateConditionData ConditionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// States: 'PVZCharacterStateData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IPVZCharacterStateData?> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultState: 'FBCharacterStateType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -669625396 in PVZGW3.<br/>
		/// </remarks>
		FBCharacterStateType DefaultState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
