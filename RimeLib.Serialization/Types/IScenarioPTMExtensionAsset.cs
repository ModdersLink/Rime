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
	/// ScenarioPTMExtensionAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IScenarioPTMExtensionAsset :
		IScenarioBoundExtensionAsset
	{
		/// <remarks>
		/// PTMBindings: 'ScenarioPTMExtensionBindingAsset[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IScenarioPTMExtensionBindingAsset?> PTMBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PTMMatchController: 'PTMMatchAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IPTMMatchAsset? PTMMatchController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionFlags: 'ScenarioPTMOptions' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		ScenarioPTMOptions OptionFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PTMDatabase: 'PTMMasterDatabaseAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IPTMMasterDatabaseAsset? PTMDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpParams: 'PTMWarpParamsAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IPTMWarpParamsAsset? WarpParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioDbEntryOffsets: 'UInt32[]' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IList<uint> ScenarioDbEntryOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioEntryToPtmEntry: 'UInt32[]' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IList<uint> ScenarioEntryToPtmEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CostFailureThreshold: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.0 in FC25, Morrison.<br/>
		/// </remarks>
		float CostFailureThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CostMaxPenaltyThreshold: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 50.0 in FC25, Morrison.<br/>
		/// </remarks>
		float CostMaxPenaltyThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseMatchSlotsMask: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0 in FC25, Morrison.<br/>
		/// </remarks>
		uint PoseMatchSlotsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScorePenaltyMax: 'UInt8' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 128 in FC25, Morrison.<br/>
		/// </remarks>
		byte ScorePenaltyMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
