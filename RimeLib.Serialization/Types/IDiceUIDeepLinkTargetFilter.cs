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
	/// DiceUIDeepLinkTargetFilter, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIDeepLinkTargetFilter
	{
		/// <remarks>
		/// Comparison: 'DiceUIDeepLinkTargetComparison' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { ComparisonType: 0, Target: null } in Casablanca, { Target: null, ComparisonType: 0 } in Kingston.<br/>
		/// </remarks>
		IDiceUIDeepLinkTargetComparison Comparison
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Operations: 'DiceUIDeepLinkFilterOperation[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IDiceUIDeepLinkFilterOperation> Operations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
