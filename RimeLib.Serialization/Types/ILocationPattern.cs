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
	/// LocationPattern, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ILocationPattern :
		ILocationSelectionBase
	{
		/// <remarks>
		/// Locations: 'Vec2[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IVec2> Locations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnappedPositionTolerance: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 SnappedPositionTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YOffset: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float YOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPathfindingDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float MinPathfindingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPathfindingDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float MaxPathfindingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceLocation: 'LocationPatternReference' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		LocationPatternReference ReferenceLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
