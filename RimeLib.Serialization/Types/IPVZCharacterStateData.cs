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
	/// PVZCharacterStateData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZCharacterStateData :
		IDataContainer
	{
		/// <remarks>
		/// PoseInfo: 'PVZCharacterStatePoseInfo[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IPVZCharacterStatePoseInfo?> PoseInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentState: 'FBCharacterStateType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -669625396 in PVZGW3.<br/>
		/// </remarks>
		FBCharacterStateType CurrentState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
