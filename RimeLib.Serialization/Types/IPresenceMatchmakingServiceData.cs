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
	/// PresenceMatchmakingServiceData, declared in Excalibur, Glacier, Incom, Kingston, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Glacier, Incom, Kingston, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IPresenceMatchmakingServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// MatchmakingScenario: 'CString' in Excalibur, Glacier, Kingston, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Kingston, Talladega, none in Glacier.<br/>
		/// Default: "" in Excalibur, Glacier, Kingston, Talladega.<br/>
		/// </remarks>
		string MatchmakingScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingOptions: 'CString' in Excalibur, Glacier, Kingston, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Kingston, Talladega, none in Glacier.<br/>
		/// Default: "" in Excalibur, Glacier, Kingston, Talladega.<br/>
		/// </remarks>
		string MatchmakingOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// dummyBool: 'Boolean' in Excalibur, Glacier, Incom, Kingston, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, Kingston, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Excalibur, Glacier, Incom, Kingston, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool dummyBool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakeImmediately: 'Boolean' in Excalibur, Glacier, Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Kingston, Talladega, Blittable in Glacier.<br/>
		/// Default: false in Excalibur, Glacier, Kingston, Talladega.<br/>
		/// </remarks>
		bool MatchmakeImmediately
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
