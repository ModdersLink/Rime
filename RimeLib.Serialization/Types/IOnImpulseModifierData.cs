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
	/// OnImpulseModifierData, declared in Casablanca, Havana, Kingston, Pamplona, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Kingston, ValueType in Havana, Pamplona, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IOnImpulseModifierData
	{
		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Casablanca, Havana, Kingston, Pamplona, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, Havana, Kingston, Pamplona, Tunguska, Warsaw.<br/>
		/// Default: { Packed: 0 } in Casablanca, Havana, Kingston, Pamplona, Tunguska, Warsaw.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnitudeScale: 'Float32' in Casablanca, Havana, Kingston, Pamplona, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Pamplona, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, Havana, Kingston, Pamplona, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MagnitudeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
