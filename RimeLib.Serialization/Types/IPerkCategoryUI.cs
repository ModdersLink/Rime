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
	/// PerkCategoryUI, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPerkCategoryUI :
		IUIIconSelectorChildItem
	{
		/// <remarks>
		/// Description: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerkList: 'PerkUI[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPerkUI?> PerkList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasImage: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
