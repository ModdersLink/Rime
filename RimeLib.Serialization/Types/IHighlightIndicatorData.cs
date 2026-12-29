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
	/// HighlightIndicatorData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of FootballIndicatorData.IndicatorType: 26 in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IHighlightIndicatorData :
		IFootballIndicatorData
	{
		/// <remarks>
		/// HighlightColor: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 HighlightColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
