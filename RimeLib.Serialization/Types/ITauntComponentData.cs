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
	/// TauntComponentData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITauntComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// TauntInputSlots: 'TauntInput[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<ITauntInput> TauntInputSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Taunts: 'TauntEntry[]' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<ITauntEntry> Taunts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TauntingInputRestrictions: 'InputRestrictionAsset' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IInputRestrictionAsset? TauntingInputRestrictions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TauntBinding: 'TauntCommonBinding' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { IsPlaying: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Start: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceStop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Length: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TauntID: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, PVZGW3, { IsPlaying: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Start: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceStop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Length: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TauntID: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TauntTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2.<br/>
		/// </remarks>
		ITauntCommonBinding TauntBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictAIMovement: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool RestrictAIMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TauntIndex: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint TauntIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
