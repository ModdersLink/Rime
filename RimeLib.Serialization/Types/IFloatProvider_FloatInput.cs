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
	/// FloatProvider_FloatInput, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IFloatProvider_FloatInput :
		IFloatProvider
	{
		/// <summary>
		/// The type of FloatProvider_FloatInput.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// int: 'Int32' from Contact, DAI, PVZGW2.<br/>
		/// </remarks>
		public union ActionUnion(EntryInputAction, int);

		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'EntryInputAction' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, 'Int32' in Contact, DAI, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 899534898 in Beyond, Contact, DAI, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
