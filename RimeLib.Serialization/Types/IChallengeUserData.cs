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
	/// ChallengeUserData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IChallengeUserData :
		IDataContainer
	{
		/// <summary>
		/// The type of ChallengeUserData.ChallengeReward, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x65b414e7: '_type_0x65b414e7' from Dingo.<br/>
		/// _type_0xef0d4267: '_type_0xef0d4267' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ChallengeRewardUnion(_type_0x65b414e7, _type_0xef0d4267);

		/// <remarks>
		/// ChallengeId: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string ChallengeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeStatus: 'ChallengeStatus' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ChallengeStatus ChallengeStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeReward: '_type_0x65b414e7' in Dingo, '_type_0xef0d4267' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ChallengeRewardUnion ChallengeReward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
