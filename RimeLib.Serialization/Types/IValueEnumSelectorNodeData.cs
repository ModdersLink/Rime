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
	/// ValueEnumSelectorNodeData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IValueEnumSelectorNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Cases: 'EnumValueSelectorCase[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IEnumValueSelectorCase?> Cases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultInt: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int DefaultInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
