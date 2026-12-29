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
	/// DicePhysicsComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDicePhysicsComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// VelocityDampingOutput: 'MotionMachinePublicFloatChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicFloatChannelData? VelocityDampingOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsConfig: 'PhysicsConfigData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IPhysicsConfigData? PhysicsConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
