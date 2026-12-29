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
	/// LocalMaximaNodeData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ILocalMaximaNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Asset: 'AmbientDataAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAmbientDataAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalMaximaSet: 'LocalMaximaData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ILocalMaximaData? LocalMaximaSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToClosestLocalMaximum: 'AudioGraphNodePort' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca.<br/>
		/// </remarks>
		IAudioGraphNodePort DistanceToClosestLocalMaximum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightDifferenceToClosestLocalMaximum: 'AudioGraphNodePort' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca.<br/>
		/// </remarks>
		IAudioGraphNodePort HeightDifferenceToClosestLocalMaximum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
