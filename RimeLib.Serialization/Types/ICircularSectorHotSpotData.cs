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
	/// CircularSectorHotSpotData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of BaseHotSpotData.HotSpotType: 3 in Madden25.<br/>
	/// </remarks>
	public interface ICircularSectorHotSpotData :
		IBaseHotSpotData
	{
		/// <remarks>
		/// SectorAngleRad: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float SectorAngleRad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
