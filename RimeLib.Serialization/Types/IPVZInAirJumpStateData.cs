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
	/// PVZInAirJumpStateData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// Default of PVZCharacterStateData.CurrentState: 428536183 in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZInAirJumpStateData :
		IPVZCharacterStateData
	{
		/// <remarks>
		/// JumpHeight: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float JumpHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
