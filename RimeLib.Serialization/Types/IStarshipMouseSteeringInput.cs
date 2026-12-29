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
	/// StarshipMouseSteeringInput, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipMouseSteeringInput :
		IDataContainer
	{
		/// <remarks>
		/// MouseStrengthCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? MouseStrengthCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DampingAngleThreshold: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 3.0 in Incom.<br/>
		/// </remarks>
		float DampingAngleThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDamping: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool HasDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
