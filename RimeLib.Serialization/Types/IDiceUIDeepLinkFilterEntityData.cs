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
	/// DiceUIDeepLinkFilterEntityData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIDeepLinkFilterEntityData :
		IEntityData
	{
		/// <remarks>
		/// Filter: 'DiceUIDeepLinkTargetFilter' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { Comparison: { ComparisonType: 0, Target: null }, Operations: null } in Casablanca, { Comparison: { Target: null, ComparisonType: 0 }, Operations: null } in Kingston.<br/>
		/// </remarks>
		IDiceUIDeepLinkTargetFilter Filter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Link: 'DiceUIDeepLinkObject' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IDiceUIDeepLinkObject? Link
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideComparisonTarget: 'DiceUIDeepLinkTargetAssetBase' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IDiceUIDeepLinkTargetAssetBase? OverrideComparisonTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
