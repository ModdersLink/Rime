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
	/// BoolProvider_TeamRelationship, declared in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_TeamRelationship :
		IBoolProvider
	{
		/// <remarks>
		/// EntityA: 'EntityProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEntityProvider? EntityA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityB: 'EntityProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEntityProvider? EntityB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnIfInvalid: 'Boolean' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ReturnIfInvalid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
