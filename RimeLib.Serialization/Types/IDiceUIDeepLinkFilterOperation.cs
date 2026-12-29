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
	/// DiceUIDeepLinkFilterOperation, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIDeepLinkFilterOperation
	{
		/// <remarks>
		/// OperationType: 'DiceUIDeepLinkFilterOperationType' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		DiceUIDeepLinkFilterOperationType OperationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
	}
}
