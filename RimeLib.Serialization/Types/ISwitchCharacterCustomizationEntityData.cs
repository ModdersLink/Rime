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
	/// SwitchCharacterCustomizationEntityData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ISwitchCharacterCustomizationEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SwitchCharacterCustomizationEntityData.CharacterCustomizations, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICharacterCustomizationAsset?&gt;: 'CharacterCustomizationAsset[]' from PVZGW1, PVZGW2.<br/>
		/// IList&lt;ICharacterClassAsset?&gt;: 'CharacterClassAsset[]' from PVZGW3.<br/>
		/// </remarks>
		public union CharacterCustomizationsUnion(IList<ICharacterCustomizationAsset?>, IList<ICharacterClassAsset?>);

		/// <remarks>
		/// Realm: 'Realm' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 2 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterCustomizations: 'CharacterCustomizationAsset[]' in PVZGW1, PVZGW2, 'CharacterClassAsset[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		CharacterCustomizationsUnion CharacterCustomizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
