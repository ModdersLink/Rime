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
	/// WaterShapeData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IWaterShapeData :
		IVolumeVectorShapeData
	{
		/// <remarks>
		/// Bounds: 'AreaBounds' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 } } in Casablanca.<br/>
		/// </remarks>
		IAreaBounds Bounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
