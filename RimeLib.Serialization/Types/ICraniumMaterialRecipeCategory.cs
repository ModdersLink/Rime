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
	/// CraniumMaterialRecipeCategory, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumMaterialRecipeCategory :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Decals: 'CraniumDecalBase[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumDecalBase?> Decals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string CategoryName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Levels: 'CraniumAdjustmentLevels' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OutWhitePoint: 1.0, OutBlackPoint: 0.0, InBlackPoint: 0.0, InWhitePoint: 1.0, InMidTone: 1.0 } in FC25, { OutWhitePoint: 0.0, OutBlackPoint: 0.0, InBlackPoint: 0.0, InWhitePoint: 0.0, InMidTone: 0.0 } in FC26.<br/>
		/// </remarks>
		ICraniumAdjustmentLevels Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HSL: 'CraniumAdjustmentHSL' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } in FC25, { Lightness: 0.0, Hue: 0.0, Saturation: 0.0 } in FC26.<br/>
		/// </remarks>
		ICraniumAdjustmentHSL HSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalCategoryId: 'CraniumDecalCategoryId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumDecalCategoryId? DecalCategoryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
