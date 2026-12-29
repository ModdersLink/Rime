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
	/// CreditsNamesData, declared in Beyond, Incom, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ICreditsNamesData :
		IDataContainer
	{
		/// <summary>
		/// The type of CreditsNamesData.Names, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;string&gt;: 'CString[]' from Beyond, Morrison, Talladega.<br/>
		/// IList&lt;ILocalizedString?&gt;: 'LocalizedString[]' from Incom, Walrus.<br/>
		/// </remarks>
		public union NamesUnion(IList<string>, IList<ILocalizedString?>);

		/// <remarks>
		/// Names: 'CString[]' in Beyond, Morrison, Talladega, 'LocalizedString[]' in Incom, Walrus.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		NamesUnion Names
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NamesPopulated: 'Int32' in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Default: 0 in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		int NamesPopulated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
