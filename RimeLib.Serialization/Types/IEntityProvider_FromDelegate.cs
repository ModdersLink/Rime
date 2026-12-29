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
	/// EntityProvider_FromDelegate, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEntityProvider_FromDelegate :
		IEntityProvider
	{
		/// <summary>
		/// The type of EntityProvider_FromDelegate.Delegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntityFromSchematics2Delegate: 'EntityFromSchematics2Delegate' from Beyond, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// _type_0x7251d269: '_type_0x7251d269' from Glacier.<br/>
		/// </remarks>
		public union DelegateUnion(EntityFromSchematics2Delegate, _type_0x7251d269);

		/// <remarks>
		/// Delegate: 'EntityFromSchematics2Delegate' in Beyond, FC25, FC26, Madden25, Madden26, Morrison, '_type_0x7251d269' in Glacier.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		DelegateUnion Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
