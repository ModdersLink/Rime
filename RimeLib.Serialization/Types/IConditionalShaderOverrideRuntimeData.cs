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
	/// ConditionalShaderOverrideRuntimeData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Class in Kingston.<br/>
	/// </remarks>
	public interface IConditionalShaderOverrideRuntimeData :
		IDataContainer
	{
		/// <summary>
		/// The type of ConditionalShaderOverrideRuntimeData.UnlockData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStrippedUnlockAsset?: 'StrippedUnlockAsset' from Casablanca.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Kingston.<br/>
		/// </remarks>
		public union UnlockDataUnion(IStrippedUnlockAsset?, IUnlockAsset?);

		/// <remarks>
		/// ShaderParameterOverrides: 'ShaderParameterOverride[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IShaderParameterOverride> ShaderParameterOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTagNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> RequiredTagNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockData: 'StrippedUnlockAsset' in Casablanca, 'UnlockAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		UnlockDataUnion UnlockData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bundle: 'BlueprintBundleReference' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Kingston.<br/>
		/// </remarks>
		IBlueprintBundleReference Bundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckedTags: 'MeshDefinitionTag[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionTag?> CheckedTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppliedTags: 'MeshDefinitionTag[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionTag?> AppliedTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
