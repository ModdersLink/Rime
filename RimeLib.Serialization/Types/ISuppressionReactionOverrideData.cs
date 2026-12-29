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
	/// SuppressionReactionOverrideData, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Kingston, Tunguska.<br/>
	/// </remarks>
	public interface ISuppressionReactionOverrideData
	{
		/// <remarks>
		/// SuppressionType: 'SuppressionType' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		SuppressionType SuppressionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reaction: 'SuppressionReactionData' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { SuppressionHighThreshold: 0.2, SuppressionLowThreshold: 0.1, SuppressionUIThreshold: 0.15 } in Casablanca, Tunguska, { SuppressionUIThreshold: 0.15, SuppressionHighThreshold: 0.2, SuppressionLowThreshold: 0.1 } in Kingston.<br/>
		/// </remarks>
		ISuppressionReactionData Reaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
