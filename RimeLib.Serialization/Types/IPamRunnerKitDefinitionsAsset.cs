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
	/// PamRunnerKitDefinitionsAsset, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamRunnerKitDefinitionsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Kits: 'PamRunnerKitData[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamRunnerKitData?> Kits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitTypes: 'PamRunnerKitTypeData[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamRunnerKitTypeData?> KitTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialRewards: 'PamRunnerKitInitialRewardsData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamRunnerKitInitialRewardsData? InitialRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
