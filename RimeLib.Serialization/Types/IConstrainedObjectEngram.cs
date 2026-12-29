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
	/// ConstrainedObjectEngram, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IConstrainedObjectEngram :
		IEngram
	{
		/// <remarks>
		/// IsLocked: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool IsLocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetToEntityToDrag: 'LinearTransform' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond.<br/>
		/// </remarks>
		ILinearTransform OffsetToEntityToDrag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnPosition: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 SpawnPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
