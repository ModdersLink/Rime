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
	/// CharacterDefinition, declared in Casablanca, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Walrus.<br/>
	/// </remarks>
	public interface ICharacterDefinition :
		IBaseDefinition,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// UIMetaData: 'UICharacterMetaData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUICharacterMetaData? UIMetaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverMetaData: 'VoiceOverMetaData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IVoiceOverMetaData? VoiceOverMetaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoserLibrary: 'AntRef' in Walrus.<br/>
		/// Flags: Blittable in Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Walrus.<br/>
		/// </remarks>
		IAntRef FacePoserLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlueprint: 'CharacterBlueprint' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ICharacterBlueprint? CharacterBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Meshes: 'CharacterDefinitionMesh[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ICharacterDefinitionMesh?> Meshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
