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
	/// ATAntOuputBoolAction, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IATAntOuputBoolAction :
		IATActionNode
	{
		/// <remarks>
		/// Value: 'ATConditionInput' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IATConditionInput? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameState: 'AntRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Talladega, none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetRef: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IAntRef GameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
