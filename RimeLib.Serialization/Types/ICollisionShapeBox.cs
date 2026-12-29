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
	/// CollisionShapeBox, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// Default of CollisionShape.ShapeType: 4 in Beyond, 5 in Morrison.<br/>
	/// </remarks>
	public interface ICollisionShapeBox :
		ICollisionShape
	{
		/// <summary>
		/// The type of CollisionShapeBox.BoxSize, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Beyond.<br/>
		/// IVector3Provider?: 'Vector3Provider' from Morrison.<br/>
		/// </remarks>
		public union BoxSizeUnion(IVec3, IVector3Provider?);

		/// <remarks>
		/// BoxSize: 'Vec3' in Beyond, 'Vector3Provider' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, none in Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond.<br/>
		/// </remarks>
		BoxSizeUnion BoxSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePreviousFrameTransform: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IgnorePreviousFrameTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
