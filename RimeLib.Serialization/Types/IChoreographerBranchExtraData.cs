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
	/// ChoreographerBranchExtraData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IChoreographerBranchExtraData :
		IDataContainer
	{
		/// <remarks>
		/// BranchInWindowTag: 'ChoreographerBranchInWindowTag' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Blittable in Morrison.<br/>
		/// Default: { Name: "", Hash: 0 } in Beyond, { Hash: 0 } in Morrison.<br/>
		/// </remarks>
		IChoreographerBranchInWindowTag BranchInWindowTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideBlendOutSettings: 'CSMBlendSettings' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { DofWeightCurves: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Beyond, { DofWeightCurves: { AssetRef: null }, BlendAsset: { AssetRef: null }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Morrison.<br/>
		/// </remarks>
		ICSMBlendSettings OverrideBlendOutSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideBlendInSettings: 'CSMBlendSettings' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { DofWeightCurves: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Beyond, { DofWeightCurves: { AssetRef: null }, BlendAsset: { AssetRef: null }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Morrison.<br/>
		/// </remarks>
		ICSMBlendSettings OverrideBlendInSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartOffset: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float StartOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOverrideBlendInSettings: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool UseOverrideBlendInSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOverrideBlendOutSettings: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool UseOverrideBlendOutSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddBranchOwnerElapsedTime: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool AddBranchOwnerElapsedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
