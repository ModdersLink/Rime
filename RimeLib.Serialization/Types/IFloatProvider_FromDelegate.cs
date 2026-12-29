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
	/// FloatProvider_FromDelegate, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IFloatProvider_FromDelegate :
		IFloatProvider
	{
		/// <summary>
		/// The type of FloatProvider_FromDelegate.Delegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// FloatFromSchematics2Delegate: 'FloatFromSchematics2Delegate' from Beyond, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// _type_0xdacd8cd8: '_type_0xdacd8cd8' from Glacier.<br/>
		/// </remarks>
		public union DelegateUnion(FloatFromSchematics2Delegate, _type_0xdacd8cd8);

		/// <remarks>
		/// Delegate: 'FloatFromSchematics2Delegate' in Beyond, FC25, FC26, Madden25, Madden26, Morrison, '_type_0xdacd8cd8' in Glacier.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		DelegateUnion Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
