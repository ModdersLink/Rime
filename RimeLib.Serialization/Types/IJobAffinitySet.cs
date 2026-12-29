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
	/// JobAffinitySet, declared in Casablanca, Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IJobAffinitySet
	{
		/// <remarks>
		/// MainThread: 'JobThreadAffinity' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } in Casablanca, Tunguska, { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } in Pamplona, Whiteshark.<br/>
		/// </remarks>
		IJobThreadAffinity MainThread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderThread: 'JobThreadAffinity' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } in Casablanca, Tunguska, { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } in Pamplona, Whiteshark.<br/>
		/// </remarks>
		IJobThreadAffinity RenderThread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerThread: 'JobThreadAffinity' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } in Casablanca, Tunguska, { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } in Pamplona, Whiteshark.<br/>
		/// </remarks>
		IJobThreadAffinity ServerThread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Core7Thread: 'JobThreadAffinity' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } in Casablanca, Tunguska, { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } in Whiteshark.<br/>
		/// </remarks>
		IJobThreadAffinity Core7Thread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtherThreads: 'JobThreadAffinity' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } in Casablanca, Tunguska, { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } in Pamplona, Whiteshark.<br/>
		/// </remarks>
		IJobThreadAffinity OtherThreads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowQualityThreads: 'JobThreadAffinity' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } in Pamplona.<br/>
		/// </remarks>
		IJobThreadAffinity LowQualityThreads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
