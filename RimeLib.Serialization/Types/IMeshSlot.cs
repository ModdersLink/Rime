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
	/// MeshSlot, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMeshSlot :
		IDataContainer,
		IMeshSlotBase
	{
		/// <summary>
		/// The type of MeshSlot.ShaderParameterOverrides, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDefinitionShaderOverrideRuntimeData&gt;: 'DefinitionShaderOverrideRuntimeData[]' from Glacier.<br/>
		/// IList&lt;IConditionalShaderOverrideRuntimeData&gt;: 'ConditionalShaderOverrideRuntimeData[]' from Kingston.<br/>
		/// </remarks>
		public union ShaderParameterOverridesUnion(IList<IDefinitionShaderOverrideRuntimeData>, IList<IConditionalShaderOverrideRuntimeData>);

		/// <remarks>
		/// Guid: 'Guid' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca.<br/>
		/// </remarks>
		new Guid Guid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectTag: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		new string ObjectTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionMethod: 'SelectionMethod' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		SelectionMethod SelectionMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Default: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		new int Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Meshes: 'DefinitionMesh[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDefinitionMesh?> Meshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3091930d: '_type_0x49ea66bc' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Values: null } in Glacier.<br/>
		/// </remarks>
		I_type_0x49ea66bc _field_0x3091930d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attach: 'MeshAttachData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IMeshAttachData? Attach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x209b5f68: 'UInt16[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ushort> _field_0x209b5f68
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf013683c: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> _field_0xf013683c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7d91957f: 'UInt16[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ushort> _field_0x7d91957f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x801f9b61: 'UInt16[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ushort> _field_0x801f9b61
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcd185ccc: 'UInt16[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ushort> _field_0xcd185ccc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedCullId: 'CameraCullId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICameraCullId? IncludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterOverrides: 'DefinitionShaderOverrideRuntimeData[]' in Glacier, 'ConditionalShaderOverrideRuntimeData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ShaderParameterOverridesUnion ShaderParameterOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x046e4e91: 'UInt16[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ushort> _field_0x046e4e91
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedCullId: 'CameraCullId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICameraCullId? ExcludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectableIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int SelectableIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPOTargetType: 'MeshDefinitionSPOTargetType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		MeshDefinitionSPOTargetType SPOTargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterCollections: 'DefinitionShaderOverrideCollection[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDefinitionShaderOverrideCollection?> ShaderParameterCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityRules: 'MeshDefinitionRule[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionRule?> VisibilityRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Excludes: 'UnlockAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IUnlockAsset?> Excludes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb084fee0: 'UnlockAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IUnlockAsset?> _field_0xb084fee0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadRules: 'MeshDefinitionRule[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionRule?> LoadRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
