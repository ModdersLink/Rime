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
	/// LanguageTunerNodeData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ILanguageTunerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entries: 'LanguageTunerEntry[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<ILanguageTunerEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
