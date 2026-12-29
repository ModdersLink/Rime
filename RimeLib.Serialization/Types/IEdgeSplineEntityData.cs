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
	/// EdgeSplineEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IEdgeSplineEntityData :
		IBeyondSplineEntityData,
		IDylanSplineEntityData
	{
		/// <summary>
		/// The type of EdgeSplineEntityData.SplineType, which differs between games.
		/// </summary>
		/// <remarks>
		/// BeyondSplineType: 'BeyondSplineType' from Beyond.<br/>
		/// int: 'Int32' from Morrison.<br/>
		/// </remarks>
		public union SplineTypeUnion(BeyondSplineType, int);

		/// <remarks>
		/// SurfaceNormals: 'Vec3[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Homogeneous in Morrison.<br/>
		/// </remarks>
		IList<IVec3> SurfaceNormals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiscreteSurfaceNormals: 'Vec3[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IVec3> DiscreteSurfaceNormals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplineType: 'BeyondSplineType' in Beyond, 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, -1 in Morrison.<br/>
		/// </remarks>
		new SplineTypeUnion SplineType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
