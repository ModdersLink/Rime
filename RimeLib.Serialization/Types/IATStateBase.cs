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
	/// ATStateBase, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IATStateBase :
		IATBranch
	{
		/// <remarks>
		/// ConditionGraph: 'ATConditionGraph' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IATConditionGraph? ConditionGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionGraph: 'ATActionGraph' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IATActionGraph? ActionGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
