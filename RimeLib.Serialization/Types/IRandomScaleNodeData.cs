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
	/// RandomScaleNodeData, declared in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IRandomScaleNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ceiling: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Ceiling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Floor: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Floor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CeilingMode: 'RandomScaleCeilingMode' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Havana, Jupiter, Morrison, Roboto, none in NFS12.<br/>
		/// Default: 0 in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		RandomScaleCeilingMode CeilingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateFirstFrame: 'Boolean' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Default: true in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		bool UpdateFirstFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
