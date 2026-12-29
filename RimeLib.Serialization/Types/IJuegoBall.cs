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
	/// JuegoBall, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoBall
	{
		/// <remarks>
		/// LaunchData: 'JuegoBallLauncherVelocityData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0, z: 0.0 }, LinearVelocity: { x: 0.0, y: 0.0, z: 0.0 }, AngularVelocity: { x: 0.0, y: 0.0, z: 0.0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoBallLauncherVelocityData LaunchData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Steps: 'JuegoBallStepRef[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoBallStepRef?> Steps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallId: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint BallId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
