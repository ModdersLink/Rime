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
	/// LocalizedStringEntityData, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ILocalizedStringEntityData :
		ILocalizedStringEntityBaseData,
		IEntityData
	{
		/// <remarks>
		/// Sid: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		string Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStringArgument: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool IsStringArgument
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Arguments: 'LocalizedStringArgumentType[]' in Contact, PVZGW2, Whiteshark.<br/>
		/// Flags: none in Contact, PVZGW2, Whiteshark.<br/>
		/// </remarks>
		new IList<LocalizedStringArgumentType> Arguments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArgumentHashes: 'UInt32[]' in Contact, PVZGW2, Whiteshark.<br/>
		/// Flags: none in Contact, PVZGW2, Whiteshark.<br/>
		/// </remarks>
		new IList<uint> ArgumentHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizeOnPropertyChange: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool LocalizeOnPropertyChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
