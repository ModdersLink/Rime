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
	/// RedirectData, declared in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Kingston, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IRedirectData
	{
		/// <remarks>
		/// SourceVelocity: 'QuantityAxisPair' in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Kingston, Tunguska, Whiteshark.<br/>
		/// Default: { Quantity: 0, Axis: 0 } in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IQuantityAxisPair SourceVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestinationOffset: 'QuantityAxisPair' in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Kingston, Tunguska, Whiteshark.<br/>
		/// Default: { Quantity: 0, Axis: 0 } in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IQuantityAxisPair DestinationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inertia: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.9 in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Inertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConversionRate: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ConversionRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
