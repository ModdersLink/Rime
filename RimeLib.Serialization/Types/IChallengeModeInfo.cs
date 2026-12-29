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
	/// ChallengeModeInfo, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IChallengeModeInfo :
		IAsset
	{
		/// <remarks>
		/// ChallengePacks: 'ChallengePack[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IChallengePack?> ChallengePacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumRewinds: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 5 in NFS12.<br/>
		/// </remarks>
		uint NumRewinds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDifficulty: 'GameplayDifficulty' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IGameplayDifficulty? DefaultDifficulty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
