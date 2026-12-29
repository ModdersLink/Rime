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
	/// PamRunnerKitMeta, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IPamRunnerKitMeta
	{
		/// <remarks>
		/// KitGuid: 'Guid' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Pamplona.<br/>
		/// </remarks>
		Guid KitGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitTypeGuid: 'Guid' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Pamplona.<br/>
		/// </remarks>
		Guid KitTypeGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardDescriptionSid: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string RewardDescriptionSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rewards: 'PamRunnerKitRewardMeta[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamRunnerKitRewardMeta> Rewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
