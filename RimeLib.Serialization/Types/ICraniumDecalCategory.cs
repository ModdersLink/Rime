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
	/// CraniumDecalCategory, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumDecalCategory :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// BundleRefTables: 'BundleRefTable[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IBundleRefTable?> BundleRefTables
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
		/// DecalConstraints: 'CraniumDecalConstraints' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumDecalConstraints? DecalConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorMapCustomBlendDesc: 'CraniumCustomBlendDesc' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { BlendOpAlpha: 0, DestBlendAlpha: 1, BlendOp: 0, SrcBlend: 4, DestBlend: 5, SrcBlendAlpha: 1 } in FC25, { BlendOpAlpha: 0, DestBlendAlpha: -960769675, BlendOp: -1, SrcBlend: 4, DestBlend: 5, SrcBlendAlpha: 2043877305 } in FC26.<br/>
		/// </remarks>
		ICraniumCustomBlendDesc ColorMapCustomBlendDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalMapBlendMode: 'CraniumBlendMode' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 9 in FC25, FC26.<br/>
		/// </remarks>
		CraniumBlendMode NormalMapBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightMapBlendMode: 'CraniumBlendMode' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 9 in FC25, FC26.<br/>
		/// </remarks>
		CraniumBlendMode HeightMapBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDecals: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC25, FC26.<br/>
		/// </remarks>
		uint MaxDecals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightExtrusion: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 15.0 in FC25, FC26.<br/>
		/// </remarks>
		float HeightExtrusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightUvOffset: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.002 in FC25, -3.42309e+35 in FC26.<br/>
		/// </remarks>
		float HeightUvOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorMapBlendMode: 'CraniumBlendMode' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC25, FC26.<br/>
		/// </remarks>
		CraniumBlendMode ColorMapBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoeffMapBlendMode: 'CraniumBlendMode' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC25, FC26.<br/>
		/// </remarks>
		CraniumBlendMode CoeffMapBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorMapRecolorMode: 'CraniumRecolorMode' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC25, FC26.<br/>
		/// </remarks>
		CraniumRecolorMode ColorMapRecolorMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAdjustmentsFromCategory: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool ApplyAdjustmentsFromCategory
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

		/// <remarks>
		/// CategorySetupMode: 'AtgCategorySetupMode' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		AtgCategorySetupMode CategorySetupMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
