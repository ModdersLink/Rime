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
	/// LocalizedStringGameSettings, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// Default of SystemSettings.Name: "LocalizedStringGameSettings" in Contact.<br/>
	/// </remarks>
	public interface ILocalizedStringGameSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of LocalizedStringGameSettings.Title, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// </remarks>
		public union TitleUnion(IBWLocalizedStringReference, ILocalizedStringReference);

		/// <remarks>
		/// GenderedTextMarkups: 'LocalizedStringGenderedTextMarkup[]' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IList<ILocalizedStringGenderedTextMarkup?> GenderedTextMarkups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		TitleUnion Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslateGuiLabels: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: true in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool TranslateGuiLabels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarnGuiLabels: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool WarnGuiLabels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialTitle: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference TrialTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
