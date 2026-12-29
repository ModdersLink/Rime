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
	/// LiveryDecalSwatchPackReference, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ILiveryDecalSwatchPackReference :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SwatchPackBundleRef: 'BlueprintBundleReference' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Excalibur, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in Genesis, { Parents: null, Settings: { Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true }, BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleReference SwatchPackBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwatchInfos: 'LiveryDecalSwatchInfo[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<ILiveryDecalSwatchInfo> SwatchInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PageNameIndices: 'UInt32[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<uint> PageNameIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwatchThumbnailHoverTextures: 'TextureBaseAsset[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ITextureBaseAsset?> SwatchThumbnailHoverTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwatchThumbnailTextures: 'TextureBaseAsset[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ITextureBaseAsset?> SwatchThumbnailTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalMenuPageNames: 'CString[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<string> DecalMenuPageNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwatchThumbnailTextureIds: 'CString[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<string> SwatchThumbnailTextureIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
