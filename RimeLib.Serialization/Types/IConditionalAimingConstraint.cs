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
	/// ConditionalAimingConstraint, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IConditionalAimingConstraint
	{
		/// <remarks>
		/// ShouldConstrainChannel: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? ShouldConstrainChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstraint: 'AimingConstraintsData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MinPitch: -45.0, MaxPitch: 45.0, MinYaw: -180.0, MaxYaw: 180.0 } in Glacier.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
