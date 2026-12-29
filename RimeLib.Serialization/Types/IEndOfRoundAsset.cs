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
	/// EndOfRoundAsset, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IEndOfRoundAsset :
		IAsset
	{
		/// <remarks>
		/// AwayBonus: 'AwayBonusData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAwayBonusData? AwayBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VictoryBonus: 'VictoryBonusData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IVictoryBonusData? VictoryBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
