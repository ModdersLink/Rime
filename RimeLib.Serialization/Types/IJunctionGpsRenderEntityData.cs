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
	/// JunctionGpsRenderEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IJunctionGpsRenderEntityData :
		IEntityData
	{
		/// <remarks>
		/// SpeedDangerLevel: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float SpeedDangerLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HalfExtents: 'Vec3' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IVec3 HalfExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDangerColor: 'Vec3' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.5, y: 0.5, z: 0.5 } in Jupiter.<br/>
		/// </remarks>
		IVec3 MaxDangerColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDangerColor: 'Vec3' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.5, y: 0.5, z: 0.5 } in Jupiter.<br/>
		/// </remarks>
		IVec3 MinDangerColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloorGps: 'FloorGpsRenderData' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { RepeatingLength: 0.0, Texture: null, ShouldRender: false } in Jupiter.<br/>
		/// </remarks>
		IFloorGpsRenderData FloorGps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WallGps: 'WallGpsRenderData' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { RepeatingLength: 0.0, WallHeight: 0.0, WallHeightAboveRoad: 0.0, Texture: null, ShouldRender: false } in Jupiter.<br/>
		/// </remarks>
		IWallGpsRenderData WallGps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
