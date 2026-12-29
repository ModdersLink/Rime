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
	/// ChallengePackCompletionUnlocker, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IChallengePackCompletionUnlocker :
		IUnlocker
	{
		/// <remarks>
		/// ChallengePack: 'ChallengePack' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IChallengePack? ChallengePack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Medal: 'ChallengeMedal' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 4 in NFS12.<br/>
		/// </remarks>
		ChallengeMedal Medal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
