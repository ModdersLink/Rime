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
	/// CharacterStateClimbingState, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateClimbingState
	{
		/// <remarks>
		/// ChildAbsoluteTime: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float ChildAbsoluteTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClimbingObjectHeight: 'Float32' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Walrus.<br/>
		/// </remarks>
		float ClimbingObjectHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClimbingRotation: 'Quat' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		IQuat ClimbingRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClimbingObjectPosition: 'Vec3' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		IVec3 ClimbingObjectPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
