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
	/// LocalizedStringGenderedTextMarkup, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface ILocalizedStringGenderedTextMarkup :
		IUIIndexedMarkupBase,
		ILocalizedStringTextMarkup
	{
		/// <summary>
		/// The type of LocalizedStringGenderedTextMarkup.LowerCaseFemaleVariant, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// </remarks>
		public union LowerCaseFemaleVariantUnion(IBWLocalizedStringReference, ILocalizedStringReference);

		/// <summary>
		/// The type of LocalizedStringGenderedTextMarkup.UpperCaseFemaleVariant, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// </remarks>
		public union UpperCaseFemaleVariantUnion(IBWLocalizedStringReference, ILocalizedStringReference);

		/// <summary>
		/// The type of LocalizedStringGenderedTextMarkup.UpperCaseMaleVariant, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// </remarks>
		public union UpperCaseMaleVariantUnion(IBWLocalizedStringReference, ILocalizedStringReference);

		/// <summary>
		/// The type of LocalizedStringGenderedTextMarkup.LowerCaseMaleVariant, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// </remarks>
		public union LowerCaseMaleVariantUnion(IBWLocalizedStringReference, ILocalizedStringReference);

		/// <remarks>
		/// LowerCaseNonBinaryVariant: 'BWLocalizedStringReference' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference LowerCaseNonBinaryVariant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpperCaseNonBinaryVariant: 'BWLocalizedStringReference' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference UpperCaseNonBinaryVariant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowerCaseFemaleVariant: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		LowerCaseFemaleVariantUnion LowerCaseFemaleVariant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpperCaseFemaleVariant: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		UpperCaseFemaleVariantUnion UpperCaseFemaleVariant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpperCaseMaleVariant: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		UpperCaseMaleVariantUnion UpperCaseMaleVariant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowerCaseMaleVariant: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		LowerCaseMaleVariantUnion LowerCaseMaleVariant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
