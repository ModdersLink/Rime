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
	/// OnOffNodeData, declared in Excalibur, Genesis, Jupiter, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IOnOffNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of OnOffNodeData.ConditionType, which differs between games.
		/// </summary>
		/// <remarks>
		/// OnOffNodeConditionType: 'OnOffNodeConditionType' from Excalibur, Morrison, Roboto.<br/>
		/// ConditionType: 'ConditionType' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union ConditionTypeUnion(OnOffNodeConditionType, ConditionType);

		/// <remarks>
		/// Start: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Off: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Off
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// On: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort On
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionType: 'OnOffNodeConditionType' in Excalibur, Morrison, Roboto, 'ConditionType' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Default: 1 in Excalibur, Morrison, Roboto, 8 in Genesis, Jupiter.<br/>
		/// </remarks>
		ConditionTypeUnion ConditionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionValue: 'Float32' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		float ConditionValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
