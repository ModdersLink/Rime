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
	/// FBShapeInstanceData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IFBShapeInstanceData :
		IDataContainer
	{
		/// <remarks>
		/// ShapeData: 'FBConvexHullShapeData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFBConvexHullShapeData? ShapeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeType: 'PhysicsShapeType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 3 in Contact.<br/>
		/// </remarks>
		PhysicsShapeType ShapeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orientation: 'Quat' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Contact.<br/>
		/// </remarks>
		IQuat Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyIndexInPhysicsComponent: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2147483647 in Contact.<br/>
		/// </remarks>
		uint BodyIndexInPhysicsComponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Packed: 0 } in Contact.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
