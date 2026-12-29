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
	/// BWCSMAction_RemoveTimelines, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_RemoveTimelines :
		IBWCSMAction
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

		/// <remarks>
		/// TimelineHash: 'UInt32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		uint TimelineHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAtEnd: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool RemoveAtEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerTimeline: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool OwnerTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filter: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? Filter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subject: 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityProvider? Subject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
