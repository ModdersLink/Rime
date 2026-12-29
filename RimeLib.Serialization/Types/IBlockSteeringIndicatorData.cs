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
	/// BlockSteeringIndicatorData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// Default of FootballIndicatorData.IndicatorType: 31 in Madden26.<br/>
	/// </remarks>
	public interface IBlockSteeringIndicatorData :
		IFootballIndicatorData
	{
		/// <remarks>
		/// ProjectedPathOffset: 'Vec3' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden26.<br/>
		/// </remarks>
		IVec3 ProjectedPathOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerScreenPos: 'Vec2' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden26.<br/>
		/// </remarks>
		IVec2 PlayerScreenPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectedPathScreenPos: 'Vec2' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden26.<br/>
		/// </remarks>
		IVec2 ProjectedPathScreenPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockResult: 'BlockSteeringResultEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		BlockSteeringResultEnum BlockResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
