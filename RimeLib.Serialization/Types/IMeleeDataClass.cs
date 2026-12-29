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
	/// MeleeDataClass, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IMeleeDataClass :
		IDataContainer
	{
		/// <remarks>
		/// MeleeAntBinding: 'PamCreatureMeleeBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleePermitted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeReach: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleePhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamCreatureMeleeBinding MeleeAntBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleAttackAntBinding: 'PamCreatureMeleeBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleePermitted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeReach: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleePhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamCreatureMeleeBinding IdleAttackAntBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef MeleeContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleAttackContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef IdleAttackContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
