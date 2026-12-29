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
	/// CharacterUnlockLookupData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface ICharacterUnlockLookupData :
		IUnlockRuntimeLookupData
	{
		/// <remarks>
		/// CategorizationTags: 'CategorizationTagCollection' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICategorizationTagCollection? CategorizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterId: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint CharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterType: 'CustomizationRuntimeLookupCharacterType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		CustomizationRuntimeLookupCharacterType CharacterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
