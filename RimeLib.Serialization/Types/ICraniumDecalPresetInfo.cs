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
	/// CraniumDecalPresetInfo, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumDecalPresetInfo :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PresetAdjustments: 'CraniumCommonAdjustments' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Recolor: { RecolorTertiary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorPrimary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorSecondary: { x: 1.0, y: 1.0, z: 1.0 } }, Transform: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 }, HSL: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } } in FC25, { Recolor: { RecolorTertiary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorPrimary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorSecondary: { x: 1.0, y: 1.0, z: 1.0 } }, HSL: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } } in FC26.<br/>
		/// </remarks>
		ICraniumCommonAdjustments PresetAdjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// categoryInfo: 'CraniumDecalCategory' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumDecalCategory? categoryInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalInfoId: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string DecalInfoId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalTemplate: 'CraniumDecalBase' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumDecalBase? DecalTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombineHSL: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool CombineHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombineTransform: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool CombineTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'CraniumTransform2D' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 } in FC26.<br/>
		/// </remarks>
		ICraniumTransform2D Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
