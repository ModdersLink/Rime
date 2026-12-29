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
	/// PamCharacterCustomizationComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamCharacterCustomizationComponentData :
		ICharacterCustomizationComponentData
	{
		/// <remarks>
		/// AvailableBones: 'AttachableBone[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IAttachableBone> AvailableBones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameViewCustomization: 'PamCustomizeCharacterData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamCustomizeCharacterData? GameViewCustomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
