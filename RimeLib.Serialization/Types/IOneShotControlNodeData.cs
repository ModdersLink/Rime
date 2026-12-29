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
	/// OneShotControlNodeData, declared in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
	/// </remarks>
	public interface IOneShotControlNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Triggers: 'OneShotControlTriggerGroup[]' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IList<IOneShotControlTriggerGroup?> Triggers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disable: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort Disable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Control: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort Control
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
