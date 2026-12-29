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
	/// IntegerProvider_FromDelegate, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IIntegerProvider_FromDelegate :
		IIntegerProvider
	{
		/// <summary>
		/// The type of IntegerProvider_FromDelegate.Delegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IntegerFromSchematics2Delegate: 'IntegerFromSchematics2Delegate' from Beyond, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// _type_0x23883864: '_type_0x23883864' from Glacier.<br/>
		/// </remarks>
		public union DelegateUnion(IntegerFromSchematics2Delegate, _type_0x23883864);

		/// <remarks>
		/// Delegate: 'IntegerFromSchematics2Delegate' in Beyond, FC25, FC26, Madden25, Madden26, Morrison, '_type_0x23883864' in Glacier.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		DelegateUnion Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
