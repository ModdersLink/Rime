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
	/// AIJumpModifierBuffEffectData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IAIJumpModifierBuffEffectData :
		IBuffEffectData
	{
		/// <remarks>
		/// JumpData: 'AIJumpData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinRandomJumpTime: 0.0, ValidRandomJumpAngle: 0.3, MaxRandomJumpTime: 30.0, RandomDoubleJumpChance: 0.0, RandomJumpHeightMultiplier: 1.5, RandomDoubleJumpHeightMultiplier: 1.0, RandomDoubleJumpDistanceMultiplier: 2.0, AllowRandomJumping: false } in PVZGW3.<br/>
		/// </remarks>
		IAIJumpData JumpData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnFinish: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool ResetOnFinish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
