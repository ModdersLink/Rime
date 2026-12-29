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
	/// TerminatorSettings, declared in Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona, Tunguska, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Terminator" in Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface ITerminatorSettings :
		ISystemSettings
	{
		/// <remarks>
		/// ServerSettings: 'TerminatorServerSettings' in Pamplona, Whiteshark.<br/>
		/// Flags: none in Pamplona, Whiteshark.<br/>
		/// </remarks>
		ITerminatorServerSettings? ServerSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientSettings: 'TerminatorClientSettings' in Pamplona, Whiteshark.<br/>
		/// Flags: none in Pamplona, Whiteshark.<br/>
		/// </remarks>
		ITerminatorClientSettings? ClientSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Url: 'CString' in Tunguska.<br/>
		/// Flags: LayoutImmutable in Tunguska.<br/>
		/// Default: "" in Tunguska.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSL: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		bool SSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
