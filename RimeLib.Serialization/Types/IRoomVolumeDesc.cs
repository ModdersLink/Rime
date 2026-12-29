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
	/// RoomVolumeDesc, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond.<br/>
	/// </remarks>
	public interface IRoomVolumeDesc
	{
		/// <remarks>
		/// BoxTransform: 'LinearTransform' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond.<br/>
		/// </remarks>
		ILinearTransform BoxTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxHalfExtent: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 BoxHalfExtent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartVertexIndex: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint StartVertexIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VertexCount: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint VertexCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBoxVolume: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool IsBoxVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVisibleFromPlayer: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool IsVisibleFromPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
