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
	/// ATHandleInterruptAction, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// Default of ATActionNode.ControlsLifetime: false in Dingo, Excalibur, FC25, FC26, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IATHandleInterruptAction :
		IATActionNode
	{
		/// <remarks>
		/// If: 'ATConditionInput' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IATConditionInput? If
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Branch: 'ATNullableBranchReference' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IATNullableBranchReference? Branch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'ATQueuePriority' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 6 in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ATQueuePriority Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreInterrupt: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool IgnoreInterrupt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
