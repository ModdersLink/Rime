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
	/// SelectFloatEntityData, declared in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ISelectFloatEntityData :
		ISelectPropertyEntityData,
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in NFS12, PVZGW1, PVZGW2.<br/>
		/// Flags: none in NFS12, Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1 in NFS12, PVZGW1, PVZGW2.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Events: 'SelectFloatInput[]' in NFS12, PVZGW1, PVZGW2.<br/>
		/// Flags: none in NFS12, PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<ISelectFloatInput> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
