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
	/// DiffuserChorusNodeData, declared in Beyond, Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur.<br/>
	/// </remarks>
	public interface IDiffuserChorusNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Delays: 'DiffuserChorusFilterEntry[]' in Beyond, Excalibur.<br/>
		/// Flags: none in Beyond, Excalibur.<br/>
		/// </remarks>
		IList<IDiffuserChorusFilterEntry?> Delays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugins: 'SoundGraphPluginRef[]' in Beyond, Excalibur.<br/>
		/// Flags: none in Beyond, Excalibur.<br/>
		/// </remarks>
		IList<ISoundGraphPluginRef> Plugins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModRateSpread: 'AudioGraphNodePort' in Beyond, Excalibur.<br/>
		/// Flags: Blittable in Beyond, Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort ModRateSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Diffusion: 'AudioGraphNodePort' in Beyond, Excalibur.<br/>
		/// Flags: Blittable in Beyond, Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort Diffusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModRate: 'AudioGraphNodePort' in Beyond, Excalibur.<br/>
		/// Flags: Blittable in Beyond, Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, { UnconnectedValue: 0.5, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort ModRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Size: 'AudioGraphNodePort' in Beyond, Excalibur.<br/>
		/// Flags: Blittable in Beyond, Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort Size
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Excalibur.<br/>
		/// Flags: Blittable in Beyond, Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Excalibur.<br/>
		/// Flags: Blittable in Beyond, Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModDepth: 'AudioGraphNodePort' in Beyond, Excalibur.<br/>
		/// Flags: Blittable in Beyond, Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort ModDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlideRate: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort GlideRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
