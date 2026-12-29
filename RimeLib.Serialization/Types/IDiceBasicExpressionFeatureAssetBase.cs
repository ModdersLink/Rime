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
	/// DiceBasicExpressionFeatureAssetBase, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceBasicExpressionFeatureAssetBase :
		ISyncedStateListDescriptorProvider
	{
		/// <remarks>
		/// PresentationExpression: 'DiceBasicPresentationExpressionGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceBasicPresentationExpressionGraph? PresentationExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationExpression: 'DiceBasicSimulationExpressionGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceBasicSimulationExpressionGraph? SimulationExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
