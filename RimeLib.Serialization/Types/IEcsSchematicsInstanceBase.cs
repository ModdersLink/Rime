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
	/// EcsSchematicsInstanceBase, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IEcsSchematicsInstanceBase :
		ISchematicsInstance
	{
		/// <remarks>
		/// Entity: 'EcsEntityHandle' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { State: 0 } in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IEcsEntityHandle Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInitalized: 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// </remarks>
		bool IsInitalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
