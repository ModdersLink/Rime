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
	/// OctaneSwitcherNodeData, declared in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
	/// </remarks>
	public interface IOctaneSwitcherNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Index: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndexChanged: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort IndexChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Assets: 'OctaneAsset[]' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: none in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IList<IOctaneAsset?> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Advance: 'AudioGraphNodePort' in Excalibur, Glacier, Kingston.<br/>
		/// Flags: Blittable in Excalibur, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Advance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
