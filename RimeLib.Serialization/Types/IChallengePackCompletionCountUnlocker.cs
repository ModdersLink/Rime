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
	/// ChallengePackCompletionCountUnlocker, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IChallengePackCompletionCountUnlocker :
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
		/// CompletionCount: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint CompletionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
