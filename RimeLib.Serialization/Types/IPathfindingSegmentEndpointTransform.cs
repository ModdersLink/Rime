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
	/// PathfindingSegmentEndpointTransform, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IPathfindingSegmentEndpointTransform :
		ICSMTransformProvider
	{
		/// <remarks>
		/// GoalPosition: 'TransformProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITransformProvider? GoalPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorridorRadius: 'FloatProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFloatProvider? CorridorRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
