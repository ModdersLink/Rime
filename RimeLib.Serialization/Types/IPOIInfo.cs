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
	/// POIInfo, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IPOIInfo
	{
		/// <remarks>
		/// POIPos: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 POIPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoiType: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int PoiType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
