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
	/// CreaturePlayAnimationWaypointData, declared in Incom, Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Pamplona, Walrus.<br/>
	/// Default of CreatureMoveWaypointData.OverrideCreatureAngle: true in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICreaturePlayAnimationWaypointData :
		ICreatureMoveWaypointData
	{
		/// <remarks>
		/// AlignJoint: 'CString' in Incom, Pamplona, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Pamplona, Walrus.<br/>
		/// Default: "" in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		string AlignJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayAnimation: 'PlayAnimationData' in Incom, Pamplona, Walrus.<br/>
		/// Flags: none in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IPlayAnimationData? PlayAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignTransform: 'LinearTransform' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Pamplona, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		ILinearTransform AlignTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterPosition: 'Vec3' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Pamplona, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IVec3 EnterPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitPosition: 'Vec3' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Pamplona, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IVec3 ExitPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopAtWaypoint: 'Boolean' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Walrus.<br/>
		/// Default: false in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		bool StopAtWaypoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
