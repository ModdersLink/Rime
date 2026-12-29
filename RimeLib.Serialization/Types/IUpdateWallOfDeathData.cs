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
	/// UpdateWallOfDeathData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// Default of UpdateCollisionData.CollisionRadiusFactor: 0.0 in Casablanca.<br/>
	/// Default of UpdateCollisionData.Method: 0 in Casablanca.<br/>
	/// Default of UpdateCollisionData.SnapRelativeOffsetFactor: 0.0 in Casablanca.<br/>
	/// Default of UpdateCollisionData.SnapOnTerrain: true in Casablanca.<br/>
	/// </remarks>
	public interface IUpdateWallOfDeathData :
		IUpdateCollisionData
	{
		/// <remarks>
		/// Orientation: 'WallOfDeathOrientation' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1 in Casablanca.<br/>
		/// </remarks>
		WallOfDeathOrientation Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
