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
	/// BindActionDuplicateName, declared in Beyond, Incom, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison.<br/>
	/// </remarks>
	public interface IBindActionDuplicateName :
		IDataContainer
	{
		/// <summary>
		/// The type of BindActionDuplicateName.Name, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedString?: 'LocalizedString' from Incom.<br/>
		/// </remarks>
		public union NameUnion(IBWLocalizedStringReference, ILocalizedString?);

		/// <remarks>
		/// Name: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedString' in Incom.<br/>
		/// Flags: Blittable in Beyond, Morrison, none in Incom.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison.<br/>
		/// </remarks>
		NameUnion Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
