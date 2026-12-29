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
	/// BoolProvider_InputActionAnalog, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBoolProvider_InputActionAnalog :
		IBoolProvider
	{
		/// <summary>
		/// The type of BoolProvider_InputActionAnalog.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// int: 'Int32' from Contact, DAI, PVZGW2.<br/>
		/// </remarks>
		public union ActionUnion(EntryInputAction, int);

		/// <remarks>
		/// MaxValue: 'Float32' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'EntryInputAction' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, 'Int32' in Contact, DAI, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 899534898 in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinValue: 'Float32' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MinValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
