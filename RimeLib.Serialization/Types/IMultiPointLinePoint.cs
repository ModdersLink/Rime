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
	/// MultiPointLinePoint, declared in Havana, NFS12, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Havana, PVZGW2, ValueType in NFS12, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IMultiPointLinePoint
	{
		/// <remarks>
		/// Point: 'Vec2' in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec2 Point
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineType: 'MultiPointLineType' in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW2, PVZGW3, none in NFS12.<br/>
		/// Default: 0 in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		MultiPointLineType LineType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurveScale: 'Float32' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float CurveScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRegionBoundary: 'Boolean' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW2, PVZGW3.<br/>
		/// Default: false in Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IsRegionBoundary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
