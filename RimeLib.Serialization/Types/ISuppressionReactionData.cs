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
	/// SuppressionReactionData, declared in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Glacier, Havana, Kingston, Tunguska, Warsaw, Whiteshark, ValueType in MOHW, Venice.<br/>
	/// </remarks>
	public interface ISuppressionReactionData
	{
		/// <remarks>
		/// SuppressionHighThreshold: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.2 in Casablanca, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionHighThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionLowThreshold: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.1 in Casablanca, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionLowThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionUIThreshold: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.15 in Casablanca, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionUIThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionMaxThreshold: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 100.0 in Glacier.<br/>
		/// </remarks>
		float SuppressionMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionMinThreshold: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10.0 in Glacier.<br/>
		/// </remarks>
		float SuppressionMinThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
