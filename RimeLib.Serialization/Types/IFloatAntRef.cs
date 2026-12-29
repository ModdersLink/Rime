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
	/// FloatAntRef, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IFloatAntRef :
		IDataContainer
	{
		/// <remarks>
		/// GameState: 'AntRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetRef: null } in Dingo, Dingo_1.0.32.5, FC26, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Roboto.<br/>
		/// </remarks>
		IAntRef GameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
