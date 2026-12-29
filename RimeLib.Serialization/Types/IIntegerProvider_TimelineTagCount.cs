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
	/// IntegerProvider_TimelineTagCount, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IIntegerProvider_TimelineTagCount :
		IIntegerProvider
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineTag: 'BWTimelineTagRef' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { TagHash: 0 } in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IBWTimelineTagRef TimelineTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
