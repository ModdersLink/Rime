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
	/// DiceExpressionFeatureList, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IDiceExpressionFeatureList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SubSystemsUsedInFeatureList: 'DiceExpressionSubSystem[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<DiceExpressionSubSystem> SubSystemsUsedInFeatureList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FeatureAssets: 'DiceExpressionSingleFeature[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceExpressionSingleFeature?> FeatureAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Features: 'DiceExpressionFeature[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceExpressionFeature> Features
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
