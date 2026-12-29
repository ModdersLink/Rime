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
	/// AudioInitializeAsset, declared in FC25, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25.<br/>
	/// </remarks>
	public interface IAudioInitializeAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ClientRealmUpdateGraph: 'UpdatePassSubGraph' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IUpdatePassSubGraph? ClientRealmUpdateGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioCapabilityUpdateGraph: 'UpdatePassSubGraph' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IUpdatePassSubGraph? AudioCapabilityUpdateGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientUpdateGraph: 'UpdatePassSubGraph' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IUpdatePassSubGraph? ClientUpdateGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
