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
	/// EcsSwarmCarAvoidanceComponent, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsSwarmCarAvoidanceComponent :
		IEcsComponent
	{
		/// <remarks>
		/// AvoidanceEnabled: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool AvoidanceEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceDistanceRange: 'Vec2' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.4, y: 2.0 } in FC25, FC26, Madden25, { X: 0.4, Y: 2.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 AvoidanceDistanceRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
