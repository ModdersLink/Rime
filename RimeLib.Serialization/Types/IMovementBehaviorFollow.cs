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
	/// MovementBehaviorFollow, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMovementBehaviorFollow :
		IMEMovementBehavior
	{
		/// <remarks>
		/// Leader: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? Leader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceOff: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float MaxDistanceOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightOff: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 3.0 in Contact.<br/>
		/// </remarks>
		float MaxHeightOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowMoverSpec: 'FollowMoverSpec' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { formation: 0, followDistance: 1.0, arcSpread: 30.0, distanceToStartPreciseTracking: 3.0, pushThroughCrowdAtGoal: false } in Contact.<br/>
		/// </remarks>
		IFollowMoverSpec FollowMoverSpec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
