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
	/// CharacterPaperdollManagerEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICharacterPaperdollManagerEntityData :
		IPaperdollManagerEntityData
	{
		/// <remarks>
		/// OmniPaperdollPrefab: 'SpatialPrefabBlueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialPrefabBlueprint? OmniPaperdollPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowerNames: 'FollowerNamePreview[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IFollowerNamePreview> FollowerNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOmniPaperdoll: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool UseOmniPaperdoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
