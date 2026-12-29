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
	/// EntityListProvider_FromDelegate, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEntityListProvider_FromDelegate :
		IEntityListProvider
	{
		/// <summary>
		/// The type of EntityListProvider_FromDelegate.Delegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntityListFromSchematics2Delegate: 'EntityListFromSchematics2Delegate' from Beyond, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// _type_0x21ff6108: '_type_0x21ff6108' from Glacier.<br/>
		/// </remarks>
		public union DelegateUnion(EntityListFromSchematics2Delegate, _type_0x21ff6108);

		/// <remarks>
		/// Delegate: 'EntityListFromSchematics2Delegate' in Beyond, FC25, FC26, Madden25, Madden26, Morrison, '_type_0x21ff6108' in Glacier.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		DelegateUnion Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
