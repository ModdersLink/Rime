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
	/// OrbitPresenceBackendData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IOrbitPresenceBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// Title: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestRetryTimeouts: 'Float32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<float> RequestRetryTimeouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoginMode: 'OrbitLoginMethod' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		OrbitLoginMethod LoginMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusClientId: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string NucleusClientId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusSentinelUrl: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string NucleusSentinelUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
