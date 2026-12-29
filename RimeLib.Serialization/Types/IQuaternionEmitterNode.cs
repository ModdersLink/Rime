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
	/// QuaternionEmitterNode, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IQuaternionEmitterNode :
		IQuatEmitterNode
	{
		/// <remarks>
		/// Forward: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0 } in Roboto.<br/>
		/// </remarks>
		IVec3 Forward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Up: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Roboto.<br/>
		/// </remarks>
		IVec3 Up
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Left: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0 } in Roboto.<br/>
		/// </remarks>
		IVec3 Left
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
