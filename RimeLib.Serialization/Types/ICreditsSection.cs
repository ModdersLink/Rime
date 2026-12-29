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
	/// CreditsSection, declared in Beyond, Dingo, Dingo_1.0.32.5, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Talladega, Walrus, ValueType in Dingo, Dingo_1.0.32.5, Pamplona, Whiteshark.<br/>
	/// </remarks>
	public interface ICreditsSection :
		IDataContainer
	{
		/// <summary>
		/// The type of CreditsSection.Description, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Pamplona, Talladega, Whiteshark.<br/>
		/// </remarks>
		public union DescriptionUnion(IBWLocalizedStringReference, ILocalizedStringId?, string);

		/// <summary>
		/// The type of CreditsSection.Subtitle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Pamplona, Talladega, Whiteshark.<br/>
		/// </remarks>
		public union SubtitleUnion(IBWLocalizedStringReference, ILocalizedStringId?, string);

		/// <remarks>
		/// PersonNames: 'CString[]' in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<string> PersonNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageName: 'CString' in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Default: "" in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		string ImageName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialType: 'CString' in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Default: "" in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		string SpecialType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringId' in Incom, Walrus, 'CString' in Pamplona, Talladega, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Morrison, none in Incom, Walrus, LayoutImmutable in Pamplona, Talladega, Whiteshark.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison, "" in Pamplona, Talladega, Whiteshark.<br/>
		/// </remarks>
		DescriptionUnion Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectionType: 'CreditsSectionType' in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
		/// Default: 0 in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		CreditsSectionType SectionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subtitle: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringId' in Incom, Walrus, 'CString' in Pamplona, Talladega, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Morrison, none in Incom, Walrus, LayoutImmutable in Pamplona, Talladega, Whiteshark.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison, "" in Pamplona, Talladega, Whiteshark.<br/>
		/// </remarks>
		SubtitleUnion Subtitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedTitle: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string LocalizedTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectionEntries: 'CreditsSectionEntry[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<ICreditsSectionEntry> SectionEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionSID: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string DescriptionSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubtitleSID: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string SubtitleSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarginBottom: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float MarginBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
