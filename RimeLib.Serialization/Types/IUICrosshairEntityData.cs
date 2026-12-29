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
	/// UICrosshairEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IUICrosshairEntityData :
		IEntityData
	{
		/// <remarks>
		/// BaseFOV: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 55.0 in Incom.<br/>
		/// </remarks>
		float BaseFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShipTransform: 'LinearTransform' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom.<br/>
		/// </remarks>
		ILinearTransform ShipTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPosition: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom.<br/>
		/// </remarks>
		IVec3 TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Size: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float Size
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFOVScaling: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool EnableFOVScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
