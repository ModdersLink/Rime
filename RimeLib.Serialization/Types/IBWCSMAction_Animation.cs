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
	/// BWCSMAction_Animation, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// Default of BWCSMAction.SuppressClientServerDeSyncWarning: true in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_Animation :
		IBWCSMAction
	{
		/// <remarks>
		/// AntEvaluatorAsset: 'BWTimelineAntEvaluatorAsset' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IBWTimelineAntEvaluatorAsset? AntEvaluatorAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationType: 'CSMAnimationType' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ICSMAnimationType? AnimationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entities: 'EntityProvider[]' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IList<IEntityProvider?> Entities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOutSettings: 'CSMBlendSettings' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, none in Morrison.<br/>
		/// Default: { DofWeightCurves: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Beyond, { BlendAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BlendTime: 0.3, BlendType: 1, DofWeightCurves: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OverriddenBlendAssetBlendTime: false, EvaluateTagsDuringBlend: false } in Contact, { DofWeightCurves: { AssetRef: null }, BlendAsset: { AssetRef: null }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Morrison.<br/>
		/// </remarks>
		ICSMBlendSettings BlendOutSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationSettings: 'CSMAnimationSettings' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, none in Morrison.<br/>
		/// Default: { AnimationController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendMaskAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, StartOffset: 0.0, Rate: 1.0, Mirror: false, Looping: false } in Beyond, { AnimationController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BlendMaskAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StartOffset: 0.0, Rate: 1.0, ExtractVelocity: false, Looping: false, Mirror: false } in Contact, { BlendMaskAsset: { AssetRef: null }, AnimationController: { AssetRef: null }, StartOffset: 0.0, Rate: 1.0, Mirror: false, Looping: false } in Morrison.<br/>
		/// </remarks>
		ICSMAnimationSettings AnimationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInSettings: 'CSMBlendSettings' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, none in Morrison.<br/>
		/// Default: { DofWeightCurves: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Beyond, { BlendAsset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BlendTime: 0.3, BlendType: 1, DofWeightCurves: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OverriddenBlendAssetBlendTime: false, EvaluateTagsDuringBlend: false } in Contact, { DofWeightCurves: { AssetRef: null }, BlendAsset: { AssetRef: null }, BlendTime: 0.3, BlendType: 1, EvaluateTagsDuringBlend: false, OverriddenBlendAssetBlendTime: false } in Morrison.<br/>
		/// </remarks>
		ICSMBlendSettings BlendInSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animatable: 'Int32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		int Animatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BakedTrajectoryDataIndex: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		int BakedTrajectoryDataIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationController: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef AnimationController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumerationValue_TEMP: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int EnumerationValue_TEMP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartOffset: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float StartOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInTime: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.1 in DAI.<br/>
		/// </remarks>
		float BlendInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInType: 'BWCSMStateBlendType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		BWCSMStateBlendType BlendInType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofWeightCurves: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef DofWeightCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rate: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float Rate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Looping: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Looping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mirror: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Mirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableAnimationCulling: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ForceDisableAnimationCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewOnly: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool PreviewOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
