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
	/// GearboxNodeData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IGearboxNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// ProgressIn: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort ProgressIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShiftPointIn: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort ShiftPointIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShiftPointDownIn: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort ShiftPointDownIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldOnGear: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort HoldOnGear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldMinRpm: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort HoldMinRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldMaxRpm: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort HoldMaxRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverloadMode: 'GearboxOverloadMode' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		GearboxOverloadMode OverloadMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GearRatioOutputMode: 'GearboxGearRatioOutputMode' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		GearboxGearRatioOutputMode GearRatioOutputMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeadZone: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float DeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAllowedGears: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 32 in Havana.<br/>
		/// </remarks>
		int MaxAllowedGears
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GearRatios: 'Float32[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<float> GearRatios
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RpmRatio: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort RpmRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GearRatio: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort GearRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GearProgress: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort GearProgress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gear: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort Gear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxGears: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort MaxGears
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
