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
	/// HotPursuitGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModeAsset.GameModeType: 16 in Excalibur.<br/>
	/// Default of GameModeAsset.DisplayEventType: 23 in Excalibur.<br/>
	/// Default of GameModeAsset.GadgetEnabledState: 0 in Excalibur.<br/>
	/// </remarks>
	public interface IHotPursuitGameModeAsset :
		IParentGameModeAsset
	{
		/// <remarks>
		/// BustingRulesForChildMode: 'BustingAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IBustingAsset? BustingRulesForChildMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeFromStartUntilGadgetsAreAvailable: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 20.0 in Excalibur.<br/>
		/// </remarks>
		float TimeFromStartUntilGadgetsAreAvailable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CatchUpMechanicCooldown: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 5.0 in Excalibur.<br/>
		/// </remarks>
		float CatchUpMechanicCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeFromStartUntilCatchUpIsAvailable: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 20.0 in Excalibur.<br/>
		/// </remarks>
		float TimeFromStartUntilCatchUpIsAvailable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
