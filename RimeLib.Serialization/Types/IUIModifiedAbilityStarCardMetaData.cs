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
	/// UIModifiedAbilityStarCardMetaData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IUIModifiedAbilityStarCardMetaData :
		IDataContainer
	{
		/// <remarks>
		/// StarCardData: 'UIStarCardMetaData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IUIStarCardMetaData? StarCardData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifiesAbilityId: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint ModifiesAbilityId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
