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
	/// AICommanderWhenWinningWeightEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAICommanderWhenWinningWeightEntityData :
		IAICommanderWeightEntityData
	{
		/// <remarks>
		/// WeightWhenWinning: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0 } in Glacier.<br/>
		/// </remarks>
		ITweakableInt WeightWhenWinning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightWhenNotWinning: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0 } in Glacier.<br/>
		/// </remarks>
		ITweakableInt WeightWhenNotWinning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagOwners: 'TeamId[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<TeamId> FlagOwners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
