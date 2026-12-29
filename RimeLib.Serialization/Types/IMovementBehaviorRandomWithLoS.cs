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
	/// MovementBehaviorRandomWithLoS, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of MovementBehaviorLOS.UpdatePeriod: 999.0 in Contact.<br/>
	/// </remarks>
	public interface IMovementBehaviorRandomWithLoS :
		IMovementBehaviorLOS
	{
		/// <remarks>
		/// Tests: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5 in Contact.<br/>
		/// </remarks>
		int Tests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationType: 'MovementBehaviorOrientationType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		MovementBehaviorOrientationType OrientationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 3.0 in Contact.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
