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
	/// GetLocalizedStringIDData, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IGetLocalizedStringIDData :
		IEntityData
	{
		/// <summary>
		/// The type of GetLocalizedStringIDData.Text, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact, DAI.<br/>
		/// </remarks>
		public union TextUnion(IBWLocalizedStringReference, ILocalizedStringReference);

		/// <remarks>
		/// StringIDOverride: 'Int32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		int StringIDOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 2 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Text: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		TextUnion Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
