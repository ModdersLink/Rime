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
	/// ProjectileExpressionFeatureAssetBase, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IProjectileExpressionFeatureAssetBase :
		ISyncedStateListDescriptorProvider
	{
		/// <remarks>
		/// PresentationExpression: 'ProjectilePresentationExpressionGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProjectilePresentationExpressionGraph? PresentationExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationExpression: 'ProjectileSimulationExpressionGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProjectileSimulationExpressionGraph? SimulationExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
