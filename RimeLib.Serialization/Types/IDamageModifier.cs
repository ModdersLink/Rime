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
	/// DamageModifier, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IDamageModifier :
		IDataContainer
	{
		/// <remarks>
		/// Damage: 'TinyPiecewiseLinearCurve' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
