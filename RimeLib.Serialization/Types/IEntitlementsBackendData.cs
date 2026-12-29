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
	/// EntitlementsBackendData, declared in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// Default of PresenceBackendData.BackendType: 693678491 in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IEntitlementsBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// GdkStoreId: 'CString' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Default: "" in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		string GdkStoreId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
