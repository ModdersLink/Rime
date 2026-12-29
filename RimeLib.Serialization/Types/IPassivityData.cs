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
	/// PassivityData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IPassivityData
	{
		/// <remarks>
		/// PassiveDamageTime: 'PiecewiseLinearCurve' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { Points: null, InterpolateCurve: true } in Incom, Walrus.<br/>
		/// </remarks>
		IPiecewiseLinearCurve PassiveDamageTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveMovementTime: 'PiecewiseLinearCurve' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { Points: null, InterpolateCurve: true } in Incom, Walrus.<br/>
		/// </remarks>
		IPiecewiseLinearCurve PassiveMovementTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveMovementDist: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.5 in Incom, Walrus.<br/>
		/// </remarks>
		float PassiveMovementDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
