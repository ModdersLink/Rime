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
	/// DeployDataClass, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IDeployDataClass :
		IDataContainer
	{
		/// <remarks>
		/// DeployAntBinding: 'PamCreatureDeployBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { DeployTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PrevAlertMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentAlertMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAlertMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamCreatureDeployBinding DeployAntBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef DeployContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
