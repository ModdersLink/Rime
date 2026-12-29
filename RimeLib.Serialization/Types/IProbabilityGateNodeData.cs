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
	/// ProbabilityGateNodeData, declared in Excalibur, Genesis, Jupiter, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IProbabilityGateNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProbability: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort PassProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
