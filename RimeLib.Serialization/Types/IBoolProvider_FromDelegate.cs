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
	/// BoolProvider_FromDelegate, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_FromDelegate :
		IBoolProvider
	{
		/// <summary>
		/// The type of BoolProvider_FromDelegate.Delegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoolFromSchematics2Delegate: 'BoolFromSchematics2Delegate' from Beyond, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// _type_0x459a3255: '_type_0x459a3255' from Glacier.<br/>
		/// </remarks>
		public union DelegateUnion(BoolFromSchematics2Delegate, _type_0x459a3255);

		/// <remarks>
		/// Delegate: 'BoolFromSchematics2Delegate' in Beyond, FC25, FC26, Madden25, Madden26, Morrison, '_type_0x459a3255' in Glacier.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		DelegateUnion Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
