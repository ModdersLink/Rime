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
	/// SoldierLoadoutOverride, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ISoldierLoadoutOverride
	{
		/// <remarks>
		/// UseOverrideTweakable: 'TweakableBool' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Glacier.<br/>
		/// </remarks>
		ITweakableBool UseOverrideTweakable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Loadouts: 'SoldierLoadoutAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISoldierLoadoutAsset?> Loadouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
