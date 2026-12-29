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
	/// AIVaultData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAIVaultData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// VaultBinding: 'AILocoVaultBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { TriggerVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsVaulting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceBeforeVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LengthOfVaultableObject: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceAfterVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAILocoVaultBinding VaultBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultDatabase: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef VaultDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvaluationData: 'AIAnimationEvaluationData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIAnimationEvaluationData? EvaluationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultInstances: 'AIVaultAnimationInstance[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IAIVaultAnimationInstance> VaultInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
