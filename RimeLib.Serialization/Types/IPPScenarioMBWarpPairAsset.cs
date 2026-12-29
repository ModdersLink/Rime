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
	/// PPScenarioMBWarpPairAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPPScenarioMBWarpPairAsset :
		IAntAsset
	{
		/// <remarks>
		/// WinnerMBWarp: 'MomentumBasedWarpControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IMomentumBasedWarpControllerAsset? WinnerMBWarp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoserMBWarp: 'MomentumBasedWarpControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IMomentumBasedWarpControllerAsset? LoserMBWarp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
