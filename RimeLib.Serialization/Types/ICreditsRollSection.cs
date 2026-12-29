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
	/// CreditsRollSection, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface ICreditsRollSection :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of CreditsRollSection.Title, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Morrison.<br/>
		/// </remarks>
		public union TitleUnion(ILocalizedStringReference, IBWLocalizedStringReference);

		/// <remarks>
		/// SectionEventPinHash: 'UInt32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		uint SectionEventPinHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceName: 'CString' in Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison.<br/>
		/// Default: "" in Contact, Morrison.<br/>
		/// </remarks>
		string ReferenceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Style: 'CreditsRollSectionStyle' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 1 in Contact, Morrison.<br/>
		/// </remarks>
		CreditsRollSectionStyle Style
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'LocalizedStringReference' in Contact, 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Contact, Morrison.<br/>
		/// </remarks>
		TitleUnion Title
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
		/// Entries: 'CreditsRollEntry[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<ICreditsRollEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
