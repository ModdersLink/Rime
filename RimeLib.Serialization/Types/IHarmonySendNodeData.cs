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
	/// HarmonySendNodeData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IHarmonySendNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// SignalName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string SignalName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string PatchName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterfaceName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string InterfaceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputSignal: 'AudioGraphNodePort' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in FC25, FC26.<br/>
		/// </remarks>
		IAudioGraphNodePort InputSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in FC25, FC26.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
