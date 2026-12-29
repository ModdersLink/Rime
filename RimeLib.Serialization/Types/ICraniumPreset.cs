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
	/// CraniumPreset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumPreset :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ColorPresets: 'CraniumColorPreset[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumColorPreset?> ColorPresets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalID: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string GlobalID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hair: 'CraniumHair' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHair? Hair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tags: 'CString[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<string> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accessories: 'CraniumAccessory' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ICraniumAccessory? Accessories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blends: 'CraniumShapeBlendPair[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumShapeBlendPair> Blends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Decals: 'CraniumDecalPresetInfo[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumDecalPresetInfo?> Decals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string AssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetSlotName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string PresetSlotName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeTags: 'CString[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<string> GameModeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalIDHash: 'UInt32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		uint GlobalIDHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuxillaryID: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int AuxillaryID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigType: 'CraniumPresetConfigurationType' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		CraniumPresetConfigurationType ConfigType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNone: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsNone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetId: 'CraniumPresetId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumPresetId? PresetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfacePacks: 'CraniumSurfacePack[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICraniumSurfacePack?> SurfacePacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accessory: 'CraniumAccessory' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumAccessory? Accessory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
