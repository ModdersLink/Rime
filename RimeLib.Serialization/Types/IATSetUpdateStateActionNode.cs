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
	/// ATSetUpdateStateActionNode, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IATSetUpdateStateActionNode :
		IATActionNode
	{
		/// <remarks>
		/// If: 'ATConditionInput' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IATConditionInput? If
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateState: 'FBCharacterStateType' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: -669625396 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Talladega, 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		FBCharacterStateType UpdateState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
