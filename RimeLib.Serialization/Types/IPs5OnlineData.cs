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
	/// Ps5OnlineData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPs5OnlineData :
		IOnlinePlatformData
	{
		/// <remarks>
		/// DefaultTitleData: 'Ps5OnlineTitleData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Default: { TitleId: "", TitleSecret: "" } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Kingston, Talladega, { TitleSecret: "", TitleId: "" } in Glacier, Morrison.<br/>
		/// </remarks>
		IPs5OnlineTitleData DefaultTitleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleData: 'Ps5OnlineTitleData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IPs5OnlineTitleData> TitleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
