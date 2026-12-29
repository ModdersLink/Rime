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
	/// MeshAssemblerEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMeshAssemblerEntityData :
		IEntityData,
		IMeshDefinitionInterfaceEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterDefinition: 'CharacterDefinition' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICharacterDefinition? CharacterDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshData: 'MeshRuntimeData[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IMeshRuntimeData> MeshData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
