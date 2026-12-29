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
	/// EntityListProvider_WithTimelineTag, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IEntityListProvider_WithTimelineTag :
		IEntityListProvider,
		ICSMEntityListProvider
	{
		/// <remarks>
		/// Tag: 'BWTimelineTagRef' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { TagHash: 0 } in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IBWTimelineTagRef Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
