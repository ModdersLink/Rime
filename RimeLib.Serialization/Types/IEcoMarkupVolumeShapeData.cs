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
	/// EcoMarkupVolumeShapeData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoMarkupVolumeShapeData :
		IAnchorMarkupVolumeShapeData
	{
		/// <remarks>
		/// DelaunayGeometry: 'DelaunayGeometryData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDelaunayGeometryData? DelaunayGeometry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint ShapeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
