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
	/// ServerGameManagementBackendData, declared in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega, Walrus.<br/>
	/// Default of PresenceBackendData.BackendType: -221287188 in Dingo, Excalibur, Incom, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IServerGameManagementBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// CreateParameters: 'GameParametersData' in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IGameParametersData? CreateParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateGameTemplateName: 'CString' in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, LayoutImmutable in Excalibur, Incom, Roboto, Talladega.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega.<br/>
		/// </remarks>
		string CreateGameTemplateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x957aca81: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 30.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x957aca81
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xff68ef2d: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 30.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float _field_0xff68ef2d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
