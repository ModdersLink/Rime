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
	/// OriginOnlineData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Talladega.<br/>
	/// </remarks>
	public interface IOriginOnlineData :
		IOnlinePlatformData
	{
		/// <remarks>
		/// DevAccessTokenRequestEndpoint: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "https://accounts.int.ea.com/connect/token" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		string DevAccessTokenRequestEndpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RetailAccessTokenRequestEndpoint: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Talladega, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "https://accounts.ea.com/connect/token" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// </remarks>
		string RetailAccessTokenRequestEndpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
