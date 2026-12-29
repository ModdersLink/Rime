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
	/// LoopControlNodeData, declared in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
	/// </remarks>
	public interface ILoopControlNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Loops: 'LoopControlLoopGroup[]' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IList<ILoopControlLoopGroup?> Loops
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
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
