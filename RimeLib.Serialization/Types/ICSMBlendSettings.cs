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
	/// CSMBlendSettings, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, ValueType in Morrison.<br/>
	/// </remarks>
	public interface ICSMBlendSettings
	{
		/// <remarks>
		/// DofWeightCurves: 'AntRef' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef DofWeightCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendAsset: 'AntRef' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef BlendAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendTime: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0.3 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float BlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendType: 'BWCSMStateBlendType' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 1 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		BWCSMStateBlendType BlendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvaluateTagsDuringBlend: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool EvaluateTagsDuringBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverriddenBlendAssetBlendTime: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool OverriddenBlendAssetBlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
