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
	/// JobAffinitySettings, declared in Casablanca, Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "JobAffinities" in Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IJobAffinitySettings :
		ISystemSettings
	{
		/// <remarks>
		/// ClientIdle: 'JobAffinitySet' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { MainThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, RenderThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, ServerThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, Core7Thread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, OtherThreads: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } } in Casablanca, Tunguska, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, LowQualityThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Pamplona, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, Core7Thread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Whiteshark.<br/>
		/// </remarks>
		IJobAffinitySet ClientIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientUpdateRenderer: 'JobAffinitySet' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { MainThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, RenderThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, ServerThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, Core7Thread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, OtherThreads: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } } in Casablanca, Tunguska, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, LowQualityThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Pamplona, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, Core7Thread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Whiteshark.<br/>
		/// </remarks>
		IJobAffinitySet ClientUpdateRenderer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientUpdateGame: 'JobAffinitySet' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { MainThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, RenderThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, ServerThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, Core7Thread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, OtherThreads: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } } in Casablanca, Tunguska, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, LowQualityThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Pamplona, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, Core7Thread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Whiteshark.<br/>
		/// </remarks>
		IJobAffinitySet ClientUpdateGame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientSimAsync: 'JobAffinitySet' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { MainThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, RenderThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, ServerThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, Core7Thread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, OtherThreads: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } } in Casablanca, Tunguska, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, LowQualityThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Pamplona, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, Core7Thread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Whiteshark.<br/>
		/// </remarks>
		IJobAffinitySet ClientSimAsync
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientAntAsync: 'JobAffinitySet' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { MainThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, RenderThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, ServerThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, Core7Thread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, OtherThreads: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } } in Casablanca, Tunguska, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, LowQualityThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Pamplona, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, Core7Thread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Whiteshark.<br/>
		/// </remarks>
		IJobAffinitySet ClientAntAsync
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientPhysicsAsync: 'JobAffinitySet' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { MainThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, RenderThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, ServerThread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, Core7Thread: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false }, OtherThreads: { Client: false, Web: false, Medium: false, Long: false, Draw: false, Audio: false } } in Casablanca, Tunguska, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, LowQualityThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Pamplona, { MainThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, RenderThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, ServerThread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, Core7Thread: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false }, OtherThreads: { Client: false, Long: false, Medium: false, Short: false, Draw: false, Server: false, Render: false, Audio: false } } in Whiteshark.<br/>
		/// </remarks>
		IJobAffinitySet ClientPhysicsAsync
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
