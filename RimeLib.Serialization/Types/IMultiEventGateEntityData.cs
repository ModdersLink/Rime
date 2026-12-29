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
	/// MultiEventGateEntityData, declared in Casablanca, Glacier, Kingston, MOHW, NFS12, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, MOHW, NFS12, Tunguska.<br/>
	/// </remarks>
	public interface IMultiEventGateEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of MultiEventGateEntityData.Events, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMultiEventGateEventInfo&gt;: 'MultiEventGateEventInfo[]' from Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// IList&lt;string&gt;: 'CString[]' from MOHW.<br/>
		/// </remarks>
		public union EventsUnion(IList<IMultiEventGateEventInfo>, IList<string>);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Kingston, MOHW, NFS12, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier, none in MOHW, NFS12.<br/>
		/// Default: 2 in Casablanca, Glacier, Kingston, Tunguska, 1 in NFS12.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventCount: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint EventCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Events: 'MultiEventGateEventInfo[]' in Casablanca, Glacier, Kingston, Tunguska, 'CString[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, MOHW, Tunguska.<br/>
		/// </remarks>
		EventsUnion Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Open: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool Open
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Default: 'Boolean' in MOHW, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoClose: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AutoClose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
