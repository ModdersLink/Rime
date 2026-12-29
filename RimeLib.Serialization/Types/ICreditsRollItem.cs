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
	/// CreditsRollItem, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, Morrison.<br/>
	/// </remarks>
	public interface ICreditsRollItem
	{
		/// <summary>
		/// The type of CreditsRollItem.LocalizedText, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Morrison.<br/>
		/// </remarks>
		public union LocalizedTextUnion(ILocalizedStringReference, IBWLocalizedStringReference);

		/// <summary>
		/// The type of CreditsRollItem.TextSuffix, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Morrison.<br/>
		/// </remarks>
		public union TextSuffixUnion(ILocalizedStringReference, IBWLocalizedStringReference);

		/// <remarks>
		/// Text: 'CString' in Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison.<br/>
		/// Default: "" in Contact, Morrison.<br/>
		/// </remarks>
		string Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedText: 'LocalizedStringReference' in Contact, 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Contact, Morrison.<br/>
		/// </remarks>
		LocalizedTextUnion LocalizedText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextSuffix: 'LocalizedStringReference' in Contact, 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Contact, Morrison.<br/>
		/// </remarks>
		TextSuffixUnion TextSuffix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spacing: 'Int32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 1 in Contact, Morrison.<br/>
		/// </remarks>
		int Spacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeaderStyle: 'Int32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 2 in Contact, Morrison.<br/>
		/// </remarks>
		int HeaderStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemType: 'CreditsRollItemType' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		CreditsRollItemType ItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'TextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureAsset? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
