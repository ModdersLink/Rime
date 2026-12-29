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
	/// UIFontCollection, declared in Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Venice.<br/>
	/// </remarks>
	public interface IUIFontCollection :
		IAsset
	{
		/// <remarks>
		/// Language: 'LanguageFormat' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		LanguageFormat Language
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextDatabase: 'UITextDatabase' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IUITextDatabase? TextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fonts: 'UIFontAsset[]' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IList<IUIFontAsset?> Fonts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleKind: 'ResourceBundleKind' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		ResourceBundleKind BundleKind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
